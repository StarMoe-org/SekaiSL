using System;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AreaTransitionTextureZoomFader : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage targetTexture;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve scaleCurve;

		private global::DG.Tweening.Tweener scaleTweener;

		private global::DG.Tweening.Tweener alphaTweener;

		private global::UnityEngine.RectTransform rectTransform;

		private void Awake()
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null)
			{
				this.rectTransform = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				this.rectTransform = null;
			}
		}

		public void SetTexture(global::UnityEngine.Texture tex)
		{
			targetTexture.texture = tex;
		}

		public void FadeOut(float duration, global::UnityEngine.Vector2 position, global::System.Action onFinished)
		{
			this.rectTransform.sizeDelta = ScreenManager.Instance.ContentSize;
			targetTexture.rectTransform.sizeDelta = ScreenManager.Instance.ContentSize;
			ScreenManager instance = ScreenManager.Instance;
			float x = instance.ContentSize.x;
			float y = instance.ContentSize.y;
			this.rectTransform.localScale = global::UnityEngine.Vector3.one;
			global::UnityEngine.RectTransform rectTransform = this.rectTransform;
			global::UnityEngine.Vector2 pivot = default;
			float x2;
			if (!(position.x / (x * 0.5f) + 0.5f < 0f))
			{
				float num = position.x / (x * 0.5f) + 0.5f;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				x2 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				x2 = 0f;
			}
			pivot.x = x2;
			float y2;
			if (!(position.y / (y * 0.5f) + 0.5f < 0f))
			{
				float num6 = position.y / (y * 0.5f) + 0.5f;
				float num7 = 1f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				y2 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
			}
			else
			{
				y2 = 0f;
			}
			pivot.y = y2;
			rectTransform.pivot = pivot;
			global::UnityEngine.Vector2 sizeDelta = this.rectTransform.sizeDelta;
			global::UnityEngine.Vector2 pivot2 = this.rectTransform.pivot;
			global::UnityEngine.Vector2 sizeDelta2 = this.rectTransform.sizeDelta;
			global::UnityEngine.Vector2 pivot3 = this.rectTransform.pivot;
			this.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x * pivot2.x - x * 0.5f,
				y = sizeDelta2.y * pivot3.y - y * 0.5f
			};
			global::DG.Tweening.Tweener tweener = scaleTweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			targetTexture.color = ColorUtility.WHITE_ALPHA_1;
			scaleTweener = this.rectTransform.DOScale(3f, 10f);
			global::DG.Tweening.Tweener tweener2 = global::DG.Tweening.TweenSettingsExtensions.SetEase(t: scaleTweener, animCurve: scaleCurve);
			global::DG.Tweening.Tweener tweener3 = scaleTweener.OnComplete(() =>
			{
			});
			global::CP.SystemUtility.DelayCall(ScreenManager.Instance, onFinished, duration);
		}

		public void FadeIn(float duration, global::System.Action onFinished)
		{
			global::DG.Tweening.Tweener tweener = scaleTweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			global::UnityEngine.Color color = targetTexture.color;
			alphaTweener = global::DG.Tweening.DOTween.To(() => color.a, (float x) =>
			{
				AreaTransitionTextureZoomFader areaTransitionTextureZoomFader = this;
				color.a = x;
				global::Sekai.UI.CustomRawImage customRawImage = areaTransitionTextureZoomFader.targetTexture;
				float g = color.g;
				float b = color.b;
				float r = color.r;
				customRawImage.color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = x
				};
			}, 0f, 1f);
			scaleTweener = rectTransform.DOScale(3f, duration);
			global::DG.Tweening.Tweener tweener2 = scaleTweener.SetEase(global::DG.Tweening.Ease.Linear);
			scaleTweener.OnComplete(() =>
			{
				global::DG.Tweening.Tweener tweener3 = scaleTweener;
				if (tweener3 != null)
				{
					if (!tweener3.IsActive())
					{
						global::CP.SystemUtility.SafeCallback(onFinished);
						return;
					}
					tweener3.Kill();
				}
				global::CP.SystemUtility.SafeCallback(onFinished);
			});
		}

		private void KillScaleTween()
		{
			global::DG.Tweening.Tweener tweener = scaleTweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
		}
	}
}
