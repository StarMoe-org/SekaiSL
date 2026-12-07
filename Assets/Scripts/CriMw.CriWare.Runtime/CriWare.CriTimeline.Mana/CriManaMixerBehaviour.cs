#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

#if UNITY_2018_1_OR_NEWER && CRIWARE_TIMELINE_1_OR_NEWER

//#define CRI_TIMELINE_MANA_VERBOSE_DEBUG

using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using System.Reflection;

namespace CriWare {

namespace CriTimeline.Mana
{
	[Serializable]
	public class CriManaMixerBehaviour : PlayableBehaviour {
		internal PlayableDirector m_PlayableDirector;
		internal TimelineClip[] m_clips;
		internal CriManaMovieMaterialBase m_boundMovieMaterial;
		internal Dictionary<int, GCHandle> m_gcHandleList = null;
		internal bool m_frameSync;
		internal bool m_CheckPosWithinClip;

		static private double cPreloadTimeSec = 1.0;
		static private float cFrameSkipTolerance = float.Epsilon;

		private Guid? m_lastClipId = null;
		private double lastPlayedTime = -1.0;

		private double m_currentSeekingFrameTime = 0f;

		private float m_originalAudioVolume = float.NaN;
		private float m_originalSubAudioVolume = float.NaN;
		private float m_originalExtraAudioVolume = float.NaN;

		private bool enableTimelineScrubPlayback = false;
		private double m_lastDirectorTime = 0;

		static private bool IsEditMode {
			get {
#if UNITY_EDITOR
				if (EditorApplication.isPlaying == false) {
					return true;
				}
#endif
				return false;
			}
		}

		private enum MovieMixerState {
			Preloading,
			Ready,
			Playing,
			Stopping,
			Stopped
		}
		private MovieMixerState m_movieMixerState = MovieMixerState.Stopped;

		private void KeepAudioVolume(bool fadeAudio) {
			m_originalAudioVolume = fadeAudio ? m_boundMovieMaterial.player.GetVolume() : float.NaN;
#if !UNITY_WEBGL
			m_originalSubAudioVolume = fadeAudio ? m_boundMovieMaterial.player.GetSubAudioVolume() : float.NaN;
			m_originalExtraAudioVolume = fadeAudio ? m_boundMovieMaterial.player.GetExtraAudioVolume() : float.NaN;
#endif
		}

		private bool PlayMovie(CriManaClipBase clipAsset, int startFrame, double startTime) {
			if (m_boundMovieMaterial == null ||
				m_boundMovieMaterial.player == null ||
				m_boundMovieMaterial.player.status == CriMana.Player.Status.StopProcessing ||
				m_boundMovieMaterial.player.status == CriMana.Player.Status.Error
				) {
				return false;
			}

			/**
			 * Set render target explicitly when in edit mode
			 * (since the Start method in the movie controller component will not run)
			 */
			if (IsEditMode) {
				if (m_boundMovieMaterial is CriManaMovieController) {
					var casted = m_boundMovieMaterial as CriManaMovieController;
					if (casted.target == null) {
						casted.target = casted.gameObject.GetComponent<Renderer>();
					}
					if (casted.target == null) {
						Debug.LogWarning("[CRIWARE] Missing render target on CriManaMovieController: Please add a renderer to the GameObject or specify the target manually.");
						return false;
					}
				} else if (m_boundMovieMaterial is CriManaMovieControllerForUI) {
					var casted = m_boundMovieMaterial as CriManaMovieControllerForUI;
					if (casted.target == null) {
						casted.target = casted.gameObject.GetComponent<UnityEngine.UI.Graphic>();
					}
					if (casted.target == null) {
						Debug.LogWarning("[CRIWARE] Missing render target on CriManaMovieControllerForUI: Please add a renderer to the GameObject or specify the target manually.");
						return false;
					}
				}
			}

			/**
			 * if (clipAsset == null) then play the prepared movie
			 * otherwise set the new movie to play
			 */
			if (clipAsset != null) {
				if (clipAsset.guid != m_lastClipId) {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
					Debug.Log("Set <color=white>new</color> movie");
#endif
					if (clipAsset.MovieData != null) {
						if (!clipAsset.gcHandle.IsAllocated) {
							Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
							return false;
						}
						m_boundMovieMaterial.player.SetData(clipAsset.gcHandle.AddrOfPinnedObject(), clipAsset.MovieData.LongLength);
					} else if (string.IsNullOrEmpty(clipAsset.MoviePath) == false) {
						m_boundMovieMaterial.player.SetFile(null, clipAsset.MoviePath);
					} else {
						/* empty clip */
						return false;
					}

					m_boundMovieMaterial.player.Loop(clipAsset.m_loopWithinClip);
					m_lastClipId = clipAsset.guid;
				}
				if (startFrame > 0) {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
					Debug.Log("Set start Frame <color=white>at</color> " + startFrame);
#endif
					m_boundMovieMaterial.player.SetSeekPosition(startFrame);
				} else {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
					Debug.Log("<color=white>Reset</color> Frame");
#endif
					m_boundMovieMaterial.player.SetSeekPosition(0);

					KeepAudioVolume(clipAsset.m_fadeAudio);
				}
			}

#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
			Debug.Log("<color=yellow>PlayMovie</color>");
#endif
			m_boundMovieMaterial.timerType = m_frameSync ? CriMana.Player.TimerType.User : CriMana.Player.TimerType.Audio;
			m_boundMovieMaterial.player.Start();
			this.lastPlayedTime = startTime;

			return true;
		}

		private bool PrepareMovie(CriManaClipBase clipAsset) {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
			Debug.Log("<color=green>PrepareMovie</color>");
#endif
			if (m_boundMovieMaterial == null ||
				m_boundMovieMaterial.player == null ||
				m_boundMovieMaterial.player.status != CriMana.Player.Status.Stop
				) {
				return false;
			}

			if (clipAsset.MovieData != null) {
				if (!clipAsset.gcHandle.IsAllocated) {
					Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
					return false;
				}
				m_boundMovieMaterial.player.SetData(clipAsset.gcHandle.AddrOfPinnedObject(), clipAsset.MovieData.LongLength);
			} else if (string.IsNullOrEmpty(clipAsset.MoviePath) == false) {
				m_boundMovieMaterial.player.SetFile(null, clipAsset.MoviePath);
			} else {
				/* empty clip */
				return false;
			}

			m_boundMovieMaterial.player.Loop(clipAsset.m_loopWithinClip);
			m_boundMovieMaterial.player.SetSeekPosition(0);
			m_lastClipId = clipAsset.guid;

			m_boundMovieMaterial.player.PrepareForRendering();

			KeepAudioVolume(clipAsset.m_fadeAudio);

			return true;
		}

		private bool StopMovie(bool keepLastFrame = false) {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
			Debug.Log("<color=red>StopMovie</color>");
#endif
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null) { return false; }

			if (keepLastFrame) {
				m_boundMovieMaterial.player.StopForSeek();
			} else {
				m_boundMovieMaterial.player.Stop();
			}
			m_lastClipId = null;

			if (!float.IsNaN(m_originalAudioVolume)) {
				m_boundMovieMaterial.player.SetVolume(m_originalAudioVolume);
#if !UNITY_WEBGL
				m_boundMovieMaterial.player.SetSubAudioVolume(m_originalSubAudioVolume);
				m_boundMovieMaterial.player.SetExtraAudioVolume(m_originalExtraAudioVolume);
#endif
			}

			return true;
		}

		private bool StopForSeekMovie() {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
			Debug.Log("<color=#f26fe7>StopForSeekMovie</color>");
#endif
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null) { return false; }

			m_boundMovieMaterial.player.StopForSeek();
			return true;
		}

		private static bool IsPlayerStopped(CriMana.Player player) {
			var status = player.status;
			return status == CriMana.Player.Status.Stop;
		}

		private enum ClipState {
			Idle,
			Prepare,
			Play,
			Seek
		}

		private async void ProcessFrameOnSeeking(TimelineClip activeClip, CriManaClipBase clip, double frameTime) {
			if (m_boundMovieMaterial == null ||
				m_boundMovieMaterial.player == null ||
				activeClip == null ||
				clip == null) {
				return;
			}

			m_currentSeekingFrameTime = frameTime;
			if (!enableTimelineScrubPlayback) {
				await Task.Delay(1);
				if (m_currentSeekingFrameTime != frameTime /* seeking frame changed */
					|| m_boundMovieMaterial.player == null /* clip been moved out of track */
					) {
					return;
				}
			}
			this.ForceSyncedStop();

			if (clip.MovieData != null) {
				if (!clip.gcHandle.IsAllocated) {
					Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
					return;
				}
				if (clip.gcHandle.Target != null) {
					m_boundMovieMaterial.player.SetData(clip.gcHandle.AddrOfPinnedObject(), clip.MovieData.LongLength);
				} else {
					/* empty clip */
					return;
				}
			} else if (string.IsNullOrEmpty(clip.MoviePath) == false) {
				m_boundMovieMaterial.player.SetFile(null, clip.MoviePath);
			} else {
				return;
			}

			int startFrame = clip.GetSeekFrame(frameTime - activeClip.start, clip.m_loopWithinClip);
			m_boundMovieMaterial.player.SetSeekPosition(startFrame);
			PausePlayer(true);
			m_boundMovieMaterial.player.Start();
			m_lastClipId = clip.guid;

			bool movieInfoReplaced = false;
			bool whileBreaker = false;
			while (whileBreaker == false) {
				switch(m_boundMovieMaterial.player.status) {
					case CriMana.Player.Status.Dechead:
					case CriMana.Player.Status.WaitPrep:
					case CriMana.Player.Status.StopProcessing:
						/* intermediate states */
						m_boundMovieMaterial.PlayerManualUpdate();
						m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
						break;
					case CriMana.Player.Status.Prep:
						/* intermediate & safe-to-break states */
						if (!enableTimelineScrubPlayback) { await Task.Delay(1); }
						if (m_currentSeekingFrameTime != frameTime || m_boundMovieMaterial.player == null ) { 
							whileBreaker = true;
						}
						m_boundMovieMaterial.PlayerManualUpdate();
						m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
						break;
					case CriMana.Player.Status.Ready:
					case CriMana.Player.Status.ReadyForRendering:
					case CriMana.Player.Status.Playing:
					case CriMana.Player.Status.PlayEnd:
					case CriMana.Player.Status.Stop:
						/* terminal states */
						m_boundMovieMaterial.PlayerManualUpdate();
						m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
						if (movieInfoReplaced == false) {
							clip.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
							movieInfoReplaced = true;
						}
						whileBreaker = true;
						break;
					case CriMana.Player.Status.Error:
					default:
						whileBreaker = true;
						Debug.LogError("[CRIWARE] An error has occured while preparing a frame.");
						break;
				}
			}

			this.ForceSyncedStop(true);
		}

		private void ForceSyncedStop(bool keepLastFrame = false) {
			if (m_boundMovieMaterial.player == null) { return; }

			if (keepLastFrame) {
				m_boundMovieMaterial.player.StopForSeek();
			} else {
				m_boundMovieMaterial.player.Stop();
			}

			while (!IsPlayerStopped(m_boundMovieMaterial.player)) {
				m_boundMovieMaterial.PlayerManualUpdate();
			}
			/* refresh last frame */
			m_boundMovieMaterial.PlayerManualUpdate();
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData) {
			if (playable.GetInputCount() <= 0 || playerData == null) {
				return;
			}

			bool frameSkipped = m_PlayableDirector.time - m_lastDirectorTime > info.deltaTime + cFrameSkipTolerance;
			bool frameRewinded = m_PlayableDirector.time < m_lastDirectorTime;
			m_lastDirectorTime = m_PlayableDirector.time;

			double frameTime = m_PlayableDirector.time;

			ClipState clipState = ClipState.Idle;
			TimelineClip activeClip = null;
			CriManaClipBase clipAsset = null;
			foreach (var clip in m_clips) {
				if (frameTime >= clip.start && frameTime < clip.end) {
					if (IsEditMode && m_PlayableDirector.state == PlayState.Paused) {
						clipState = ClipState.Seek;
					} else {
						clipState = ClipState.Play;
					}
					activeClip = clip;
					break;
				} else if (frameTime >= clip.start - cPreloadTimeSec && frameTime <= clip.start) {
					if (m_PlayableDirector.state == UnityEngine.Playables.PlayState.Playing) {
						clipState = ClipState.Prepare;
					}
					activeClip = clip;
				}
			}

			// making sure the pause state is correct on the current frame
			if (m_PlayableDirector.state == UnityEngine.Playables.PlayState.Paused) {
				PausePlayer(true);
			} else {
				if (clipState == ClipState.Play) {
					PausePlayer(false);
				}
			}

			if (m_CheckPosWithinClip && (frameSkipped || frameRewinded)) {
				if(StopMovie(clipState == ClipState.Play)) { m_movieMixerState = MovieMixerState.Stopping; }
			}

			if (clipState != ClipState.Idle) {
				if (activeClip != null) {
					clipAsset = activeClip.asset as CriManaClipBase;
				}
				if (activeClip == null || clipAsset == null) {
					/* impossible if clip system works */
					Debug.LogWarning("[CRIWARE] Timeline / Mana: null clip");
					return;
				}
			}

			if (clipState == ClipState.Seek) {
				ProcessFrameOnSeeking(activeClip, clipAsset, frameTime);
				return;
			} else if (clipState == ClipState.Idle) {
				if (this.StopMovie()) {
					m_movieMixerState = MovieMixerState.Stopping;
				}
				m_boundMovieMaterial.PlayerManualUpdate();
				return;
			}

			var playerStatus = m_boundMovieMaterial.player.status;

			/**
			 * Caution:
			 * 1. activeClip / clipAsset should never be used when clipState == ClipState.Idle
			 * 2. Each case should cover all ClipState variations.
			 */
			switch (m_movieMixerState) {
				case MovieMixerState.Stopped:
					if (clipState == ClipState.Prepare) {
						if (this.PrepareMovie(clipAsset)) {
							m_movieMixerState = MovieMixerState.Preloading;
						}
					} else if (clipState == ClipState.Play) {
						if (this.PlayMovie(clipAsset, clipAsset.GetSeekFrame(frameTime - activeClip.start, clipAsset.m_loopWithinClip), frameTime)) {
							m_movieMixerState = MovieMixerState.Playing;
						}
					}
					break;
				case MovieMixerState.Preloading:
					if (clipState != ClipState.Prepare && clipState != ClipState.Play) {
						if (this.StopMovie()) {
							m_movieMixerState = MovieMixerState.Stopping;
						}
					} else {
						if (playerStatus == CriMana.Player.Status.Ready ||
							playerStatus == CriMana.Player.Status.ReadyForRendering) {
							if (m_boundMovieMaterial.player.movieInfo != null) {
								m_movieMixerState = MovieMixerState.Ready;
							} else {
								if (this.StopMovie()) {
									m_movieMixerState = MovieMixerState.Stopping;
								}
							}
						} else {
							m_boundMovieMaterial.PlayerManualUpdate();
						}
					}
					break;
				case MovieMixerState.Ready:
					if ((clipState == ClipState.Play || clipState == ClipState.Seek) && clipAsset.guid == m_lastClipId) {
						if (this.PlayMovie(null, clipAsset.GetSeekFrame(frameTime - activeClip.start, clipAsset.m_loopWithinClip), frameTime)) {
							m_movieMixerState = MovieMixerState.Playing;
						}
					}
					/* Do nothing when clipState == ClipState.Prepare */
					if (clipState == ClipState.Idle || clipAsset.guid != m_lastClipId) {
						if (this.StopMovie()) {
							m_movieMixerState = MovieMixerState.Stopping;
						}
					}
					break;
				case MovieMixerState.Playing:
					if (clipState != ClipState.Play || clipAsset.guid != m_lastClipId) {
						if (this.StopMovie()) {
							m_movieMixerState = MovieMixerState.Stopping;
						}
						break;
					}
					if (clipState != ClipState.Idle && clipAsset.IsMovieInfoReady == false) {
						if (playerStatus == CriMana.Player.Status.Ready ||
							playerStatus == CriMana.Player.Status.ReadyForRendering ||
							playerStatus == CriMana.Player.Status.Playing
						) {
							clipAsset.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
						}
					}
					if (m_boundMovieMaterial.timerType == CriMana.Player.TimerType.User) {
						ulong userTime = (ulong)((frameTime - this.lastPlayedTime) * 1000.0);
						m_boundMovieMaterial.player.UpdateWithUserTime(userTime, 1000ul);
					}
					break;
				case MovieMixerState.Stopping:
					if (playerStatus == CriMana.Player.Status.Stop) {
						m_movieMixerState = MovieMixerState.Stopped;
					}
					break;
				default:
					break;
			}

			/* Update movie material */
			if (m_boundMovieMaterial != null && m_boundMovieMaterial.player != null) {
				do {
					if (this.lastPlayedTime >= 0) {
						m_boundMovieMaterial.PlayerManualUpdate();
					} else {
						break;
					}
				} while (IsIntermediateState());    /* Forcing update on intermediate states */

				if (m_boundMovieMaterial.renderMode == CriManaMovieMaterialBase.RenderMode.Always) {
					m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
				}
			}

			/* Fade Movie Material and Audio Volume */
			var weight = Mathf.Min(
				clipAsset.m_fadeinCurve.Evaluate(Mathf.Approximately(clipAsset.m_fadeinDuration, 0f) ? 1f : Mathf.InverseLerp((float)activeClip.start, (float)activeClip.start + clipAsset.m_fadeinDuration, (float)frameTime)),
				clipAsset.m_fadeoutCurve.Evaluate(Mathf.Approximately(clipAsset.m_fadeoutDuration, 0f) ? 0f : Mathf.InverseLerp((float)activeClip.end - clipAsset.m_fadeoutDuration, (float)activeClip.end, (float)frameTime))
			);
			if (!float.IsNaN(m_originalAudioVolume) && m_movieMixerState == MovieMixerState.Playing)
			{
				m_boundMovieMaterial.player.SetVolume(weight * m_originalAudioVolume);
#if !UNITY_WEBGL
				m_boundMovieMaterial.player.SetSubAudioVolume(weight * m_originalSubAudioVolume);
				m_boundMovieMaterial.player.SetExtraAudioVolume(weight * m_originalExtraAudioVolume);
#endif
			}
			m_boundMovieMaterial.material.SetFloat("_Transparency", 1f - weight);
		}

		bool IsIntermediateState() {
			if (m_PlayableDirector.state != PlayState.Playing) {
				switch (m_boundMovieMaterial.player.status) {
					case CriMana.Player.Status.Dechead:
					case CriMana.Player.Status.WaitPrep:
					case CriMana.Player.Status.Prep:
					case CriMana.Player.Status.StopProcessing:
						return true;
					default:
						break;
				}
			}
			return false;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info) {
			base.OnBehaviourPlay(playable, info);
		}

		public override void OnBehaviourPause(Playable playable, FrameData info) {
			base.OnBehaviourPause(playable, info);

			PausePlayer(true);
		}

		private void PausePlayer(bool pause) {
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null) { return; }
			if (m_boundMovieMaterial.player.IsPaused() == pause) { return; }
			m_boundMovieMaterial.player.Pause(pause);
		}

		public override void OnGraphStart(Playable playable) {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
			Debug.Log("<color=white>OnGraphStart" + (IsEditMode ? " (Editor)</color>" : "</color>"));
#endif
			base.OnGraphStart(playable);

			if (IsEditMode) {
				if (m_boundMovieMaterial != null) {
					m_boundMovieMaterial.PlayerManualInitialize();
					m_boundMovieMaterial.PlayerManualSetup();
					m_boundMovieMaterial.RenderTargetManualSetup();
				}
			}

			if (m_gcHandleList == null) {
				m_gcHandleList = new Dictionary<int, GCHandle>();
			}
			foreach (var clip in m_clips) {
				var manaClip = clip.asset as CriManaClipBase;
				if (manaClip.MovieData == null) {
					continue;
				}
				if (m_gcHandleList.ContainsKey(manaClip.DataId) == false) {
					manaClip.gcHandle = GCHandle.Alloc(manaClip.MovieData, GCHandleType.Pinned);
					if (manaClip.gcHandle.IsAllocated) {
						m_gcHandleList.Add(manaClip.DataId, manaClip.gcHandle);
					} else {
						Debug.LogError("[CRIWARE] Mana Timeline GC Alloc failed!!!");
					}
				} else {
					manaClip.gcHandle = m_gcHandleList[manaClip.DataId];
				}
			}
		}

		public override void OnGraphStop(Playable playable) {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
			Debug.Log("<color=white>OnGraphStop" + (IsEditMode ? " (Editor)</color>" : "</color>"));
#endif
			base.OnGraphStop(playable);

			if (IsEditMode) {
				if (this.StopMovie()) {
					m_movieMixerState = MovieMixerState.Stopping;
				}
				if (m_boundMovieMaterial != null) {
					m_boundMovieMaterial.PlayerManualFinalize();
					m_boundMovieMaterial.RenderTargetManualFinalize();
				}
			}

			m_lastDirectorTime = 0;
		}

		public override void OnPlayableCreate(Playable playable) {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
			Debug.Log("<color=white>OnPlayableCreate" + (IsEditMode ? " (Editor)</color>" : "</color>"));
#endif
			base.OnPlayableCreate(playable);
			if (IsEditMode) {
#if UNITY_EDITOR
				Assembly assembly = null;
				bool asmDefEnabled = true;
				try {
					assembly = Assembly.Load("CriMw.Criware.Editor");
				} catch (Exception e) {
					if (e is FileNotFoundException) {
						assembly = Assembly.Load("Assembly-CSharp-Editor");
						asmDefEnabled = false;
					}
				}
				if (assembly != null) {
					try {
						var type = asmDefEnabled ?
									assembly.GetType("CriWare.CriTimeline.Mana.CriManaTimelineEditorSettings") :
									assembly.GetType("CriTimeline.Mana.CriManaTimelineEditorSettings");
						var method = type.GetMethod("IsScrubEnabled", BindingFlags.InvokeMethod | BindingFlags.Static | BindingFlags.Public);
						enableTimelineScrubPlayback = (bool)method.Invoke(null, null);
					} catch (Exception e) {
						Debug.LogError("[CRIWARE] Mana Timeline Preview: failed to load configurations. " + e.Message);
					}
				} else {
					Debug.LogError("[CRIWARE] Mana Timeline Preview: failed to load Unity Editor assembly.");
				}
#endif
				if (CriManaPlugin.IsLibraryInitialized() == false) {
					CriWareInitializer cfg = null;
#if UNITY_2023_1_OR_NEWER
					cfg = GameObject.FindAnyObjectByType<CriWareInitializer>();
#else
					cfg = GameObject.FindObjectOfType<CriWareInitializer>();
#endif
					if (cfg != null) {
						CriWareInitializer.InitializeMana(cfg.manaConfig);
					} else {
						CriWareInitializer.InitializeMana(new CriManaConfig());
						Debug.Log("[CRIWARE] Timeline / Mana: Can't find CriWareInitializer component; Using default parameters in edit mode.");
					}
				}
			}

			m_lastClipId = null;
			m_movieMixerState = MovieMixerState.Stopped;
			m_lastDirectorTime = 0;
		}

		public override void OnPlayableDestroy(Playable playable) {
#if CRI_TIMELINE_MANA_VERBOSE_DEBUG
			Debug.Log("<color=white>OnPlayableDestroy" + (IsEditMode ? " (Editor)</color>" : "</color>"));
#endif
			base.OnPlayableDestroy(playable);

			if (IsEditMode == false) {
				this.StopMovie();
			}
			
			// Freeing GC handles for in-memory MovieData
			if (m_gcHandleList != null) {
				foreach (var item in m_gcHandleList) {
					item.Value.Free();
				}
				m_gcHandleList.Clear();
				m_gcHandleList = null;
			}
		}
	}
}

} //namespace CriWare

#endif
#else
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CriWare.CriMana;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Mana
{
	[global::System.SerializableAttribute]
	public class CriManaMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private enum MovieMixerState
		{
			Preloading,
			Ready,
			Playing,
			Stopping,
			Stopped
		}

		private enum ClipState
		{
			Idle,
			Prepare,
			Play,
			Seek
		}

		internal global::UnityEngine.Playables.PlayableDirector m_PlayableDirector;

		internal global::UnityEngine.Timeline.TimelineClip[] m_clips;

		internal global::CriWare.CriManaMovieMaterialBase m_boundMovieMaterial;

		internal global::System.Collections.Generic.Dictionary<int, global::System.Runtime.InteropServices.GCHandle> m_gcHandleList;

		internal bool m_frameSync;

		internal bool m_CheckPosWithinClip;

		private static double cPreloadTimeSec = 1.0;

		private static float cFrameSkipTolerance = float.Epsilon;

		private global::System.Guid? m_lastClipId;

		private double lastPlayedTime = -1.0;

		private double m_currentSeekingFrameTime;

		private float m_originalAudioVolume = float.NaN;

		private float m_originalSubAudioVolume = float.NaN;

		private float m_originalExtraAudioVolume = float.NaN;

		private bool enableTimelineScrubPlayback;

		private double m_lastDirectorTime;

		private MovieMixerState m_movieMixerState = MovieMixerState.Stopped;

		private static bool IsEditMode => false;

		private void KeepAudioVolume(bool fadeAudio)
		{
			float originalExtraAudioVolume;
			if (fadeAudio)
			{
				float volume = m_boundMovieMaterial.player.GetVolume();
				global::CriWare.CriManaMovieMaterialBase boundMovieMaterial = m_boundMovieMaterial;
				m_originalAudioVolume = volume;
				m_originalSubAudioVolume = boundMovieMaterial.player.GetSubAudioVolume();
				originalExtraAudioVolume = m_boundMovieMaterial.player.GetExtraAudioVolume();
			}
			else
			{
				m_originalAudioVolume = float.NaN;
				m_originalSubAudioVolume = float.NaN;
				originalExtraAudioVolume = float.NaN;
			}
			m_originalExtraAudioVolume = originalExtraAudioVolume;
		}

		private bool PlayMovie(CriManaClipBase clipAsset, int startFrame, double startTime)
		{
			if (!(m_boundMovieMaterial == null))
			{
				global::CriWare.CriMana.Player player = m_boundMovieMaterial.player;
				if (player == null)
				{
					return false;
				}
				if (player.status == global::CriWare.CriMana.Player.Status.StopProcessing)
				{
					return false;
				}
				if (m_boundMovieMaterial.player.status == global::CriWare.CriMana.Player.Status.Error)
				{
					return false;
				}
				if (!(clipAsset != null))
				{
					goto IL_03e8;
				}
				if (clipAsset is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (((global::System.Guid?)m_lastClipId).HasValue)
				{
					global::System.Guid valueOrDefault = ((global::System.Guid?)m_lastClipId).GetValueOrDefault();
					if (!(clipAsset.guid != valueOrDefault))
					{
						goto IL_036a;
					}
				}
				if (clipAsset.MovieData != null)
				{
					if (!clipAsset.gcHandle.IsAllocated)
					{
						global::UnityEngine.Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
						return false;
					}
					global::CriWare.CriMana.Player player2 = m_boundMovieMaterial.player;
					global::CriWare.CriMana.Player.CRIWAREB4E75C6E(player2.playerId, clipAsset.gcHandle.AddrOfPinnedObject(), clipAsset.MovieData.Length);
				}
				else
				{
					if (string.IsNullOrEmpty(clipAsset.MoviePath))
					{
						return false;
					}
					bool flag = m_boundMovieMaterial.player.SetFile(null, clipAsset.MoviePath);
				}
				m_boundMovieMaterial.player.Loop(clipAsset.m_loopWithinClip);
				global::System.Guid guid = clipAsset.guid;
				global::System.Guid? guid2 = null;
				m_lastClipId = guid;
				goto IL_036a;
			}
			return false;
			IL_03e8:
			m_boundMovieMaterial.timerType = (m_frameSync ? global::CriWare.CriMana.Player.TimerType.User : global::CriWare.CriMana.Player.TimerType.Audio);
			m_boundMovieMaterial.player.Start();
			lastPlayedTime = startTime;
			return true;
			IL_036a:
			int playerId = m_boundMovieMaterial.player.playerId;
			if (startFrame >= 1)
			{
				global::CriWare.CriMana.Player.CRIWAREBF4EA6F4(playerId, startFrame);
			}
			else
			{
				global::CriWare.CriMana.Player.CRIWAREBF4EA6F4(playerId, 0);
				KeepAudioVolume(clipAsset.m_fadeAudio);
			}
			goto IL_03e8;
		}

		private bool PrepareMovie(CriManaClipBase clipAsset)
		{
			if (!(m_boundMovieMaterial == null))
			{
				global::CriWare.CriMana.Player player = m_boundMovieMaterial.player;
				if (player == null)
				{
					return false;
				}
				if (player.status != global::CriWare.CriMana.Player.Status.Stop)
				{
					return false;
				}
				if (clipAsset.MovieData != null)
				{
					if (!clipAsset.gcHandle.IsAllocated)
					{
						global::UnityEngine.Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
						return false;
					}
					global::CriWare.CriMana.Player player2 = m_boundMovieMaterial.player;
					global::CriWare.CriMana.Player.CRIWAREB4E75C6E(player2.playerId, clipAsset.gcHandle.AddrOfPinnedObject(), clipAsset.MovieData.Length);
				}
				else
				{
					if (string.IsNullOrEmpty(clipAsset.MoviePath))
					{
						return false;
					}
					bool flag = m_boundMovieMaterial.player.SetFile(null, clipAsset.MoviePath);
				}
				m_boundMovieMaterial.player.Loop(clipAsset.m_loopWithinClip);
				m_boundMovieMaterial.player.SetSeekPosition(0);
				global::System.Guid guid = clipAsset.guid;
				global::System.Guid? guid2 = null;
				guid2 = guid;
				global::CriWare.CriManaMovieMaterialBase boundMovieMaterial = m_boundMovieMaterial;
				m_lastClipId = guid2;
				boundMovieMaterial.player.Prepare();
				KeepAudioVolume(clipAsset.m_fadeAudio);
				return true;
			}
			return false;
		}

		private bool StopMovie(bool keepLastFrame = false)
		{
			if (m_boundMovieMaterial == null)
			{
				return false;
			}
			global::CriWare.CriMana.Player player = m_boundMovieMaterial.player;
			if (player == null)
			{
				return false;
			}
			if (keepLastFrame)
			{
				player.StopForSeek();
			}
			else
			{
				player.Stop();
			}
			float originalAudioVolume = m_originalAudioVolume;
			m_lastClipId = null;
			if ((uint)(global::System.BitConverter.SingleToInt32Bits(originalAudioVolume) & 0x7FFFFFFF) <= 2139095040u)
			{
				m_boundMovieMaterial.player.SetVolume(originalAudioVolume);
				m_boundMovieMaterial.player.SetSubAudioVolume(m_originalSubAudioVolume);
				m_boundMovieMaterial.player.SetExtraAudioVolume(m_originalExtraAudioVolume);
			}
			return true;
		}

		private bool StopForSeekMovie()
		{
			if (m_boundMovieMaterial == null)
			{
				return false;
			}
			global::CriWare.CriMana.Player player = m_boundMovieMaterial.player;
			if (player == null)
			{
				return false;
			}
			player.StopForSeek();
			return true;
		}

		private static bool IsPlayerPreparing(global::CriWare.CriMana.Player player)
		{
			global::CriWare.CriMana.Player.Status status = player.status;
			if (status == global::CriWare.CriMana.Player.Status.Dechead)
			{
				return (byte)(status & (global::CriWare.CriMana.Player.Status)0xFF) != 0;
			}
			return (uint)status >> 1 << 1 == 2;
		}

		private static bool IsPlayerStopped(global::CriWare.CriMana.Player player)
		{
			return player.status == global::CriWare.CriMana.Player.Status.Stop;
		}

		private static bool IsPlayerError(global::CriWare.CriMana.Player player)
		{
			return player.status == global::CriWare.CriMana.Player.Status.Error;
		}

		private static bool IsPlayerReadyOrPlaying(global::CriWare.CriMana.Player player)
		{
			if (player.status != global::CriWare.CriMana.Player.Status.Ready)
			{
				if (player.status == global::CriWare.CriMana.Player.Status.ReadyForRendering)
				{
					return true;
				}
				return player.status == global::CriWare.CriMana.Player.Status.Playing;
			}
			return true;
		}

		private async void ProcessFrameOnSeeking(global::UnityEngine.Timeline.TimelineClip activeClip, CriManaClipBase clip, double frameTime)
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || activeClip == null || clip == null)
			{
				return;
			}
			bool flag = enableTimelineScrubPlayback;
			m_currentSeekingFrameTime = frameTime;
			if (!flag)
			{
				await global::System.Threading.Tasks.Task.Delay(1);
				if (m_currentSeekingFrameTime != frameTime || m_boundMovieMaterial.player == null)
				{
					return;
				}
			}
			ForceSyncedStop();
			byte[] movieData = clip.MovieData;
			if (movieData != null)
			{
				if (!clip.gcHandle.IsAllocated)
				{
					global::UnityEngine.Debug.LogError("[CRIWARE] GCHandle is not Allocated!");
					return;
				}
				if (clip.gcHandle.Target == null)
				{
					return;
				}
				global::CriWare.CriManaMovieMaterialBase boundMovieMaterial = m_boundMovieMaterial;
				if (clip is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::CriWare.CriMana.Player player = boundMovieMaterial.player;
				global::CriWare.CriMana.Player.CRIWAREB4E75C6E(player.playerId, clip.gcHandle.AddrOfPinnedObject(), clip.MovieData.Length);
			}
			else
			{
				if (string.IsNullOrEmpty(clip.MoviePath))
				{
					return;
				}
				m_boundMovieMaterial.player.SetFile(null, clip.MoviePath);
			}
			int seekFrame = clip.GetSeekFrame(frameTime - activeClip.start, clip.m_loopWithinClip);
			m_boundMovieMaterial.player.SetSeekPosition(seekFrame);
			PausePlayer(pause: true);
			m_boundMovieMaterial.player.Start();
			m_lastClipId = clip.guid;
			bool movieInfoReplaced = false;
			while (IsPlayerPreparing(m_boundMovieMaterial.player) || !m_boundMovieMaterial.player.HasRenderedNewFrame())
			{
				global::CriWare.CriManaMovieMaterialBase boundMovieMaterial2;
				if (enableTimelineScrubPlayback)
				{
					boundMovieMaterial2 = m_boundMovieMaterial;
					if (boundMovieMaterial2.player == null)
					{
						return;
					}
				}
				else
				{
					await global::System.Threading.Tasks.Task.Delay(1);
					boundMovieMaterial2 = m_boundMovieMaterial;
					if (boundMovieMaterial2.player == null)
					{
						return;
					}
					if (m_currentSeekingFrameTime != frameTime)
					{
						break;
					}
				}
				boundMovieMaterial2.PlayerManualUpdate();
				m_boundMovieMaterial.player.OnWillRenderObject(null);
				if (!movieInfoReplaced && IsPlayerReadyOrPlaying(m_boundMovieMaterial.player))
				{
					clip.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
					movieInfoReplaced = true;
				}
				if (m_boundMovieMaterial.player.status != global::CriWare.CriMana.Player.Status.Error)
				{
					continue;
				}
				global::UnityEngine.Debug.LogError("[CRIWARE] An error has occured while preparing a frame.");
				break;
			}
			ForceSyncedStop(keepLastFrame: true);
		}

		private void ForceSyncedStop(bool keepLastFrame = false)
		{
			global::CriWare.CriMana.Player player = m_boundMovieMaterial.player;
			if (player != null)
			{
				if (keepLastFrame)
				{
					player.StopForSeek();
				}
				else
				{
					player.Stop();
				}
				global::CriWare.CriMana.Player.Status status;
				do
				{
					status = m_boundMovieMaterial.player.status;
					m_boundMovieMaterial.PlayerManualUpdate();
				}
				while (status != global::CriWare.CriMana.Player.Status.Stop);
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			int inputCount = playable.GetInputCount();
			if (playerData == null || inputCount < 1)
			{
				return;
			}
			double time = m_PlayableDirector.time;
			double lastDirectorTime = m_lastDirectorTime;
			float deltaTime = ((global::UnityEngine.Playables.FrameData)info).deltaTime;
			global::UnityEngine.Playables.PlayableDirector playableDirector = m_PlayableDirector;
			float num = cFrameSkipTolerance;
			double time2 = playableDirector.time;
			global::UnityEngine.Playables.PlayableDirector playableDirector2 = m_PlayableDirector;
			double lastDirectorTime2 = m_lastDirectorTime;
			double time3 = playableDirector2.time;
			global::UnityEngine.Playables.PlayableDirector playableDirector3 = m_PlayableDirector;
			m_lastDirectorTime = time3;
			PausePlayer(playableDirector3.state == global::UnityEngine.Playables.PlayState.Paused);
			double time4 = m_PlayableDirector.time;
			global::UnityEngine.Timeline.TimelineClip[] clips = m_clips;
			int num4;
			global::UnityEngine.Timeline.TimelineClip timelineClip2;
			if (clips.Length >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				num4 = 0;
				global::UnityEngine.Timeline.TimelineClip timelineClip = null;
				while (true)
				{
					timelineClip2 = clips[(nint)num2];
					double start = timelineClip2.start;
					if (time4 >= start)
					{
						if (time4 < timelineClip2.end)
						{
							num4 = 2;
							break;
						}
						start = timelineClip2.start;
					}
					if (time4 >= start - cPreloadTimeSec && time4 <= timelineClip2.start)
					{
						num4 = ((m_PlayableDirector.state == global::UnityEngine.Playables.PlayState.Playing) ? 1 : num4);
					}
					else
					{
						timelineClip2 = timelineClip;
					}
					if (num3 + 1 >= clips.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
					timelineClip = timelineClip2;
				}
			}
			else
			{
				num4 = 0;
				timelineClip2 = null;
			}
			if ((time - lastDirectorTime > (double)(deltaTime + num) || time2 < lastDirectorTime2) && m_CheckPosWithinClip && StopMovie(num4 == 2))
			{
				m_movieMixerState = MovieMixerState.Stopping;
			}
			if (num4 != 0)
			{
				if (timelineClip2 != null)
				{
					UnityEngine.Object asset = timelineClip2.asset;
					CriManaClipBase criManaClipBase = ((asset is null) ? null : (asset as CriManaClipBase));
					if (criManaClipBase == null)
					{
						global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline / Mana: null clip");
						return;
					}
					global::CriWare.CriMana.Player.Status status = m_boundMovieMaterial.player.status;
					MovieMixerState movieMixerState = m_movieMixerState;
					if ((uint)movieMixerState <= 4u)
					{
						switch (movieMixerState)
						{
						case MovieMixerState.Stopped:
							switch (num4)
							{
							case 1:
								if (PrepareMovie(criManaClipBase))
								{
									m_movieMixerState = MovieMixerState.Preloading;
								}
								break;
							case 2:
								if (PlayMovie(criManaClipBase, criManaClipBase.GetSeekFrame(time4 - timelineClip2.start, criManaClipBase.m_loopWithinClip), time4))
								{
									m_movieMixerState = MovieMixerState.Playing;
								}
								break;
							}
							break;
						case MovieMixerState.Stopping:
							if (status == global::CriWare.CriMana.Player.Status.Stop)
							{
								m_movieMixerState = MovieMixerState.Stopped;
							}
							break;
						case MovieMixerState.Playing:
							if (num4 == 2)
							{
								if (criManaClipBase is null)
								{
									throw new global::System.NullReferenceException();
								}
								if (((global::System.Guid?)m_lastClipId).HasValue)
								{
									global::System.Guid valueOrDefault3 = ((global::System.Guid?)m_lastClipId).GetValueOrDefault();
									if (!(criManaClipBase.guid != valueOrDefault3))
									{
										if (!criManaClipBase.IsMovieInfoReady && (uint)status <= 9u && (((((uint)(1 << (int)status) >> 4) & 3) << 4) | ((((uint)(1 << (int)status) >> 9) & 1) << 9)) != 0)
										{
											criManaClipBase.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
										}
										global::CriWare.CriManaMovieMaterialBase boundMovieMaterial = m_boundMovieMaterial;
										if (boundMovieMaterial.timerType == global::CriWare.CriMana.Player.TimerType.User)
										{
											global::CriWare.CriMana.Player player = boundMovieMaterial.player;
											double num5 = lastPlayedTime;
											long timeCount;
											if ((time4 - num5) * 1000.0 < 0.0)
											{
												double num6 = (time4 - num5) * 1000.0;
												timeCount = ((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue)));
											}
											else
											{
												double num7 = (time4 - num5) * 1000.0;
												timeCount = ((num7 != num7) ? 0L : ((!(num7 < 1.8446744073709552E+19)) ? (-1L) : ((long)((num7 > 0.0) ? ((ulong)num7) : 0L))));
											}
											player.UpdateWithUserTime((ulong)timeCount, 1000uL);
										}
										break;
									}
								}
							}
							goto IL_0c5c;
						case MovieMixerState.Ready:
							if (num4 == 2)
							{
								if (criManaClipBase is null)
								{
									throw new global::System.NullReferenceException();
								}
								if (((global::System.Guid?)m_lastClipId).HasValue)
								{
									global::System.Guid valueOrDefault = ((global::System.Guid?)m_lastClipId).GetValueOrDefault();
									if (criManaClipBase.guid == valueOrDefault && PlayMovie(null, criManaClipBase.GetSeekFrame(time4 - timelineClip2.start, criManaClipBase.m_loopWithinClip), time4))
									{
										m_movieMixerState = MovieMixerState.Playing;
									}
								}
							}
							else if (criManaClipBase is null)
							{
								throw new global::System.NullReferenceException();
							}
							if (((global::System.Guid?)m_lastClipId).HasValue)
							{
								global::System.Guid valueOrDefault2 = ((global::System.Guid?)m_lastClipId).GetValueOrDefault();
								if (!(criManaClipBase.guid != valueOrDefault2))
								{
									break;
								}
							}
							goto IL_0c5c;
						default:
							{
								if ((uint)(num4 + -1) < 2u)
								{
									if (status != global::CriWare.CriMana.Player.Status.ReadyForRendering && status != global::CriWare.CriMana.Player.Status.Ready)
									{
										m_boundMovieMaterial.PlayerManualUpdate();
										break;
									}
									if (m_boundMovieMaterial.player.movieInfo != null)
									{
										m_movieMixerState = MovieMixerState.Ready;
										break;
									}
								}
								goto IL_0c5c;
							}
							IL_0c5c:
							if (StopMovie())
							{
								m_movieMixerState = MovieMixerState.Stopping;
							}
							break;
						}
					}
					if (m_boundMovieMaterial != null && m_boundMovieMaterial.player != null)
					{
						while (lastPlayedTime >= 0.0)
						{
							m_boundMovieMaterial.PlayerManualUpdate();
							if (!IsIntermediateState())
							{
								break;
							}
						}
						global::CriWare.CriManaMovieMaterialBase boundMovieMaterial2 = m_boundMovieMaterial;
						if (boundMovieMaterial2.renderMode == global::CriWare.CriManaMovieMaterialBase.RenderMode.Always)
						{
							boundMovieMaterial2.player.OnWillRenderObject(null);
						}
					}
					global::UnityEngine.AnimationCurve fadeinCurve = criManaClipBase.m_fadeinCurve;
					float fadeinDuration = criManaClipBase.m_fadeinDuration;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					float num8 = global::System.Math.Abs(0f - fadeinDuration);
					float num9 = global::System.Math.Abs(fadeinDuration);
					float num10 = 0f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					float num19;
					if (((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 > num10)) ? num10 : num11)))))) * 1E-06f > epsilon * 8f)
					{
						float num14 = global::System.Math.Abs(fadeinDuration);
						float num15 = 0f;
						float num16 = num14;
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
						num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 > num15)) ? num15 : num16)))))) * 1E-06f;
					}
					else
					{
						num19 = epsilon * 8f;
					}
					float time5;
					if (num8 < num19)
					{
						time5 = 1f;
					}
					else
					{
						double start2 = timelineClip2.start;
						float fadeinDuration2 = criManaClipBase.m_fadeinDuration;
						if (fadeinDuration2 + (float)start2 != (float)start2)
						{
							if (((float)time4 - (float)start2) / (fadeinDuration2 + (float)start2 - (float)start2) < 0f)
							{
								time5 = 0f;
							}
							else
							{
								float num20 = ((float)time4 - (float)start2) / (fadeinDuration2 + (float)start2 - (float)start2);
								float num21 = 1f;
								float num22 = num20;
								uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
								uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
								time5 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
							}
						}
						else
						{
							time5 = 0f;
						}
					}
					float num25 = fadeinCurve.Evaluate(time5);
					global::UnityEngine.AnimationCurve fadeoutCurve = criManaClipBase.m_fadeoutCurve;
					float fadeoutDuration = criManaClipBase.m_fadeoutDuration;
					float epsilon2 = global::UnityEngine.Mathf.Epsilon;
					float num26 = global::System.Math.Abs(0f - fadeoutDuration);
					float num27 = global::System.Math.Abs(fadeoutDuration);
					float num28 = 0f;
					float num29 = num27;
					uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
					float num37;
					if (((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 & num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num31)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num30)) : ((!(num29 > num28)) ? num28 : num29)))))) * 1E-06f > epsilon2 * 8f)
					{
						float num32 = global::System.Math.Abs(fadeoutDuration);
						float num33 = 0f;
						float num34 = num32;
						uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
						uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
						num37 = ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 & num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num35)) : ((!(num34 > num33)) ? num33 : num34)))))) * 1E-06f;
					}
					else
					{
						num37 = epsilon2 * 8f;
					}
					float time6;
					if (num26 < num37)
					{
						time6 = 0f;
					}
					else
					{
						double end = timelineClip2.end;
						float fadeoutDuration2 = criManaClipBase.m_fadeoutDuration;
						double end2 = timelineClip2.end;
						if ((float)end - fadeoutDuration2 == (float)end2)
						{
							time6 = 0f;
						}
						else if (((float)time4 - ((float)end - fadeoutDuration2)) / ((float)end2 - ((float)end - fadeoutDuration2)) < 0f)
						{
							time6 = 0f;
						}
						else
						{
							float num38 = ((float)time4 - ((float)end - fadeoutDuration2)) / ((float)end2 - ((float)end - fadeoutDuration2));
							float num39 = 1f;
							float num40 = num38;
							uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
							uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
							time6 = ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 < num39)) ? num39 : num40))))));
						}
					}
					float num43 = fadeoutCurve.Evaluate(time6);
					float originalAudioVolume = m_originalAudioVolume;
					if ((uint)(global::System.BitConverter.SingleToInt32Bits(originalAudioVolume) & 0x7FFFFFFF) <= 2139095040u)
					{
						if (m_movieMixerState != MovieMixerState.Playing)
						{
							m_boundMovieMaterial.material.SetFloat("_Transparency", 1f - ((!(num25 < num43)) ? num43 : num25));
							return;
						}
						m_boundMovieMaterial.player.SetVolume(originalAudioVolume * ((!(num25 < num43)) ? num43 : num25));
						global::CriWare.CriMana.Player player2 = m_boundMovieMaterial.player;
						float originalSubAudioVolume = m_originalSubAudioVolume;
						player2.SetSubAudioVolume(((!(num25 < num43)) ? num43 : num25) * originalSubAudioVolume);
						global::CriWare.CriMana.Player player3 = m_boundMovieMaterial.player;
						float originalExtraAudioVolume = m_originalExtraAudioVolume;
						player3.SetExtraAudioVolume(((!(num25 < num43)) ? num43 : num25) * originalExtraAudioVolume);
					}
					m_boundMovieMaterial.material.SetFloat("_Transparency", 1f - ((!(num25 < num43)) ? num43 : num25));
				}
				else
				{
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline / Mana: null clip");
				}
			}
			else
			{
				if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
				m_boundMovieMaterial.PlayerManualUpdate();
			}
		}

		private bool IsIntermediateState()
		{
			if (m_PlayableDirector.state != global::UnityEngine.Playables.PlayState.Playing)
			{
				global::CriWare.CriMana.Player.Status status = m_boundMovieMaterial.player.status;
				if ((uint)(status + -1) > 7u)
				{
					return false;
				}
				return ((135u >> (int)(status + -1)) & 1) != 0;
			}
			return false;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			PausePlayer(pause: false);
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			PausePlayer(pause: true);
		}

		private void PausePlayer(bool pause)
		{
			if (!(m_boundMovieMaterial == null))
			{
				m_boundMovieMaterial.player?.Pause(pause);
			}
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			m_gcHandleList = new global::System.Collections.Generic.Dictionary<int, global::System.Runtime.InteropServices.GCHandle>();
			global::UnityEngine.Timeline.TimelineClip[] clips = m_clips;
			if (clips.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				CriManaClipBase criManaClipBase = clips[(nint)num].asset as CriManaClipBase;
				if (criManaClipBase.MovieData != null)
				{
					if (m_gcHandleList.ContainsKey(criManaClipBase.DataId))
					{
						criManaClipBase.gcHandle = m_gcHandleList[criManaClipBase.DataId];
					}
					else
					{
						criManaClipBase.gcHandle = global::System.Runtime.InteropServices.GCHandle.Alloc(criManaClipBase.MovieData, global::System.Runtime.InteropServices.GCHandleType.Pinned);
						m_gcHandleList.Add(criManaClipBase.DataId, criManaClipBase.gcHandle);
					}
				}
				if (num2 + 1 >= clips.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public override void OnGraphStop(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStop(playable);
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Runtime.InteropServices.GCHandle> gcHandle in m_gcHandleList)
			{
				gcHandle.Value.Free();
			}
			m_lastDirectorTime = 0.0;
		}

		public override void OnPlayableCreate(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableCreate(playable);
			m_lastClipId = null;
			m_movieMixerState = MovieMixerState.Stopped;
			m_lastDirectorTime = 0.0;
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			StopMovie();
		}
	}
}

#endif
