#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

#if UNITY_2018_1_OR_NEWER && CRIWARE_TIMELINE_1_OR_NEWER

using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare {

namespace CriTimeline.Atom
{
	public struct CriAtomClipPlayConfig {
		readonly public CriAtomClipBase clip;
		readonly public long startTimeMs;
		readonly public double speedRate;
		readonly public bool loop;

		public CriAtomClipPlayConfig(
			CriAtomClipBase clip,
			long startTimeMs,
			double speedRate,
			bool loop
			) {
			this.clip = clip;
			this.startTimeMs = startTimeMs;
			this.speedRate = speedRate;
			this.loop = loop;
		}
	}

	[Serializable]
	public class CriAtomBehaviour : PlayableBehaviour {
		[Range(0.0f, 1.0f)]
		public float volume = 1f;
		[Range(-1200.0f, 1200.0f)]
		public float pitch = 0f;
		[Range(0.0f, 1.0f)]
		public float AISACValue = 0f;

		static private int cPreviewStopTimeMs = 500;

		private CriAtomExAcb m_acb = null;

		public CriAtomExPlayback playback { get; private set; }
		private bool _IsClipPlaying = false;
		public bool IsClipPlaying { get { return _IsClipPlaying; } private set { _IsClipPlaying = value; } }
		private double _CueLength = 0;
		public double CueLength { get { return _CueLength; } private set { _CueLength = value; } }

		public override void OnGraphStop(Playable playable) {
			base.OnGraphStop(playable);

			this.IsClipPlaying = false;
		}

		public void Play(CriAtomSourceBase atomSource, CriAtomClipPlayConfig config) {
			this.IsClipPlaying = true;

			if (atomSource == null) {
				return;
			}

			m_acb = config.clip.GetAcb();
			if (m_acb != null) {
				atomSource.player.SetCue(m_acb, config.clip.CueName);
				this.CueLength = GetCueLengthSec(m_acb, config.clip.CueName);

				if (this.playback.status != CriAtomExPlayback.Status.Removed) {
					this.playback.Stop();
				}

				var getStartTime = atomSource.player.GetParameterUint32(CriAtomEx.Parameter.StartTime);
				atomSource.player.SetStartTime(config.startTimeMs);
				atomSource.player.Loop(config.loop);
				this.playback = atomSource.player.Start();
				atomSource.player.SetStartTime(getStartTime);
			}
		}

		public void PreviewPlay(Guid trackId, bool instantStop, CriAtomClipPlayConfig config) {
			this.IsClipPlaying = true;

			var acb = CriAtomTimelinePreviewer.Instance.GetAcb(config.clip.AcbPath, config.clip.AwbPath);
			if (acb != null) {
				CriAtomTimelinePreviewer.Instance.SetCue(trackId, acb, config.clip.CueName);
				this.CueLength = GetCueLengthSec(acb, config.clip.CueName);

				if (this.playback.status != CriAtomExPlayback.Status.Removed) {
					this.playback.Stop();
				}

				CriAtomTimelinePreviewer.Instance.SetStartTime(trackId, config.startTimeMs);
				CriAtomTimelinePreviewer.Instance.SetLoop(trackId, config.loop);
				this.playback = CriAtomTimelinePreviewer.Instance.Play(trackId);
				if (instantStop) {
					WaitAndStop();
				}
			}
		}

		private void WaitAndStop() {
			var thread = new Thread(() => {
				Thread.Sleep(cPreviewStopTimeMs);
				this.Stop(true);
			});
			thread.Start();
		}

		public void Stop(bool noReleaseTime = false, bool flagResetOnly = false) {
			if (!flagResetOnly) {
                this.playback.Stop(noReleaseTime);
            }
			this.IsClipPlaying = false;
		}

		private double GetCueLengthSec(CriAtomExAcb acb, string cueName) {
			CriAtomEx.WaveformInfo waveInfo;
			if (acb != null && acb.GetWaveFormInfo(cueName, out waveInfo) == true) {
				return waveInfo.numSamples / (double)waveInfo.samplingRate;
			} else {
				return 0;
			}
		}
	}
}

} //namespace CriWare

#endif
#else
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Playables;

namespace CriWare.CriTimeline.Atom
{
	[global::System.SerializableAttribute]
	public class CriAtomBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float volume = 1f;

		[global::UnityEngine.RangeAttribute(-1200f, 1200f)]
		public float pitch;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float AISACValue;

		private static int cPreviewStopTimeMs = 500;

		private global::CriWare.CriAtomExAcb m_acb;

		private string m_lastCueSheetPath;

		internal bool _IsClipPlaying;

		private double _CueLength;

		public global::CriWare.CriAtomExPlayback playback { get; private set; }

		public bool IsClipPlaying
		{
			get
			{
				return _IsClipPlaying;
			}
			private set
			{
				_IsClipPlaying = value;
			}
		}

		public double CueLength
		{
			get
			{
				return _CueLength;
			}
			private set
			{
				_CueLength = value;
			}
		}

		public override void OnGraphStop(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStop(playable);
			_IsClipPlaying = false;
		}

		public void Play(global::CriWare.CriAtomSourceBase atomSource, CriAtomClipPlayConfig config)
		{
			_IsClipPlaying = true;
			if (atomSource == null)
			{
				return;
			}
			if (config.clip.AcbPath != m_lastCueSheetPath)
			{
				m_acb = config.clip.GetAcb();
			}
			global::CriWare.CriAtomExAcb acb = m_acb;
			if (acb != null)
			{
				atomSource.player.SetCue(acb, config.clip.CueName);
				_CueLength = GetCueLengthSec(m_acb, config.clip.CueName);
				m_lastCueSheetPath = config.clip.AcbPath;
				if (((global::CriWare.CriAtomExPlayback)playback).status != global::CriWare.CriAtomExPlayback.Status.Removed)
				{
					((global::CriWare.CriAtomExPlayback)playback).Stop();
				}
				if (_CueLength > 0.0)
				{
					uint parameterUint = atomSource.player.GetParameterUint32(global::CriWare.CriAtomEx.Parameter.StartTime);
					atomSource.player.SetStartTime(config.startTimeMs);
					atomSource.player.Loop(config.loop);
					playback = atomSource.player.Start();
					atomSource.player.SetStartTime(parameterUint);
				}
			}
		}

		public void PreviewPlay(global::System.Guid trackId, bool instantStop, CriAtomClipPlayConfig config)
		{
			_IsClipPlaying = true;
			global::CriWare.CriAtomExAcb acb = CriAtomTimelinePreviewer.Instance.GetAcb(config.clip.AcbPath, config.clip.AwbPath);
			if (acb == null)
			{
				return;
			}
			CriAtomTimelinePreviewer.Instance.SetCue(trackId, acb, config.clip.CueName);
			double cueLengthSec = GetCueLengthSec(acb, config.clip.CueName);
			global::CriWare.CriAtomExPlayback criAtomExPlayback = playback;
			_CueLength = cueLengthSec;
			if (criAtomExPlayback.status != global::CriWare.CriAtomExPlayback.Status.Removed)
			{
				((global::CriWare.CriAtomExPlayback)playback).Stop();
			}
			if (_CueLength > 0.0)
			{
				CriAtomTimelinePreviewer.Instance.SetStartTime(trackId, config.startTimeMs);
				CriAtomTimelinePreviewer.Instance.SetLoop(trackId, config.loop);
				playback = CriAtomTimelinePreviewer.Instance.Play(trackId);
				if (instantStop)
				{
					WaitAndStop();
				}
			}
		}

		private void WaitAndStop()
		{
			new global::System.Threading.Thread(() =>
			{
				global::System.Threading.Thread.Sleep(cPreviewStopTimeMs);
				((global::CriWare.CriAtomExPlayback)playback).Stop(ignoresReleaseTime: true);
				_IsClipPlaying = false;
			}).Start();
		}

		public void Stop(bool noReleaseTime = false)
		{
			((global::CriWare.CriAtomExPlayback)playback).Stop(noReleaseTime);
			_IsClipPlaying = false;
		}

		private double GetCueLengthSec(global::CriWare.CriAtomExAcb acb, string cueName)
		{
			if (acb == null)
			{
				return 0.0;
			}
			if (!acb.GetWaveFormInfo(cueName, out var info))
			{
				return 0.0;
			}
			return (double)info.numSamples / (double)info.samplingRate;
		}
	}
}

#endif
