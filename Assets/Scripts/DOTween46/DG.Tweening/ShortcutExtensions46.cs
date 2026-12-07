using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening
{
	public static class ShortcutExtensions46
	{
		public static Tweener DOFade(this global::UnityEngine.CanvasGroup target, float endValue, float duration)
		{
			return DOTween.To(() => target.alpha, (float x) =>
			{
				target.alpha = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOColor(this global::UnityEngine.UI.Graphic target, global::UnityEngine.Color endValue, float duration)
		{
			return DOTween.To(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOFade(this global::UnityEngine.UI.Graphic target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOColor(this global::UnityEngine.UI.Image target, global::UnityEngine.Color endValue, float duration)
		{
			return DOTween.To(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOFade(this global::UnityEngine.UI.Image target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOFillAmount(this global::UnityEngine.UI.Image target, float endValue, float duration)
		{
			return DOTween.To(() => target.fillAmount, (float x) =>
			{
				target.fillAmount = x;
			}, (!(endValue > 1f)) ? ((endValue < 0f) ? 0f : endValue) : 1f, duration).SetTarget(target);
		}

		public static Tweener DOAnchorPos(this global::UnityEngine.RectTransform target, global::UnityEngine.Vector2 endValue, float duration, bool snapping = false)
		{
			return DOTween.To(() => target.anchoredPosition, (global::UnityEngine.Vector2 x) =>
			{
				target.anchoredPosition = x;
			}, endValue, duration).SetOptions(snapping).SetTarget(target);
		}

		public static Tweener DOAnchorPosX(this global::UnityEngine.RectTransform target, float endValue, float duration, bool snapping = false)
		{
			return DOTween.To(() => target.anchoredPosition, (global::UnityEngine.Vector2 x) =>
			{
				target.anchoredPosition = x;
			}, new global::UnityEngine.Vector2
			{
				x = endValue
			}, duration).SetOptions(AxisConstraint.X, snapping).SetTarget(target);
		}

		public static Tweener DOAnchorPosY(this global::UnityEngine.RectTransform target, float endValue, float duration, bool snapping = false)
		{
			return DOTween.To(() => target.anchoredPosition, (global::UnityEngine.Vector2 x) =>
			{
				target.anchoredPosition = x;
			}, new global::UnityEngine.Vector2
			{
				y = endValue
			}, duration).SetOptions(AxisConstraint.Y, snapping).SetTarget(target);
		}

		public static Tweener DOSizeDelta(this global::UnityEngine.RectTransform target, global::UnityEngine.Vector2 endValue, float duration, bool snapping = false)
		{
			return DOTween.To(() => target.sizeDelta, (global::UnityEngine.Vector2 x) =>
			{
				target.sizeDelta = x;
			}, endValue, duration).SetOptions(snapping).SetTarget(target);
		}

		public static Tweener DOShakeAnchorPos(this global::UnityEngine.RectTransform target, float duration, float strength = 100f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
		{
			return DOTween.Shake(() =>
			{
				global::UnityEngine.Vector2 anchoredPosition = target.anchoredPosition;
				return new global::UnityEngine.Vector3
				{
					x = anchoredPosition.x,
					y = anchoredPosition.y
				};
			}, (global::UnityEngine.Vector3 x) =>
			{
				target.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x.x,
					y = x.y
				};
			}, duration, strength, vibrato, randomness, ignoreZAxis: true, fadeOut).SetTarget(target).SetSpecialStartupMode(global::DG.Tweening.Core.Enums.SpecialStartupMode.SetShake)
				.SetOptions(snapping);
		}

		public static Sequence DOJumpAnchorPos(this global::UnityEngine.RectTransform target, global::UnityEngine.Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			global::UnityEngine.RectTransform rectTransform = target;
			global::UnityEngine.Vector2 endValue2 = endValue;
			float startPosY = rectTransform.anchoredPosition.y;
			float offsetY = -1f;
			bool offsetYSet = false;
			Sequence s = DOTween.Sequence();
			global::DG.Tweening.Core.DOGetter<global::UnityEngine.Vector2> getter = () => target.anchoredPosition;
			global::DG.Tweening.Core.DOSetter<global::UnityEngine.Vector2> setter = (global::UnityEngine.Vector2 anchoredPosition) =>
			{
				target.anchoredPosition = anchoredPosition;
			};
			float x = endValue2.x;
			Sequence s2 = s.Append(DOTween.To(getter, setter, new global::UnityEngine.Vector2
			{
				x = x
			}, duration).SetOptions(AxisConstraint.X, snapping).SetEase(Ease.Linear)).Join(DOTween.To(() => target.anchoredPosition, (global::UnityEngine.Vector2 anchoredPosition) =>
			{
				target.anchoredPosition = anchoredPosition;
			}, new global::UnityEngine.Vector2
			{
				y = jumpPower
			}, duration / (float)((((numJumps <= 1) ? 1 : numJumps) & 0x7FFFFFFF) << 1)).SetOptions(AxisConstraint.Y, snapping).SetEase(Ease.OutQuad)
				.SetLoops((((numJumps <= 1) ? 1 : numJumps) & 0x7FFFFFFF) << 1, LoopType.Yoyo)
				.SetRelative()).SetTarget(target)
				.SetEase(DOTween.defaultEaseType);
			Sequence sequence = s2.OnUpdate(() =>
			{
				if (!offsetYSet)
				{
					Sequence sequence2 = s2;
					offsetYSet = true;
					bool isRelative = sequence2.isRelative;
					float num = endValue2.y;
					if (!isRelative)
					{
						num -= startPosY;
					}
					offsetY = num;
				}
				global::UnityEngine.Vector2 anchoredPosition = target.anchoredPosition;
				float num2 = DOVirtual.EasedValue(0f, offsetY, s2.ElapsedDirectionalPercentage(), Ease.OutQuad);
				target.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x,
					y = anchoredPosition.y + num2
				};
			});
			return s2;
		}
	}
}
