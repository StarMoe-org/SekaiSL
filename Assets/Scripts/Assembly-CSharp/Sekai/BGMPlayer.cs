using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using CP.CRI;
using CriWare;
using UnityEngine;

namespace Sekai
{
	public class BGMPlayer : CriPlayer
	{
		public struct ChannnelInfo
		{
			public string CueName;

			public uint PlaybackId;

			public int PlaybackIndex;

			public BgmStackElement[] StackElements;

			public int StackCount;

			public int Bpm;
		}

		public struct BgmStackElement
		{
			public long BackupTime;

			public string BackupCueName;
		}

		private const string CATEGORY_NAME = "BGM";

		private const string AISAC_PARAM_VOLUME = "VOL_BGM_SCE";

		private const int BGM_STACK_MAX = 2;

		private const int INGAME_PLAYER_SIZE = 3;

		private const int OUTGAME_PLAYER_SIZE = 2;

		private const int PLAYER_SIZE = 5;

		public const int SPECTRUM_ANALYZE_BANDS = 16;

		public const float MAX_DISTANCE_VIRTUAL_LIVE_3D = 20f;

		private global::CriWare.CriAtomExPlayer ingamePlayer;

		private global::CriWare.CriAtomExPlayer vrPlayer;

		private global::CriWare.CriAtomExPlayer vr3dPlayer;

		private ChannnelInfo[] channnelInfos;

		private global::System.Collections.IEnumerator bpmEventCoroutine;

		private global::System.Collections.IEnumerator fadeLoopCoroutine;

		private float aisacBgmVolume = 1f;

		private global::CriWare.CriAtomExOutputAnalyzer analyzer;

		private global::CriWare.CriAtomExOutputAnalyzer ingameAnalyzer;

		public float AisacVolume
		{
			get
			{
				return aisacBgmVolume;
			}
			set
			{
				SetAisacVolume(value);
			}
		}

		public global::UnityEngine.MonoBehaviour CoroutineExecutor { get; set; }

		public long Interval8Beat { get; private set; }

		public long Interval4Beat { get; private set; }

		public long Interval2Beat { get; private set; }

		public long Interval1Beat { get; private set; }

		public bool IsPlaying
		{
			get
			{
				long num = 0L;
				bool flag = true;
				global::CriWare.CriAtomExPlayer.Status status;
				while (true)
				{
					status = players[(nint)num].GetStatus();
					if (!flag || status == global::CriWare.CriAtomExPlayer.Status.Playing)
					{
						break;
					}
					num = 1L;
					flag = false;
				}
				return status == global::CriWare.CriAtomExPlayer.Status.Playing;
			}
		}

		public bool IsPaused
		{
			get
			{
				if (players[0].IsPaused())
				{
					return players[1].IsPaused();
				}
				return false;
			}
		}

		public bool IsPlayingIngameBGM => ingamePlayer.GetStatus() == global::CriWare.CriAtomExPlayer.Status.Playing;

		// ---- SekaiMV: the song slower or faster with its pitch kept, through CRI's time-stretch DSP on a voice pool of its own
		// (the way CriAtomMixerBehaviour follows a timeline's speed: ratio 1 / speed, 0.5–2).

		public const uint TimeStretchPoolId = 0x52534B54u;
		public const float MinStretchSpeed = 0.5f;
		public const float MaxStretchSpeed = 2f;
		private static global::CriWare.CriAtomExStandardVoicePool timeStretchPool;
		private static bool timeStretchFailed;

		/// <summary>The song can be heard at this speed (1, or within the time stretch's range once it works).</summary>
		public static bool CanPlayAtSpeed(float speed)
		{
			return Mathf.Approximately(speed, 1f) || (!timeStretchFailed && speed >= MinStretchSpeed - 0.001f && speed <= MaxStretchSpeed + 0.001f);
		}

		/// <summary>Sets up the next start of the ingame song for this speed; false (and muted from then on) when it cannot.</summary>
		public bool PrepareIngameSpeed(float speed)
		{
			if (Mathf.Approximately(speed, 1f))
			{
				ingamePlayer.SetVoicePoolIdentifier(0u);
				// The ratio stays on the player after a slowed live: CRI then still works the song time out at it (at 0.5×
				// in steps of half a frame with ~80 ms jumps back), and the live's clock stutters.
				if (timeStretchPool != null) ingamePlayer.SetDspTimeStretchRatio(1f);
				AudioSyncedUnityTimer.Speed = 1f;
				return true;
			}
			AudioSyncedUnityTimer.Speed = 1f;
			if (!CanPlayAtSpeed(speed)) return false;
			if (timeStretchPool == null)
			{
				try
				{
					// Twice the songs' 48 kHz: the time stretch needs double the highest sampling rate (CriAtomExStandardVoicePool).
					timeStretchPool = new global::CriWare.CriAtomExStandardVoicePool(4, 2, 96000, true, TimeStretchPoolId);
					timeStretchPool.AttachDspTimeStretch();
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					timeStretchFailed = true;
					timeStretchPool = null;
					return false;
				}
			}
			ingamePlayer.SetVoicePoolIdentifier(TimeStretchPoolId);
			ingamePlayer.SetDspTimeStretchRatio(1f / speed);
			AudioSyncedUnityTimer.Speed = speed; // SekaiSL: the live's clock follows the stretched song smoothly
			return true;
		}

		public bool IsPausedIngameBGM => ingamePlayer.IsPaused();

		public event global::System.Action OnTick1Beat;

		public event global::System.Action OnTick2Beat;

		public event global::System.Action OnTick4Beat;

		public event global::System.Action OnTick8Beat;

		public BGMPlayer(SoundManager.AddPlayerHandler addPlayerCallback, int playbackPoolSize)
			: base(addPlayerCallback, typeof(BGMPlayer).ToString(), 5, playbackPoolSize)
		{
			Initialize();
		}

		protected override void CreatePlayer(SoundManager.AddPlayerHandler addPlayerCallback, string playerPrefixName)
		{
			players = new global::CriWare.CriAtomExPlayer[playerPoolSize];
			if (playerPoolSize < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::CriWare.CriAtomExPlayer[] array = players;
				global::CriWare.CriAtomExPlayer criAtomExPlayer = addPlayerCallback(playerPrefixName + num, num > 1);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (criAtomExPlayer != null)
				{
					object obj = criAtomExPlayer;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num2] = criAtomExPlayer;
				int num3 = playerPoolSize;
				if (num + 1 >= num3)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public override void Initialize()
		{
			base.Initialize();
			analyzer = new global::CriWare.CriAtomExOutputAnalyzer(new global::CriWare.CriAtomExOutputAnalyzer.Config
			{
				enableLevelmeter = true,
				enableSpectrumAnalyzer = true,
				numSpectrumAnalyzerBands = 128
			});
			channnelInfos = new ChannnelInfo[2];
			ingamePlayer = players[2];
			ingamePlayer.AttachFader();
			ingamePlayer.SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
			vrPlayer = players[3];
			vrPlayer.AttachFader();
			vrPlayer.SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
			vr3dPlayer = players[4];
			vr3dPlayer.SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				ChannnelInfo[] array = channnelInfos;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = default;
				ChannnelInfo[] array2 = channnelInfos;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				BgmStackElement[] stackElements = new BgmStackElement[2];
				array2[(nint)num2].StackElements = stackElements;
				ChannnelInfo[] array3 = channnelInfos;
				long num3 = 0L;
				while (true)
				{
					BgmStackElement[] stackElements2 = array3[(nint)num2].StackElements;
					if (num3 >= stackElements2.Length)
					{
						break;
					}
					stackElements2[(nint)num3] = default;
					array3 = channnelInfos;
					if (array3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num3++;
				}
				players[(nint)num2].SetSoundRendererType(global::CriWare.CriAtomEx.SoundRendererType.Asr);
				players[(nint)num2].AttachFader();
				if (num + 1 == 2)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
			global::CriWare.CriAtomExPlayer[] array4 = players;
			aisacBgmVolume = 1f;
			bool flag = analyzer.AttachExPlayer(array4[0]);
			ingameAnalyzer = new global::CriWare.CriAtomExOutputAnalyzer(new global::CriWare.CriAtomExOutputAnalyzer.Config
			{
				enableLevelmeter = true,
				enableSpectrumAnalyzer = true,
				numSpectrumAnalyzerBands = 128
			});
			ingameAnalyzer.AttachExPlayer(ingamePlayer);
		}

		public global::CriWare.CriAtomExPlayback PrepareForIngame(string cueName, float startTime, bool loop = false)
		{
			if (global::Sekai.SLPlayer.SLSongAudio.Set(ingamePlayer, cueName, playerVolume, startTime, loop))
			{
				return ingamePlayer.Prepare(); // SekaiSL: an own song
			}
			return PrepareCore(ingamePlayer, cueName, playerVolume, startTime, loop);
		}

		public global::CriWare.CriAtomExPlayback PlayForIngame(string cueName, float startTime, bool loop = false)
		{
			if (global::Sekai.SLPlayer.SLSongAudio.Set(ingamePlayer, cueName, playerVolume, startTime, loop))
			{
				return ingamePlayer.Start(); // SekaiSL: an own song
			}
			return PlayCore(ingamePlayer, cueName, playerVolume, startTime, loop);
		}

		public global::CriWare.CriAtomExPlayback PlayForIngameFade(string cueName, float fadeTime, float startTime)
		{
			return PlayCoreFade(ingamePlayer, cueName, fadeTime, playerVolume, startTime);
		}

		public global::CriWare.CriAtomExPlayback PlayForVR(string cueName, float startTime)
		{
			return PlayCore(vrPlayer, cueName, playerVolume, startTime);
		}

		public global::CriWare.CriAtomExPlayback PlayForVirtualLive3D(string cueName, float startTime, global::CriWare.CriAtomEx3dListener listener, global::UnityEngine.Vector3 position)
		{
			global::CriWare.CriAtomEx3dSource criAtomEx3dSource = new global::CriWare.CriAtomEx3dSource();
			criAtomEx3dSource.SetPosition(position.x, position.y, position.z);
			criAtomEx3dSource.SetMinMaxDistance(0f, 20f);
			criAtomEx3dSource.Update();
			vr3dPlayer.SetPanType(global::CriWare.CriAtomEx.PanType.Pos3d);
			vr3dPlayer.Set3dSource(criAtomEx3dSource);
			vr3dPlayer.Set3dListener(listener);
			int playbackIndex = GetPlaybackIndex();
			global::CriWare.CriAtomExPlayer player = vr3dPlayer;
			float volume = playerVolume;
			playbacks[playbackIndex] = PlayCore(player, cueName, volume, startTime);
			return playbacks[playbackIndex];
		}

		public global::CriWare.CriAtomExPlayback PlayCrossFade(int channnelIndex, string cueName, float fadeTime, float startTime, int priority = 0)
		{
			if (channnelIndex >= 2)
			{
				global::CP.LogUtility.LogError("channnelIndex over flow.");
			}
			global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, bpmEventCoroutine);
			global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, fadeLoopCoroutine);
			int playbackIndex = GetPlaybackIndex();
			global::CriWare.CriAtomExPlayer player = players[channnelIndex];
			float volume = playerVolume;
			playbacks[playbackIndex] = PlayCoreFade(player, cueName, fadeTime, volume, startTime, priority);
			channnelInfos[channnelIndex].CueName = cueName;
			ChannnelInfo[] array = channnelInfos;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::CriWare.CriAtomExPlayback[] array2 = playbacks;
			if ((uint)playbackIndex >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)channnelIndex >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::CriWare.CriAtomExPlayback criAtomExPlayback = array2[playbackIndex];
			array[channnelIndex].PlaybackId = criAtomExPlayback.id;
			array[channnelIndex].PlaybackIndex = playbackIndex;
			return array2[playbackIndex];
		}

		public void StopFadeLoop()
		{
			global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, fadeLoopCoroutine);
		}

		public void StartFadeLoop(int channelIndex, float fadeTime)
		{
			global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, fadeLoopCoroutine);
			fadeLoopCoroutine = StartFadeLoopCore(channelIndex, fadeTime);
			CoroutineExecutor.StartCoroutine(fadeLoopCoroutine);
		}

		private global::System.Collections.IEnumerator StartFadeLoopCore(int channelIndex, float fadeTime)
		{
			players[channelIndex].SetFadeInTime(0);
			global::CriWare.CriAtomExPlayer criAtomExPlayer = players[channelIndex];
			int fadeOutTime;
			if (fadeTime * 1000f == float.PositiveInfinity)
			{
				fadeOutTime = int.MinValue;
			}
			else
			{
				float num = fadeTime * 1000f;
				fadeOutTime = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			criAtomExPlayer.SetFadeOutTime(fadeOutTime);
			long cueTime = GetCueInfo(GetChannnelInfo(channelIndex).CueName).AtomExInfo.length;
			long time = players[channelIndex].GetTime();
			long num2 = cueTime;
			long num3 = num2;
			long num4 = 0L - time;
			long num5 = time;
			long num6 = num2;
			long num7 = num5;
			yield return new global::UnityEngine.WaitForSeconds((float)(num3 + (num4 + num6 switch
			{
				0L => 0L, 
				-1L => -num7, 
				_ => num7 / num6, 
			} * num2)) / 1000f - fadeTime);
			while (true)
			{
				players[channelIndex].Stop();
				yield return new global::UnityEngine.WaitForSeconds(fadeTime);
				players[channelIndex].Start();
				yield return new global::UnityEngine.WaitForSeconds((float)cueTime / 1000f - fadeTime);
			}
		}

		public global::CriWare.CriAtomExPlayback PushPlay(int channnelIndex, string cueName, float fadeTime, float startTime)
		{
			if (channnelInfos[channnelIndex].StackCount < 2)
			{
				if (channnelIndex >= 2)
				{
					global::CP.LogUtility.LogError("channnelIndex overflow");
				}
				global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, bpmEventCoroutine);
				global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, fadeLoopCoroutine);
				ChannnelInfo[] array = channnelInfos;
				int stackCount = array[channnelIndex].StackCount;
				array[channnelIndex].StackCount = stackCount + 1;
				global::CriWare.CriAtomExPlayback[] array2 = playbacks;
				int num = array2.Length;
				if (num >= 1)
				{
					uint playbackId = array[channnelIndex].PlaybackId;
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if (((global::CriWare.CriAtomExPlayback)array2[(nint)num2]).id != playbackId)
						{
							if (num3 + 1 >= num)
							{
								break;
							}
							num2 = (uint)(num3 + 1);
							num3++;
							continue;
						}
						string bGMName = GetBGMName(channnelIndex);
						if (string.IsNullOrEmpty(bGMName))
						{
							BgmStackElement[] stackElements = channnelInfos[channnelIndex].StackElements;
							if (stackElements == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::CriWare.CriAtomExPlayback[] array3 = playbacks;
							if ((uint)num3 >= (uint)array3.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							long time = array3[(nint)num2].GetTime();
							stackElements[stackCount].BackupTime = time;
							break;
						}
						global::CP.CRI.CueInfo cueInfo = GetCueInfo(bGMName);
						if (cueInfo != null)
						{
							global::CriWare.CriAtomExPlayback[] array4 = playbacks;
							if ((uint)num3 >= (uint)array4.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							long time2 = array4[(nint)num2].GetTime();
							BgmStackElement[] stackElements2 = channnelInfos[channnelIndex].StackElements;
							if ((uint)stackCount >= (uint)stackElements2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							long length = cueInfo.AtomExInfo.length;
							ref BgmStackElement reference = ref stackElements2[stackCount];
							long num4 = time2;
							long num5 = time2;
							long num6 = length;
							long num7 = num5;
							reference.BackupTime = num4 - num6 switch
							{
								0L => 0L, 
								-1L => -num7, 
								_ => num7 / num6, 
							} * length;
							break;
						}
						channnelInfos[channnelIndex].StackElements[stackCount].BackupTime = 0L;
						break;
					}
				}
				int playbackIndex = GetPlaybackIndex();
				global::CriWare.CriAtomExPlayer[] array5 = players;
				if ((uint)channnelIndex >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ChannnelInfo[] array6 = channnelInfos;
				BgmStackElement[] stackElements3 = array6[channnelIndex].StackElements;
				if ((uint)stackCount >= (uint)stackElements3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				string cueName2 = array6[channnelIndex].CueName;
				global::CriWare.CriAtomExPlayer player = array5[channnelIndex];
				stackElements3[stackCount].BackupCueName = cueName2;
				float volume = playerVolume;
				playbacks[playbackIndex] = PlayCoreFade(player, cueName, fadeTime, volume, startTime);
				channnelInfos[channnelIndex].CueName = cueName;
				ChannnelInfo[] array7 = channnelInfos;
				if (array7 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::CriWare.CriAtomExPlayback[] array8 = playbacks;
				if ((uint)playbackIndex >= (uint)array8.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)channnelIndex >= (uint)array7.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::CriWare.CriAtomExPlayback criAtomExPlayback = array8[playbackIndex];
				array7[channnelIndex].PlaybackId = criAtomExPlayback.id;
				array7[channnelIndex].PlaybackIndex = playbackIndex;
				return array8[playbackIndex];
			}
			global::CP.LogUtility.LogError("StackCount overflow.");
			return default;
		}

		public global::CriWare.CriAtomExPlayback PopPlay(int channnelIndex, float fadeTime)
		{
			if (channnelInfos[channnelIndex].StackCount >= 1)
			{
				if (channnelIndex > 1)
				{
					global::CP.LogUtility.LogError("channnelIndex overflow");
				}
				global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, bpmEventCoroutine);
				global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, fadeLoopCoroutine);
				ChannnelInfo[] array = channnelInfos;
				int stackCount = array[channnelIndex].StackCount;
				array[channnelIndex].StackCount = stackCount + -1;
				global::CriWare.CriAtomExPlayback[] array2 = playbacks;
				int num = array2.Length;
				BgmStackElement[] stackElements;
				float startTime;
				if (num >= 1)
				{
					uint playbackId = array[channnelIndex].PlaybackId;
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if (((global::CriWare.CriAtomExPlayback)array2[(nint)num2]).id != playbackId)
						{
							if (num3 + 1 < num)
							{
								num2 = (uint)(num3 + 1);
								num3++;
								continue;
							}
							stackElements = array[channnelIndex].StackElements;
							startTime = 0f;
							break;
						}
						stackElements = array[channnelIndex].StackElements;
						startTime = (float)stackElements[stackCount + -1].BackupTime / 1000f;
						break;
					}
				}
				else
				{
					stackElements = array[channnelIndex].StackElements;
					startTime = 0f;
				}
				if (HasCueSheet(stackElements[stackCount + -1].BackupCueName))
				{
					int playbackIndex = GetPlaybackIndex();
					global::CriWare.CriAtomExPlayer[] array3 = players;
					if ((uint)channnelIndex >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					BgmStackElement[] stackElements2 = channnelInfos[channnelIndex].StackElements;
					if ((uint)(stackCount + -1) >= (uint)stackElements2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::CriWare.CriAtomExPlayer player = array3[channnelIndex];
					string backupCueName = stackElements2[stackCount + -1].BackupCueName;
					float volume = playerVolume;
					playbacks[playbackIndex] = PlayCoreFade(player, backupCueName, fadeTime, volume, startTime);
					ChannnelInfo[] array4 = channnelInfos;
					string backupCueName2 = array4[channnelIndex].StackElements[stackCount + -1].BackupCueName;
					array4[channnelIndex].CueName = backupCueName2;
					ChannnelInfo[] array5 = channnelInfos;
					if (array5 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::CriWare.CriAtomExPlayback[] array6 = playbacks;
					if ((uint)playbackIndex >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)channnelIndex >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::CriWare.CriAtomExPlayback criAtomExPlayback = array6[playbackIndex];
					array5[channnelIndex].PlaybackId = criAtomExPlayback.id;
					array5[channnelIndex].PlaybackIndex = playbackIndex;
					return array6[playbackIndex];
				}
				global::CP.LogUtility.LogError(channnelInfos[channnelIndex].StackElements[stackCount + -1].BackupCueName + "は再生できません。");
				return default;
			}
			global::CP.LogUtility.LogError("StackCount invalid.");
			return default;
		}

		public void Pause()
		{
			players[0].Pause();
			players[1].Pause();
		}

		public void Resume()
		{
			players[0].Resume(global::CriWare.CriAtomEx.ResumeMode.PausedPlayback);
			players[1].Resume(global::CriWare.CriAtomEx.ResumeMode.PausedPlayback);
		}

		public void StopIngame()
		{
			ingamePlayer.Stop();
		}

		public void PauseIngame(long time)
		{
			ingamePlayer.SetStartTime(time);
			ingamePlayer.Pause();
		}

		public void ResumeIngame(long time)
		{
			ingamePlayer.SetStartTime(time);
			ingamePlayer.Resume(global::CriWare.CriAtomEx.ResumeMode.AllPlayback);
		}

		public void ResumePreparedPlaybackIngame()
		{
			ingamePlayer.Resume(global::CriWare.CriAtomEx.ResumeMode.AllPlayback);
		}

		public void PauseVirtualLive()
		{
			vrPlayer.Pause();
		}

		public void ResumeVirtualLive()
		{
			vrPlayer.Resume(global::CriWare.CriAtomEx.ResumeMode.PausedPlayback);
		}

		public void StopBgmFadeOut(int channnelIndex, float fadeTime)
		{
			StopCoreFade(players[channnelIndex], fadeTime);
			ChannnelInfo[] array = channnelInfos;
			string empty = string.Empty;
			array[channnelIndex].CueName = empty;
		}

		public void StopBgmFadeOutForVR(float fadeTime)
		{
			StopCoreFade(vrPlayer, fadeTime);
		}

		public void UpdateVirtualLiveAisac(string controlName, float value)
		{
			vrPlayer.SetAisacControl(controlName, value);
			vrPlayer.UpdateAll();
		}

		public void SetupBPMEventHandler(int channnelIndex, int bpm)
		{
			channnelInfos[channnelIndex].Bpm = bpm;
			bpmEventCoroutine = BpmEventCoroutine(channnelIndex);
			CoroutineExecutor.StartCoroutine(bpmEventCoroutine);
		}

		public void SetFirstBlockIndex(int channnelIndex, int blockIndex)
		{
			players[channnelIndex].SetFirstBlockIndex(blockIndex);
		}

		private global::System.Collections.IEnumerator BpmEventCoroutine(int channnelIndex)
		{
			ChannnelInfo[] array = channnelInfos;
			if ((uint)channnelIndex >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::CriWare.CriAtomExPlayback[] array2 = playbacks;
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::CriWare.CriAtomExPlayback playback = array2[array[channnelIndex].PlaybackIndex];
			int bpm = channnelInfos[channnelIndex].Bpm;
			BGMPlayer bGMPlayer = this;
			long num;
			if (60f / (float)bpm * 1000f == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = 60f / (float)bpm * 1000f;
				num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			bGMPlayer.Interval2Beat = (num & 0x7FFFFFFFFFFFFFFFL) << 1;
			BGMPlayer bGMPlayer2 = this;
			long num3;
			if (60f / (float)bpm * 1000f == float.PositiveInfinity)
			{
				num3 = long.MinValue;
			}
			else
			{
				float num4 = 60f / (float)bpm * 1000f;
				num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
			}
			bGMPlayer2.Interval1Beat = (num3 & 0x3FFFFFFFFFFFFFFFL) << 2;
			BGMPlayer bGMPlayer3 = this;
			long num5;
			if (60f / (float)bpm * 1000f == float.PositiveInfinity)
			{
				num5 = long.MinValue;
			}
			else
			{
				float num6 = 60f / (float)bpm * 1000f;
				num5 = ((num6 != num6) ? 0L : ((!(num6 < 9.223372E+18f)) ? long.MaxValue : ((num6 > -9.223372E+18f) ? ((long)num6) : long.MinValue)));
			}
			long num7;
			if (num5 >= 0L)
			{
				if (60f / (float)bpm * 1000f == float.PositiveInfinity)
				{
					num7 = long.MinValue;
				}
				else
				{
					float num8 = 60f / (float)bpm * 1000f;
					num7 = ((num8 != num8) ? 0L : ((!(num8 < 9.223372E+18f)) ? long.MaxValue : ((num8 > -9.223372E+18f) ? ((long)num8) : long.MinValue)));
				}
			}
			else
			{
				long num9;
				if (60f / (float)bpm * 1000f == float.PositiveInfinity)
				{
					num9 = long.MinValue;
				}
				else
				{
					float num10 = 60f / (float)bpm * 1000f;
					num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372E+18f)) ? long.MaxValue : ((num10 > -9.223372E+18f) ? ((long)num10) : long.MinValue)));
				}
				num7 = num9 + 1L;
			}
			bGMPlayer3.Interval8Beat = (long)((ulong)num7 >> 1 << 1) >> 1;
			BGMPlayer bGMPlayer4 = this;
			long num11;
			if (60f / (float)bpm * 1000f == float.PositiveInfinity)
			{
				num11 = long.MinValue;
			}
			else
			{
				float num12 = 60f / (float)bpm * 1000f;
				num11 = ((num12 != num12) ? 0L : ((!(num12 < 9.223372E+18f)) ? long.MaxValue : ((num12 > -9.223372E+18f) ? ((long)num12) : long.MinValue)));
			}
			bGMPlayer4.Interval4Beat = num11;
			long time = playback.GetTime();
			long num13 = Interval8Beat;
			long num14 = time;
			long num15 = time;
			long num16 = num13;
			long num17 = num15;
			long prevTime8 = num14 - num16 switch
			{
				0L => 0L, 
				-1L => -num17, 
				_ => num17 / num16, 
			} * num13;
			long num18 = Interval4Beat;
			long num19 = time;
			long num20 = time;
			long num21 = num18;
			long num22 = num20;
			long prevTime9 = num19 - num21 switch
			{
				0L => 0L, 
				-1L => -num22, 
				_ => num22 / num21, 
			} * num18;
			long num23 = Interval2Beat;
			long num24 = time;
			long num25 = time;
			long num26 = num23;
			long num27 = num25;
			long prevTime10 = num24 - num26 switch
			{
				0L => 0L, 
				-1L => -num27, 
				_ => num27 / num26, 
			} * num23;
			long num28 = Interval1Beat;
			long num29 = time;
			long num30 = time;
			long num31 = num28;
			long num32 = num30;
			long prevTime11 = num29 - num31 switch
			{
				0L => 0L, 
				-1L => -num32, 
				_ => num32 / num31, 
			} * num28;
			while (playback.GetStatus() != global::CriWare.CriAtomExPlayback.Status.Removed)
			{
				long time2 = playback.GetTime();
				long num33 = Interval8Beat;
				long num34 = prevTime8;
				long num35 = time2;
				long num36 = time2;
				long num37 = num33;
				long num38 = num36;
				if (num35 - num37 switch
				{
					0L => 0L, 
					-1L => -num38, 
					_ => num38 / num37, 
				} * num33 < num34)
				{
					global::CP.SystemUtility.SafeCallback(this.OnTick8Beat);
				}
				long num39 = time2;
				long num40 = time2;
				long num41 = num33;
				long num42 = num40;
				prevTime8 = num39 - num41 switch
				{
					0L => 0L, 
					-1L => -num42, 
					_ => num42 / num41, 
				} * num33;
				long num43 = Interval4Beat;
				long num44 = prevTime9;
				long num45 = time2;
				long num46 = time2;
				long num47 = num43;
				long num48 = num46;
				if (num45 - num47 switch
				{
					0L => 0L, 
					-1L => -num48, 
					_ => num48 / num47, 
				} * num43 < num44)
				{
					global::CP.SystemUtility.SafeCallback(this.OnTick4Beat);
				}
				long num49 = time2;
				long num50 = time2;
				long num51 = num43;
				long num52 = num50;
				prevTime9 = num49 - num51 switch
				{
					0L => 0L, 
					-1L => -num52, 
					_ => num52 / num51, 
				} * num43;
				long num53 = Interval2Beat;
				long num54 = prevTime10;
				long num55 = time2;
				long num56 = time2;
				long num57 = num53;
				long num58 = num56;
				if (num55 - num57 switch
				{
					0L => 0L, 
					-1L => -num58, 
					_ => num58 / num57, 
				} * num53 < num54)
				{
					global::CP.SystemUtility.SafeCallback(this.OnTick2Beat);
				}
				long num59 = time2;
				long num60 = time2;
				long num61 = num53;
				long num62 = num60;
				prevTime10 = num59 - num61 switch
				{
					0L => 0L, 
					-1L => -num62, 
					_ => num62 / num61, 
				} * num53;
				long num63 = Interval1Beat;
				long num64 = prevTime11;
				long num65 = time2;
				long num66 = time2;
				long num67 = num63;
				long num68 = num66;
				if (num65 - num67 switch
				{
					0L => 0L, 
					-1L => -num68, 
					_ => num68 / num67, 
				} * num63 >= num64)
				{
					long num69 = time2;
					long num70 = time2;
					long num71 = num63;
					long num72 = num70;
					prevTime11 = num69 - num71 switch
					{
						0L => 0L, 
						-1L => -num72, 
						_ => num72 / num71, 
					} * num63;
					yield return null;
				}
				else
				{
					global::CP.SystemUtility.SafeCallback(this.OnTick1Beat);
					long num73 = time2;
					long num74 = time2;
					long num75 = num63;
					long num76 = num74;
					prevTime11 = num73 - num75 switch
					{
						0L => 0L, 
						-1L => -num76, 
						_ => num76 / num75, 
					} * num63;
					yield return null;
				}
			}
			bpmEventCoroutine = null;
		}

		public ChannnelInfo GetChannnelInfo(int index)
		{
			ChannnelInfo[] array = channnelInfos;
			if ((uint)index >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[index];
		}

		public string GetBGMName(int index)
		{
			return channnelInfos[index].CueName;
		}

		public int GetBGMStackCount(int index)
		{
			return channnelInfos[index].StackCount;
		}

		public void ResetOutGameStackCount()
		{
			ChannnelInfo[] array = channnelInfos;
			int num = array.Length;
			for (long num2 = 0L; num2 < num; num2++)
			{
				array[(nint)num2].StackCount = 0;
				if (num2 + 1L == 2L)
				{
					break;
				}
			}
		}

		public float GetRmslevel(int channnel = 0)
		{
			return analyzer.GetRms(0);
		}

		public void GetSpectrumLevels(ref float[] buffers)
		{
			analyzer.GetSpectrumLevels(ref buffers);
		}

		public void GetIngameSpectrumLevels(ref float[] buffers)
		{
			global::CriWare.CriAtomExOutputAnalyzer criAtomExOutputAnalyzer = ingameAnalyzer;
			if (criAtomExOutputAnalyzer != null)
			{
				criAtomExOutputAnalyzer.GetSpectrumLevels(ref buffers);
				return;
			}
			float[] array = buffers;
			global::System.Array.Clear(array, 0, array.Length);
		}

		public void SetAisacVolume(float value)
		{
			aisacBgmVolume = value;
			global::CriWare.CriAtomExCategory.SetAisacControl("BGM", "VOL_BGM_SCE", value);
		}

		public void SetIngamePlayerFadeInTime(int ms)
		{
			ingamePlayer.SetFadeInTime(ms);
		}

		public void StopIngamePlayerWithFade(float fadeTimeSec)
		{
			global::CriWare.CriAtomExPlayer criAtomExPlayer = ingamePlayer;
			int fadeOutTime;
			if (fadeTimeSec * 1000f == float.PositiveInfinity)
			{
				fadeOutTime = int.MinValue;
			}
			else
			{
				float num = fadeTimeSec * 1000f;
				fadeOutTime = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			criAtomExPlayer.SetFadeOutTime(fadeOutTime);
			ingamePlayer.Stop();
		}

		public bool IsIngamePlayerFading()
		{
			return ingamePlayer.IsFading();
		}

		public void Cleanup3DPlayer()
		{
			vr3dPlayer.Set3dSource(null);
			vr3dPlayer.Set3dListener(null);
		}

		public void SetValueToBGMAISAC(int channnelIndex, string controlName, float aisacValue)
		{
			global::CriWare.CriAtomExPlayer criAtomExPlayer = players[channnelIndex];
			criAtomExPlayer.SetAisacControl(controlName, aisacValue);
			criAtomExPlayer.UpdateAll();
		}

		public override void Destroy()
		{
			analyzer.DetachExPlayer();
			analyzer.Dispose();
			analyzer = null;
			global::CriWare.CriAtomExOutputAnalyzer criAtomExOutputAnalyzer = ingameAnalyzer;
			if (criAtomExOutputAnalyzer != null)
			{
				criAtomExOutputAnalyzer.DetachExPlayer();
				ingameAnalyzer.Dispose();
				ingameAnalyzer = null;
			}
			this.OnTick1Beat = null;
			this.OnTick2Beat = null;
			this.OnTick4Beat = null;
			this.OnTick8Beat = null;
		}
	}
}
