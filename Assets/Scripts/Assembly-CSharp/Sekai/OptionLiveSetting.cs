using System;
using Beebyte.Obfuscator;
using Sekai.Live;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class OptionLiveSetting : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _scrollRect;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _noteSpeed;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _timingAdjust;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _timingAdjustTap;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _brightness;

		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _laneAlpha;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _cutin;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _skillAndPraise;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _noteEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _feverEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _simultaneousPushingLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _vibrationRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _vibration;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _allPerfectEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _fastLateFlick;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _mirrorToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _use120FpsToggle;

		[global::UnityEngine.SerializeField]
		private OptionNoteSetting _noteSetting;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _modeSetting;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _qualitySetting;

		private LiveSettingData _settings;

		public void Setup(LiveSettingData settings)
		{
			_settings = settings;
			_scrollRect.content.anchoredPosition = global::UnityEngine.Vector2.zero;
			SetupNoteSpeed(settings.NoteSpeed);
			SetupTimingAdjust(settings.TimingAdjustData);
			SetupBrightness(settings.Brightness);
			SetupLaneAlpha(settings.LaneTransparent);
			SetupCustomIndexToggleGroup(_cutin, settings.UseCutIn);
			SetupCustomIndexToggleGroup(_noteEffect, settings.NoteEffect == 0);
			SetupCustomIndexToggleGroup(_feverEffect, settings.FeverEffectTypeIndex == 0);
			SetupCustomIndexToggleGroup(_skillAndPraise, !settings.HiddenSkillAndPraise);
			SetupCustomIndexToggleGroup(_simultaneousPushingLine, settings.UseSimultaneousPushingLine);
			SetupVibration();
			SetupCustomIndexToggleGroup(_allPerfectEffect, settings.UseAllPerfectEffect);
			SetupCustomIndexToggleGroup(_fastLateFlick, settings.IsFastLateFlick);
			SetupCustomIndexToggleGroup(_modeSetting, settings.LiveMode);
			SetupCustomIndexToggleGroup(_qualitySetting, settings.QualityType);
			SetupCustomIndexToggleGroup(_mirrorToggle, settings.IsMirror);
			SetupCustomIndexToggleGroup(_use120FpsToggle, settings.Use120FPS);
			SetupUse120FpsToggle();
			_noteSetting.Setup(settings);
		}

		private void SetupUse120FpsToggle()
		{
			_use120FpsToggle.IndexToggles[0].onValueChanged.RemoveAllListeners();
			_use120FpsToggle.IndexToggles[0].onValueChanged.AddListener((bool isOn) =>
			{
				if (isOn)
				{
					ShowActivateConfirmDialog("MSG_USE_120FPS_DIALOG", () =>
					{
						_use120FpsToggle.SetSelectedIndexWithoutNotify(1);
					});
				}
			});
		}

		private void SetupVibration()
		{
			_vibrationRoot.gameObject.SetActive(value: false);
		}

		private void SetupCustomIndexToggleGroup(global::Sekai.UI.CustomIndexToggleGroup toggleGroup, bool value)
		{
			toggleGroup.InitializeSelectIndex(((!value) ? 1 : 0) & 1);
		}

		private void SetupCustomIndexToggleGroup(global::Sekai.UI.CustomIndexToggleGroup toggleGroup, LiveSettingData.LiveModeType value)
		{
			if ((uint)value <= 4u)
			{
				toggleGroup.InitializeSelectIndex(value switch
				{
					LiveSettingData.LiveModeType.OriginalMV => 2, 
					LiveSettingData.LiveModeType.Low => 3, 
					LiveSettingData.LiveModeType.Mode2D => 1, 
					_ => 0, 
				});
			}
		}

		private void SetupCustomIndexToggleGroup(global::Sekai.UI.CustomIndexToggleGroup toggleGroup, MVQualityType value)
		{
			toggleGroup.InitializeSelectIndex(((value == MVQualityType.Default) ? 1 : 0) & 1);
		}

		private void ShowActivateConfirmDialog(string messageBodyKey, global::System.Action onCancel)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonMediumDialog, messageBodyKey, "WORD_DECIDE", "WORD_CANCEL", null, onCancel);
		}

		private void SetupNoteSpeed(float value)
		{
			UIPartsNumericSelector noteSpeed = _noteSpeed;
			float[][] variationValues = global::Sekai.Live.LiveConfig.VariationValues;
			if (1u >= (uint)variationValues.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (noteSpeed is null)
			{
				throw new global::System.NullReferenceException();
			}
			noteSpeed.Setup(value, 1, 12, variationValues[1], string.Empty, "F2");
		}

		private void SetupTimingAdjust(float value)
		{
			UIPartsNumericSelector timingAdjust = _timingAdjust;
			float[][] variationValues = global::Sekai.Live.LiveConfig.VariationValues;
			if (1u >= (uint)variationValues.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (timingAdjust is null)
			{
				throw new global::System.NullReferenceException();
			}
			timingAdjust.Setup(value, -20, 20, variationValues[1], string.Empty, "F2");
			_timingAdjustTap.onClick.RemoveAllListeners();
			_timingAdjustTap.onClick.AddListener(OnClickTimingAdjustTap);
		}

		private void OnClickTimingAdjustTap()
		{
			LiveNoteSettingDialog liveNoteSettingDialog = ScreenManager.Instance.Show2ButtonDialog<LiveNoteSettingDialog>(DialogType.LiveNoteSettingDialog, null, null);
			float value = _timingAdjust.Value;
			float value2 = _noteSpeed.Value;
			(float, float) tuple = default;
			liveNoteSettingDialog.Setup((timingAdjust: value, noteSpeed: value2), _noteSetting.NoteSkinIndex);
			liveNoteSettingDialog.OnDecide = OnDecideTapTiming;
		}

		private void OnDecideTapTiming((float timingAdjust, float noteSpeed, float noteShowRate) result)
		{
			_timingAdjust.UpdateValue(result.timingAdjust);
			_noteSpeed.UpdateValue(result.noteSpeed);
			_settings.SetNoteShowRate(result.noteShowRate);
		}

		private void SetupBrightness(float value)
		{
			UIPartsNumericSelector brightness = _brightness;
			float value2;
			if ((float)global::System.Math.Floor(value * 100f) == float.PositiveInfinity)
			{
				value2 = -2.1474836E+09f;
			}
			else
			{
				float num = (float)global::System.Math.Floor(value * 100f);
				value2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			brightness.Setup(value2, 50, 100, 10f, "%");
		}

		private void SetupLaneAlpha(float value)
		{
			UIPartsNumericSelector laneAlpha = _laneAlpha;
			float value2;
			if ((float)global::System.Math.Floor(value * 100f) == float.PositiveInfinity)
			{
				value2 = -2.1474836E+09f;
			}
			else
			{
				float num = (float)global::System.Math.Floor(value * 100f);
				value2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			laneAlpha.Setup(value2, 0, 100, 10f, "%");
		}

		public void UpdateLocalData()
		{
			LiveSettingData settings = _settings;
			if (settings != null)
			{
				settings.NoteSpeed = _noteSpeed.Value;
				UIPartsNumericSelector timingAdjust = _timingAdjust;
				_settings.TimingAdjustData = timingAdjust.Value;
				UIPartsNumericSelector brightness = _brightness;
				_settings.Brightness = brightness.Value / 100f;
				UIPartsNumericSelector laneAlpha = _laneAlpha;
				_settings.LaneTransparent = laneAlpha.Value / 100f;
				global::Sekai.UI.CustomIndexToggleGroup cutin = _cutin;
				_settings.UseCutIn = cutin.SelectedIndex == 0;
				global::Sekai.UI.CustomIndexToggleGroup noteEffect = _noteEffect;
				_settings.NoteEffect = ((noteEffect.SelectedIndex != 0) ? 1 : 0) & 1;
				global::Sekai.UI.CustomIndexToggleGroup feverEffect = _feverEffect;
				_settings.FeverEffectTypeIndex = ((feverEffect.SelectedIndex != 0) ? 1 : 0) & 1;
				global::Sekai.UI.CustomIndexToggleGroup skillAndPraise = _skillAndPraise;
				_settings.HiddenSkillAndPraise = skillAndPraise.SelectedIndex != 0;
				global::Sekai.UI.CustomIndexToggleGroup simultaneousPushingLine = _simultaneousPushingLine;
				_settings.UseSimultaneousPushingLine = simultaneousPushingLine.SelectedIndex == 0;
				global::Sekai.UI.CustomIndexToggleGroup vibration = _vibration;
				_settings.UseVibration = vibration.SelectedIndex == 0;
				global::Sekai.UI.CustomIndexToggleGroup allPerfectEffect = _allPerfectEffect;
				_settings.UseAllPerfectEffect = allPerfectEffect.SelectedIndex == 0;
				global::Sekai.UI.CustomIndexToggleGroup fastLateFlick = _fastLateFlick;
				_settings.IsFastLateFlick = fastLateFlick.SelectedIndex == 0;
				global::Sekai.UI.CustomIndexToggleGroup qualitySetting = _qualitySetting;
				_settings.QualityType = (MVQualityType)(((qualitySetting.SelectedIndex == 0) ? 1 : 0) & 1);
				LiveSettingData settings2 = _settings;
				settings2.LiveMode = GetObjectLiveMode(_modeSetting, settings2.QualityType);
				global::Sekai.UI.CustomIndexToggleGroup mirrorToggle = _mirrorToggle;
				_settings.IsMirror = mirrorToggle.SelectedIndex == 0;
				global::Sekai.UI.CustomIndexToggleGroup use120FpsToggle = _use120FpsToggle;
				_settings.Use120FPS = use120FpsToggle.SelectedIndex == 0;
			}
		}

		private bool GetObjectValueBool(global::Sekai.UI.CustomIndexToggleGroup toggleGroup)
		{
			return toggleGroup.SelectedIndex == 0;
		}

		private int GetObjectValueInt(global::Sekai.UI.CustomIndexToggleGroup toggleGroup)
		{
			return toggleGroup.SelectedIndex;
		}

		private LiveSettingData.LiveModeType GetObjectLiveMode(global::Sekai.UI.CustomIndexToggleGroup toggleGroup, MVQualityType type)
		{
			return toggleGroup.SelectedIndex switch
			{
				1 => LiveSettingData.LiveModeType.Mode2D, 
				2 => LiveSettingData.LiveModeType.OriginalMV, 
				0 => (LiveSettingData.LiveModeType)(((type != MVQualityType.High) ? 1 : 0) & 1), 
				_ => LiveSettingData.LiveModeType.Low, 
			};
		}
	}
}
