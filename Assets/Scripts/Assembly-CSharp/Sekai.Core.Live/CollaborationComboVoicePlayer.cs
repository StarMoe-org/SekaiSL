using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;

namespace Sekai.Core.Live
{
	public sealed class CollaborationComboVoicePlayer : global::System.IDisposable
	{
		public enum PlayingState
		{
			None,
			Playing
		}

		private const float DEFAULT_VOICE_DURATION_SECONDS = 1.5f;

		private const float VOICE_DURATION_MARGIN_SECONDS = 0.1f;

		private const string COMBO_VOICE_ACB_NAME = "collabo_rhythm_game_se";

		private readonly CollaborationComboVoiceModel _collaborationComboVoiceModel;

		private readonly bool _shouldPlayVoice;

		private readonly global::System.Collections.Generic.Dictionary<int, float> _cueDurationCache;

		private global::System.Threading.CancellationTokenSource _voiceEndWaitCancellationTokenSource;

		private PlayingState _currentPlayingState;

		public bool IsPlaying => _currentPlayingState == PlayingState.Playing;

		public CollaborationComboVoicePlayer(bool shouldPlayVoice)
		{
			_shouldPlayVoice = shouldPlayVoice;
			_collaborationComboVoiceModel = new CollaborationComboVoiceModel();
			_cueDurationCache = new global::System.Collections.Generic.Dictionary<int, float>();
			_currentPlayingState = PlayingState.None;
			InitializeCueDurationCache();
		}

		public void Dispose()
		{
			_voiceEndWaitCancellationTokenSource.SafeCancel();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _voiceEndWaitCancellationTokenSource);
			_cueDurationCache.Clear();
		}

		public string GetComboVoiceCueName(int comboCount)
		{
			if (_shouldPlayVoice)
			{
				return _collaborationComboVoiceModel.GetMatchedComboVoiceThresholdCount(comboCount);
			}
			return string.Empty;
		}

		public void PlayComboVoice(int comboCount)
		{
			string comboVoiceCueName = GetComboVoiceCueName(comboCount);
			if (!string.IsNullOrEmpty(comboVoiceCueName))
			{
				float cueDuration = GetCueDuration(comboCount);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(comboVoiceCueName);
				_voiceEndWaitCancellationTokenSource.SafeCancel();
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _voiceEndWaitCancellationTokenSource);
				_voiceEndWaitCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				WaitVoiceEnd(_voiceEndWaitCancellationTokenSource.Token, cueDuration).Forget();
			}
		}

		private void InitializeCueDurationCache()
		{
			if (!_shouldPlayVoice)
			{
				return;
			}
			try
			{
				global::CriWare.CriAtomExAcb acb = global::CriWare.CriAtom.GetAcb("collabo_rhythm_game_se");
				if (acb == null)
				{
					return;
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, string> item in (global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<int, string>>)(global::System.Collections.Generic.Dictionary<int, string>)_collaborationComboVoiceModel.ComboVoiceCueNames)
				{
					if (acb.GetCueInfo(item.Value, out var info))
					{
						_cueDurationCache[item.Key] = (float)info.length / 1000f + 0.1f;
					}
				}
			}
			catch (global::System.Exception)
			{
			}
		}

		private float GetCueDuration(int comboCount)
		{
			float value;
			return (!_cueDurationCache.TryGetValue(comboCount, out value)) ? 1.5f : value;
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitVoiceEnd(global::System.Threading.CancellationToken cancellationToken, float voiceDuration)
		{
			try
			{
				_currentPlayingState = PlayingState.Playing;
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(voiceDuration), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.OperationCanceledException))
				{
					throw ex;
				}
			}
			_currentPlayingState = PlayingState.None;
		}

		private void DisposeCancellationTokenSource()
		{
			_voiceEndWaitCancellationTokenSource.SafeCancel();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _voiceEndWaitCancellationTokenSource);
		}
	}
}
