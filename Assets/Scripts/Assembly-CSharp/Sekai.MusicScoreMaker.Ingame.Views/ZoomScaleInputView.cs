using System;
using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class ZoomScaleInputView : global::UnityEngine.MonoBehaviour
	{
		private const string WORD_MULTIPLY = "×";

		private const string SCALE_DISPLAY_FORMAT = "{0:0}<size=20>×</size>";

		private const float DISPLAY_MULTIPLIER = 100f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _scaleInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _zoomInButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _zoomOutButton;

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent _getCurrentMusicScoreScaleEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent();

		private void OnDestroy()
		{
			Dispose();
		}

		public void Setup()
		{
			InitializeInputField();
			SetupEventDispatcher();
			UpdateScaleDisplay();
			UpdateZoomButtonsState();
		}

		private void InitializeInputField()
		{
			if (!(_scaleInputField == null))
			{
				_scaleInputField.contentType = global::TMPro.TMP_InputField.ContentType.Custom;
				_scaleInputField.lineType = global::TMPro.TMP_InputField.LineType.SingleLine;
				_scaleInputField.inputType = global::TMPro.TMP_InputField.InputType.Standard;
				_scaleInputField.keyboardType = global::UnityEngine.TouchScreenKeyboardType.NumbersAndPunctuation;
				_scaleInputField.characterValidation = global::TMPro.TMP_InputField.CharacterValidation.Integer;
				_scaleInputField.characterLimit = 5;
				_scaleInputField.onEndEdit.RemoveAllListeners();
				_scaleInputField.onEndEdit.AddListener(OnScaleInputEndEdit);
				_scaleInputField.onSelect.RemoveAllListeners();
				_scaleInputField.onSelect.AddListener(OnScaleInputSelected);
				_scaleInputField.onDeselect.RemoveAllListeners();
				_scaleInputField.onDeselect.AddListener(OnScaleInputDeselected);
			}
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent>(OnZoomTimelineScaleChanged);
		}

		public void Dispose()
		{
			if (_scaleInputField != null)
			{
				_scaleInputField.onEndEdit.RemoveAllListeners();
				_scaleInputField.onSelect.RemoveAllListeners();
				_scaleInputField.onDeselect.RemoveAllListeners();
			}
			if (_zoomInButton != null)
			{
				_zoomInButton.onClick.RemoveAllListeners();
			}
			if (_zoomOutButton != null)
			{
				_zoomOutButton.onClick.RemoveAllListeners();
			}
			DisposeEventDispatcher();
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent>(OnZoomTimelineScaleChanged);
		}

		private int ConvertScaleToDisplayValue(float scale)
		{
			double num3;
			if (!(scale * 100f >= 0f))
			{
				if ((((double)(scale * 100f) != global::System.Math.Truncate(scale * 100f)) ? ((double)(scale * 100f) - global::System.Math.Truncate(scale * 100f)) : (((double)(scale * 100f) == 0.0) ? ((double)(scale * 100f)) : ((!((double)(scale * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate(scale * 100f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(scale * 100f) + num) : global::System.Math.Truncate(scale * 100f));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)(scale * 100f) + -0.5);
				}
			}
			else if ((((double)(scale * 100f) != global::System.Math.Truncate(scale * 100f)) ? ((double)(scale * 100f) - global::System.Math.Truncate(scale * 100f)) : (((double)(scale * 100f) == 0.0) ? ((double)(scale * 100f)) : ((!((double)(scale * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate(scale * 100f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(scale * 100f) + num) : global::System.Math.Truncate(scale * 100f));
			}
			else
			{
				num3 = global::System.Math.Floor((double)(scale * 100f) + 0.5);
			}
			int result;
			if (num3 == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num5 = num3;
				result = ((num5 == num5) ? ((!(num5 < 2147483648.0)) ? int.MaxValue : ((num5 > -2147483648.0) ? ((int)num5) : int.MinValue)) : 0);
			}
			return result;
		}

		private float ConvertDisplayValueToScale(int displayValue)
		{
			float zoomTimelineScaleMin = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin;
			float zoomTimelineScaleMax = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
			return ((float)displayValue / 100f < zoomTimelineScaleMin) ? zoomTimelineScaleMin : ((!((float)displayValue / 100f > zoomTimelineScaleMax)) ? ((float)displayValue / 100f) : zoomTimelineScaleMax);
		}

		private void UpdateScaleDisplay()
		{
			if (!(_scaleInputField == null))
			{
				int num = ConvertScaleToDisplayValue(global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(_getCurrentMusicScoreScaleEvent));
				_scaleInputField.SetTextWithoutNotify($"{num:0}<size=20>×</size>");
			}
		}

		private void OnScaleInputSelected(string text)
		{
			int num = ConvertScaleToDisplayValue(global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(_getCurrentMusicScoreScaleEvent));
			_scaleInputField.SetTextWithoutNotify(num.ToString());
		}

		private void OnScaleInputDeselected(string text)
		{
			UpdateScaleDisplay();
		}

		private void OnScaleInputEndEdit(string text)
		{
			if (int.TryParse(text, out var result))
			{
				float scale = ConvertDisplayValueToScale(result);
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.SetZoomTimelineScaleEvent setZoomTimelineScaleEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.SetZoomTimelineScaleEvent();
				setZoomTimelineScaleEvent.Scale = scale;
				instance.Publish(setZoomTimelineScaleEvent);
			}
			else
			{
				UpdateScaleDisplay();
			}
		}

		private void OnZoomTimelineScaleChanged(global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent evt)
		{
			UpdateScaleDisplay();
			UpdateZoomButtonsState();
		}

		private void UpdateZoomButtonsState()
		{
			float num = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(_getCurrentMusicScoreScaleEvent);
			float zoomTimelineScaleMin = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin;
			float zoomTimelineScaleMax = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
			if (_zoomOutButton != null)
			{
				if (!(num > zoomTimelineScaleMin))
				{
					if (!_zoomOutButton.enabled)
					{
						_zoomOutButton.enabled = num > zoomTimelineScaleMin;
					}
					else
					{
						_zoomOutButton.StopHoldRepeat();
						_zoomOutButton.enabled = num > zoomTimelineScaleMin;
					}
				}
				else
				{
					_zoomOutButton.enabled = num > zoomTimelineScaleMin;
				}
			}
			if (!(_zoomInButton != null))
			{
				return;
			}
			if (!(num < zoomTimelineScaleMax))
			{
				if (!_zoomInButton.enabled)
				{
					_zoomInButton.enabled = num < zoomTimelineScaleMax;
					return;
				}
				_zoomInButton.StopHoldRepeat();
			}
			_zoomInButton.enabled = num < zoomTimelineScaleMax;
		}
	}
}
