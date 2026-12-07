using System;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Live;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class LiveNoteSettingDialog : Common2ButtonDialog
	{
		private const string SoundAssetName = "SE_TIMING_CHECK";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _fingerImage;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _noteSpeed;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _noteTiming;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _noteShowRate;

		[global::UnityEngine.SerializeField]
		private LiveNotesSettingPreview _settingPreview;

		private uint _cueId;

		private global::Sekai.Live.MusicScore _musicScore;

		private bool _isPlaying;

		public global::System.Action<(float timingAdjust, float noteSpeed, float noteShowRate)> OnDecide;

		private global::DG.Tweening.Tweener _fingerTween;

		private float _currentMusicTimeMs;

		private int _noteSkinIndex;

		public void Setup((float timingAdjust, float noteSpeed) setting, int noteSkinIndex)
		{
			_noteSkinIndex = noteSkinIndex;
			float noteShowRate = LiveSettingData.LoadFromStorage().NoteShowRate;
			_noteSpeed.Setup(variationValues: global::Sekai.Live.LiveConfig.VariationValues[0], format: string.Empty, onUpdateAction: OnUpdateSpeedValue, value: setting.noteSpeed, minValue: 1, maxValue: 12, stringFormat: "F2");
			float[][] variationValues = global::Sekai.Live.LiveConfig.VariationValues;
			_noteTiming.Setup(variationValues: variationValues[0], format: string.Empty, onUpdateAction: OnUpdateTimingValue, value: setting.timingAdjust, minValue: -20, maxValue: 20, stringFormat: "F2");
			float[][] variationValues2 = global::Sekai.Live.LiveConfig.VariationValues;
			_noteShowRate.Setup((1f - noteShowRate) * 100f, 0, 100, variationValues2[2], string.Empty, "F0", OnUpdateNoteShowRateValue);
			_currentMusicTimeMs = 0f;
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			global::Cysharp.Threading.Tasks.UniTask uniTask = SetupCoroutine();
			_settingPreview.gameObject.SetActive(value: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupCoroutine()
		{
			_fingerTween?.Kill();
			_fingerImage.gameObject.SetActive(value: true);
			_fingerImage.color = ColorUtility.WHITE_ALPHA_1;
			_fingerTween = _fingerImage.DOColor(ColorUtility.WHITE_ALPHA_0, 0.5f).SetDelay(2f).OnComplete(() =>
			{
				_fingerImage.gameObject.SetActive(value: false);
			});
			global::UnityEngine.UI.GraphicRaycaster graphicRaycaster = GetComponent<global::UnityEngine.UI.GraphicRaycaster>();
			if (graphicRaycaster == null)
			{
				global::UnityEngine.Canvas componentInParent = GetComponentInParent<global::UnityEngine.Canvas>();
				if (componentInParent != null)
				{
					graphicRaycaster = componentInParent.GetComponent<global::UnityEngine.UI.GraphicRaycaster>();
				}
				if (graphicRaycaster == null)
				{
					graphicRaycaster = gameObject.AddComponent<global::UnityEngine.UI.GraphicRaycaster>();
				}
			}
			_settingPreview.Setup(graphicRaycaster, _noteSkinIndex);
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Pause();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(AssetBundleNames.GetLiveNoteSeAssetPathName(global::Sekai.Live.LiveConfig.NoteSeName));
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Load("SE_TIMING_CHECK", "SE_TIMING_CHECK.acb");
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			global::System.GC.Collect(0, global::System.GCCollectionMode.Optimized, blocking: false);
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			_isPlaying = true;
			LiveStart("SE_TIMING_CHECK");
		}

		protected void LiveStart(string soundAssetName)
		{
			if (_isPlaying)
			{
				_cueId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameBGM(soundAssetName, 0f, null, loop: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumeIngame(0L);
			}
		}

		private void LateUpdate()
		{
			if (_isPlaying)
			{
				UpdateNote();
			}
		}

		private void UpdateNote()
		{
			long audioSyncedUnityTimer = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetAudioSyncedUnityTimer();
			UIPartsNumericSelector noteTiming = _noteTiming;
			_currentMusicTimeMs = audioSyncedUnityTimer;
			LiveNotesSettingPreview settingPreview = _settingPreview;
			float value = noteTiming.Value;
			settingPreview.UpdateNote((float)audioSyncedUnityTimer / 1000f + value * (1f / 60f));
		}

		private void OnUpdateSpeedValue()
		{
			UIPartsNumericSelector noteSpeed = _noteSpeed;
			_settingPreview.NoteSpeed = noteSpeed.Value;
		}

		private void OnUpdateTimingValue()
		{
			UIPartsNumericSelector noteTiming = _noteTiming;
			_settingPreview.NoteTiming = noteTiming.Value;
		}

		private void OnUpdateNoteShowRateValue()
		{
			UIPartsNumericSelector noteShowRate = _noteShowRate;
			_settingPreview.NoteShowRate = LiveSettingData.CalculateNoteShowRate(noteShowRate.Value);
		}

		protected override void OnClickOK()
		{
			LiveSettingData liveSettingData = LiveSettingData.LoadFromStorage();
			liveSettingData.NoteSpeed = _noteSpeed.Value;
			liveSettingData.TimingAdjustData = _noteTiming.Value;
			liveSettingData.SetNoteShowRate(_noteShowRate.Value);
			LiveSettingData.SaveToStorage(liveSettingData);
			UIPartsNumericSelector noteTiming = _noteTiming;
			global::System.Action<(float, float, float)> onDecide = OnDecide;
			float value = noteTiming.Value;
			float value2 = _noteSpeed.Value;
			float value3 = _noteShowRate.Value;
			(float, float, float) tuple = default;
			global::CP.SystemUtility.SafeCallback(onDecide, (value, value2, value3));
			base.OnClickOK();
			_settingPreview.gameObject.SetActive(value: false);
		}

		protected override void OnClickCancel()
		{
			base.OnClickOK();
			_settingPreview.gameObject.SetActive(value: false);
		}

		private void OnEnable()
		{
			NativeInput.Enable();
		}

		private void OnDisable()
		{
			if (_isPlaying)
			{
				_isPlaying = false;
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(_cueId);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Resume();
			_fingerTween?.Kill(complete: true);
			_fingerImage.color = ColorUtility.WHITE_ALPHA_0;
			NativeInput.Disable();
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask = SetupCoroutine();
			}
		}
	}
}
