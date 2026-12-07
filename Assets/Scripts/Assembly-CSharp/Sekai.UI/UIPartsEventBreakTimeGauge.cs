using System;
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsEventBreakTimeGauge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomButton _gaugeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGauge _gauge;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _breakRatioText;

		[global::UnityEngine.SerializeField]
		private CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private UIPartsCommonBalloon _balloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenAlpha _blinkEffect;

		[global::UnityEngine.SerializeField]
		private CustomImage _blinkEffectImage;

		private global::System.Func<global::Sekai.EventBreakTimeViewData> _onGaugeClickedCallback;

		private bool _alreadyCacheInitialPosition;

		private float _currentBreakRatio;

		private float _tweenCurrentBreakRatio;

		private bool _hasTweenStarted;

		private global::DG.Tweening.Tween _activeGaugeTween;

		private global::DG.Tweening.Tween _ratioTextTween;

		private global::DG.Tweening.Tween _blinkEffectFadeOutTween;

		private global::UnityEngine.Vector2 _initialAnchorPosition;

		private const float ANIM_OFFSET_Y = 400f;

		private const float GAUGE_ANIM_DURATION = 1f;

		private const float GAUGE_ACTIVE_ANIM_DURATION = 0.3f;

		private const string GAUGE_DEFAULT_COLOR = "#22ddcc";

		private const string GAUGE_EF_GR_FILE_NAME = "gauge_ef_bg_refresh_gr";

		private const string GAUGE_EF_BL_FILE_NAME = "gauge_ef_bg_refresh_bl";

		public void SetupView(global::Sekai.EventBreakTimeGaugeSetupConfig config)
		{
			_onGaugeClickedCallback = config.OnGaugeClickedCallback;
			CacheInitialPosition();
			_infoButton.SetActive(config.UseInfoButton);
			_balloon.Initialize();
			_balloon.Hide();
			global::Sekai.EventBreakTimeViewData viewData = config.ViewData;
			float breakPointPercentage = viewData.BreakPointPercentage;
			global::Sekai.UIPartsGauge gauge = _gauge;
			_currentBreakRatio = breakPointPercentage;
			gauge.Setup(viewData.BreakPointRatio);
			ChangeGaugeColor(config.ViewData.BreakPointPercentage >= 100f);
			UpdateBreakRatioText(config.ViewData);
			if (config.ShouldShow)
			{
				SetActive(isActive: true, config.UseAnimation);
			}
			else
			{
				Hide(useAnimation: false);
				gameObject.SetActive(value: true);
			}
			_gaugeButton.RemoveAllAndAddListener(OnClickGauge);
			_infoButton.RemoveAllAndAddListener(OnClickInfoButton);
		}

		public void UpdateView(global::Sekai.EventBreakTimeViewData viewData)
		{
			UpdateBreakRatioText(viewData);
			if (!_balloon.IsHide)
			{
				UpdateBalloonMassage(viewData);
			}
		}

		public void Hide(bool useAnimation = true)
		{
			_activeGaugeTween?.Kill();
			_ratioTextTween?.Kill();
			_blinkEffectFadeOutTween?.Kill();
			SetActive(isActive: false, useAnimation);
		}

		public void Show(bool useAnimation = true)
		{
			SetActive(isActive: true, useAnimation);
		}

		public void UpdateBalloonMassage(global::Sekai.EventBreakTimeViewData viewData)
		{
			float timeUntilFullRecoveryMinutes = viewData.TimeUntilFullRecoveryMinutes;
			int num;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			uint num3 = (uint)((ulong)(num * -2004318071L) >> 32);
			int num4;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int num6 = (int)((uint)((int)num3 + num4) >> 5 << 5) >> 5;
			int num7;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			uint num9 = (uint)((ulong)(num7 * -2004318071L) >> 32);
			int num10;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num10 = int.MinValue;
			}
			else
			{
				float num11 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
			}
			object arg = num6 + (int)((uint)((int)num9 + num10) >> 31);
			int num12;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num12 = int.MinValue;
			}
			else
			{
				float num13 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			int num14 = num12;
			int num15;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num15 = int.MinValue;
			}
			else
			{
				float num16 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
			}
			uint num17 = (uint)((ulong)(num15 * -2004318071L) >> 32);
			int num18;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num18 = int.MinValue;
			}
			else
			{
				float num19 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
			}
			int num20 = (int)((uint)((int)num17 + num18) >> 5 << 5) >> 5;
			int num21;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num21 = int.MinValue;
			}
			else
			{
				float num22 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
			}
			uint num23 = (uint)((ulong)(num21 * -2004318071L) >> 32);
			int num24;
			if ((float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f) == float.PositiveInfinity)
			{
				num24 = int.MinValue;
			}
			else
			{
				float num25 = (float)global::System.Math.Ceiling(timeUntilFullRecoveryMinutes * 60f);
				num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
			}
			string text = $"{arg}:{num14 - (num20 + (int)((uint)((int)num23 + num24) >> 31)) * 60:D2}";
			UIPartsCommonBalloon balloon = _balloon;
			object[] array = new object[1];
			if (text != null)
			{
				array[0] = text;
				balloon.Setup(global::Sekai.WordingManager.GetFormat("FORMAT_UNTIL_FULL_RECOVERY", array));
			}
			else
			{
				array[0] = text;
				balloon.Setup(global::Sekai.WordingManager.GetFormat("FORMAT_UNTIL_FULL_RECOVERY", array));
			}
		}

		public void ShowBlinkEffect()
		{
			_blinkEffectFadeOutTween?.Kill();
			_blinkEffect.gameObject.SetActive(value: true);
		}

		private void CacheInitialPosition()
		{
			if (!_alreadyCacheInitialPosition)
			{
				global::UnityEngine.Transform transform = base.transform;
				global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
				if (rectTransform != null)
				{
					_initialAnchorPosition = rectTransform.anchoredPosition;
					_alreadyCacheInitialPosition = true;
				}
			}
		}

		private void SetActive(bool isActive, bool useAnimation = true)
		{
			CacheInitialPosition();
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			if (!(rectTransform == null))
			{
				gameObject.SetActive(value: true);
				if (useAnimation)
				{
					SetPositionWithAnimation(rectTransform, isActive);
				}
				else
				{
					SetPositionWithoutAnimation(rectTransform, isActive);
				}
			}
		}

		private void SetPositionWithoutAnimation(global::UnityEngine.RectTransform rectTransform, bool isActive)
		{
			float x = _initialAnchorPosition.x;
			float y = _initialAnchorPosition.y;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = ((!isActive) ? (y + 400f) : y)
			};
		}

		private void SetPositionWithAnimation(global::UnityEngine.RectTransform rectTransform, bool isActive)
		{
			_activeGaugeTween?.Kill(complete: true);
			float y = _initialAnchorPosition.y;
			global::DG.Tweening.Tweener t;
			global::DG.Tweening.Ease ease;
			if (isActive)
			{
				float x = _initialAnchorPosition.x;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x,
					y = y + 400f
				};
				t = rectTransform.DOAnchorPosY(y, 0.3f);
				ease = global::DG.Tweening.Ease.OutCubic;
			}
			else
			{
				t = rectTransform.DOAnchorPosY(y + 400f, 0.3f);
				ease = global::DG.Tweening.Ease.InQuad;
			}
			_activeGaugeTween = t.SetEase(ease);
		}

		private void UpdateBreakRatioText(global::Sekai.EventBreakTimeViewData viewData)
		{
			global::DG.Tweening.Tween ratioTextTween = _ratioTextTween;
			float num;
			if (ratioTextTween != null)
			{
				if (!ratioTextTween.IsActive())
				{
					num = _currentBreakRatio;
				}
				else
				{
					num = _tweenCurrentBreakRatio;
					ratioTextTween.Kill();
				}
			}
			else
			{
				num = _currentBreakRatio;
			}
			float toPercentage;
			float to = (_currentBreakRatio = (toPercentage = viewData.BreakPointPercentage));
			bool wasOver100 = num >= 100f;
			_ratioTextTween = global::DG.Tweening.DOVirtual.Float(num, to, 1f, (float value) =>
			{
				UIPartsEventBreakTimeGauge uIPartsEventBreakTimeGauge = this;
				uIPartsEventBreakTimeGauge._tweenCurrentBreakRatio = value;
				uIPartsEventBreakTimeGauge._hasTweenStarted = true;
				bool flag = wasOver100;
				if (value >= 100f && !flag)
				{
					bool flag2 = true;
					uIPartsEventBreakTimeGauge.ChangeGaugeColor(value >= 100f && !flag);
					wasOver100 = flag2;
				}
				else if (!(value >= 100f) && flag)
				{
					bool flag2 = false;
					uIPartsEventBreakTimeGauge.ChangeGaugeColor(value >= 100f && !flag);
					wasOver100 = flag2;
				}
				_breakRatioText.text = uIPartsEventBreakTimeGauge.FormatPercentageText(value);
				_gauge.Setup(value * 0.01f);
			}).SetEase(global::DG.Tweening.Ease.OutQuart).OnComplete(() =>
			{
				UIPartsEventBreakTimeGauge uIPartsEventBreakTimeGauge = this;
				float num2 = toPercentage;
				uIPartsEventBreakTimeGauge._breakRatioText.text = uIPartsEventBreakTimeGauge.FormatPercentageText(num2);
				_gauge.Setup(toPercentage * 0.01f);
				UIPartsEventBreakTimeGauge uIPartsEventBreakTimeGauge2 = this;
				float tweenCurrentBreakRatio = toPercentage;
				uIPartsEventBreakTimeGauge2._hasTweenStarted = false;
				uIPartsEventBreakTimeGauge2._tweenCurrentBreakRatio = tweenCurrentBreakRatio;
			});
		}

		private string FormatPercentageText(double value)
		{
			return $"{(global::System.Math.Floor(value * 10.0) / 10.0):F1}%";
		}

		private void ChangeGaugeColor(bool isInBreak)
		{
			global::Sekai.UIPartsGauge gauge = _gauge;
			float a;
			float b2;
			float g2;
			float r2;
			if (!isInBreak)
			{
				global::UnityEngine.Color color = global::Sekai.ColorUtility.Create("#22ddcc");
				float r = color.r;
				float g = color.g;
				float b = color.b;
				a = color.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else
			{
				r2 = global::Sekai.ColorUtility.NEGATIVE_VALUE_COLOR.r;
				g2 = global::Sekai.ColorUtility.NEGATIVE_VALUE_COLOR.g;
				b2 = global::Sekai.ColorUtility.NEGATIVE_VALUE_COLOR.b;
				a = global::Sekai.ColorUtility.NEGATIVE_VALUE_COLOR.a;
			}
			gauge.ChangeGaugeColor(new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			});
			_blinkEffectImage.SpriteName = ((!isInBreak) ? "gauge_ef_bg_refresh_gr" : "gauge_ef_bg_refresh_bl");
		}

		private void OnClickGauge()
		{
			global::System.Func<global::Sekai.EventBreakTimeViewData> onGaugeClickedCallback = _onGaugeClickedCallback;
			if (onGaugeClickedCallback != null)
			{
				global::Sekai.EventBreakTimeViewData eventBreakTimeViewData = onGaugeClickedCallback();
				if (eventBreakTimeViewData != null)
				{
					UpdateBalloonMassage(eventBreakTimeViewData);
				}
			}
		}

		private void OnClickInfoButton()
		{
			global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.EventBreakInfoDialog>(global::Sekai.DialogType.EventBreakInfoDialog, null, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Medium).Setup();
		}

		private void OnDisable()
		{
			_activeGaugeTween?.Kill();
			_ratioTextTween?.Kill();
			_blinkEffectFadeOutTween?.Kill();
		}
	}
}
