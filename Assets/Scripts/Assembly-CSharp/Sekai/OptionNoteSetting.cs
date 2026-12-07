using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class OptionNoteSetting : global::UnityEngine.MonoBehaviour
	{
		private const int MAX_ALPHA = 100;

		private const int MIN_ALPHA = 10;

		private const int ALPHA_INTERVAL = 5;

		private const float LONG_TEST_SE_DELAY = 2f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _skinChangeLeft;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _skinChangeRight;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _notesSkinPreview;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _longNoteAlpha;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _longNotePreviewBackGround;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _longNotePreview;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _guideAlpha;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _guidePreviewBackGround;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _guidePreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _tapSeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _tapSeChangeLeft;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _tapSeChangeRight;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _testTapSeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _testFlickSeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _testLongSeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _testTraceSeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _notesPreviewImage;

		private LiveSettingData _settings;

		private int _noteSeIndex;

		private uint _currentPlaySeId;

		public int NoteSkinIndex { get; private set; }

		public void Setup(LiveSettingData settings)
		{
			_settings = settings;
			int noteSkinIndex = settings.NoteSkinIndex;
			int noteSeIndex = settings.NoteSeIndex;
			NoteSkinIndex = noteSkinIndex;
			_noteSeIndex = noteSeIndex;
			UpdateTapSeText();
			_skinChangeLeft.RemoveAllAndAddListener(OnClickNotesKindDown);
			_skinChangeRight.RemoveAllAndAddListener(OnClickNotesKindUp);
			SetupLongNoteAlpha();
			SetupGuideAlpha();
			_tapSeChangeLeft.RemoveAllAndAddListener(OnClickTapSeDown);
			_tapSeChangeRight.RemoveAllAndAddListener(OnClickTapSeUp);
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(AssetBundleNames.GetLiveNoteSeAssetPathName(global::Sekai.Live.LiveConfig.NoteSeName));
			_testTapSeButton.RemoveAllAndAddListener(() =>
			{
				PlayTestSe(global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT);
			});
			_testFlickSeButton.RemoveAllAndAddListener(() =>
			{
				PlayTestSe(global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK);
			});
			_testLongSeButton.RemoveAllAndAddListener(() =>
			{
				PlayTestSe(global::Sekai.Live.LiveSoundDefine.SE_LIVE_LONG, isElapsedStop: true);
			});
			_testTraceSeButton.RemoveAllAndAddListener(() =>
			{
				PlayTestSe(global::Sekai.Live.LiveSoundDefine.SE_LIVE_TRACE);
			});
			_longNotePreviewBackGround.texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture>(global::Sekai.Live.LiveConfig.NotePreviewDialogBundleName, "bg_notes_long_preview.png");
			_guidePreviewBackGround.texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture>(global::Sekai.Live.LiveConfig.NotePreviewDialogBundleName, "bg_notes_long_preview.png");
			UpdateSkinSetting();
			UpdateLineAlpha();
		}

		private void PlayTestSe(string cueName, bool isElapsedStop = false)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Stop(_currentPlaySeId, !isElapsedStop);
			uint seId = (_currentPlaySeId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(cueName));
			if (isElapsedStop)
			{
				ElapsedStopSe(seId).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ElapsedStopSe(uint seId)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Stop(seId, requireCallBack: false);
		}

		private void UpdateLineAlpha()
		{
			UIPartsNumericSelector longNoteAlpha = _longNoteAlpha;
			_longNotePreview.CrossFadeAlpha(longNoteAlpha.Value / 100f, 0.1f, ignoreTimeScale: true);
			UIPartsNumericSelector guideAlpha = _guideAlpha;
			_guidePreview.CrossFadeAlpha(guideAlpha.Value / 100f, 0.1f, ignoreTimeScale: true);
		}

		private void OnClickNotesKindDown()
		{
			int num = NoteSkinIndex;
			NoteSkinIndex = num + -1;
			if (num + -1 < 0)
			{
				NoteSkinIndex = ClientConfig.Live.CustomNoteSkinCount + -1;
			}
			UpdateSkinSetting();
		}

		private void OnClickNotesKindUp()
		{
			int num = NoteSkinIndex;
			NoteSkinIndex = num + 1;
			if (num + 1 >= ClientConfig.Live.CustomNoteSkinCount)
			{
				NoteSkinIndex = 0;
			}
			UpdateSkinSetting();
		}

		private void OnClickTapSeDown()
		{
			int noteSeIndex = _noteSeIndex;
			_noteSeIndex = noteSeIndex + -1;
			if (noteSeIndex + -1 < 0)
			{
				_noteSeIndex = ClientConfig.Live.CustomNoteSeCount + -1;
			}
			UpdateTapSeSetting();
		}

		private void OnClickTapSeUp()
		{
			int noteSeIndex = _noteSeIndex;
			_noteSeIndex = noteSeIndex + 1;
			if (noteSeIndex + 1 >= ClientConfig.Live.CustomNoteSeCount)
			{
				_noteSeIndex = 0;
			}
			UpdateTapSeSetting();
		}

		private void SetupLongNoteAlpha()
		{
			float noteAlpha = _settings.GetNoteAlpha();
			UIPartsNumericSelector longNoteAlpha = _longNoteAlpha;
			string empty = string.Empty;
			global::System.Action onUpdateAction = UpdateLongNoteAlphaAction;
			float value;
			if ((float)global::System.Math.Floor(noteAlpha * 100f) == float.PositiveInfinity)
			{
				value = -2.1474836E+09f;
			}
			else
			{
				float num = (float)global::System.Math.Floor(noteAlpha * 100f);
				value = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			longNoteAlpha.Setup(value, 10, 100, 5f, "%", empty, onUpdateAction);
		}

		private void UpdateLongNoteAlphaAction()
		{
			UpdateSLongNoteAlphaSetting();
			UpdateLineAlpha();
		}

		private void SetupGuideAlpha()
		{
			float guideAlpha = _settings.GetGuideAlpha();
			UIPartsNumericSelector guideAlpha2 = _guideAlpha;
			string empty = string.Empty;
			global::System.Action onUpdateAction = UpdateGuideAlphaAction;
			float value;
			if ((float)global::System.Math.Floor(guideAlpha * 100f) == float.PositiveInfinity)
			{
				value = -2.1474836E+09f;
			}
			else
			{
				float num = (float)global::System.Math.Floor(guideAlpha * 100f);
				value = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			guideAlpha2.Setup(value, 10, 100, 5f, "%", empty, onUpdateAction);
		}

		private void UpdateGuideAlphaAction()
		{
			UpdateGuideAlphaSetting();
			UpdateLineAlpha();
		}

		private void UpdateTapSeText()
		{
			global::Sekai.Live.LiveConfig.SetNoteSeName(_settings.NoteSeIndex = _noteSeIndex);
			_tapSeText.text = global::Sekai.Live.LiveConfig.NoteSeViewName;
		}

		private void UpdateNoteEffectName()
		{
			global::Sekai.Live.LiveConfig.SetNoteEffectName(NoteSkinIndex);
		}

		private void UpdateSkinSetting()
		{
			global::Sekai.Live.LiveConfig.SetNoteSkinAssetBundleName(_settings.NoteSkinIndex = NoteSkinIndex);
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.Live.LiveConfig.NotePreviewBundleName, (AssetBundleLoader item) =>
			{
				_notesSkinPreview.texture = item.LoadResource<global::UnityEngine.Texture>("notes_skinPreview.png");
				_longNotePreview.texture = item.LoadResource<global::UnityEngine.Texture>("notes_long_skinPreview.png");
				_guidePreview.texture = item.LoadResource<global::UnityEngine.Texture>("tracenotes_guide_skinPreview.png");
			});
			_notesPreviewImage.texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture>(bundleName: global::Sekai.Live.LiveConfig.NotePreviewDialogBundleName, fileName: $"notes_speedPreview{NoteSkinIndex + 1}.png");
		}

		private void UpdateTapSeSetting()
		{
			string liveNoteSeAssetPathName = AssetBundleNames.GetLiveNoteSeAssetPathName(global::Sekai.Live.LiveConfig.NoteSeName);
			global::Sekai.Live.LiveConfig.SetNoteSeName(_noteSeIndex);
			_tapSeText.text = global::Sekai.Live.LiveConfig.NoteSeViewName;
			_settings.NoteSeIndex = _noteSeIndex;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(liveNoteSeAssetPathName);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(AssetBundleNames.GetLiveNoteSeAssetPathName(global::Sekai.Live.LiveConfig.NoteSeName));
		}

		private void UpdateNoteEffectSetting()
		{
			global::Sekai.Live.LiveConfig.SetNoteEffectName(NoteSkinIndex);
		}

		private void UpdateSLongNoteAlphaSetting()
		{
			UIPartsNumericSelector longNoteAlpha = _longNoteAlpha;
			_settings.NoteAlpha = longNoteAlpha.Value / 100f;
			global::Sekai.Live.LiveConfig.LongNoteAlpha = _settings.GetNoteAlpha();
		}

		private void UpdateGuideAlphaSetting()
		{
			UIPartsNumericSelector guideAlpha = _guideAlpha;
			_settings.GuideAlpha = guideAlpha.Value / 100f;
			global::Sekai.Live.LiveConfig.GuideAlpha = _settings.GetGuideAlpha();
		}
	}
}
