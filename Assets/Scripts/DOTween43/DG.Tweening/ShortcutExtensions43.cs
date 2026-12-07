using UnityEngine;

namespace DG.Tweening
{
	public static class ShortcutExtensions43
	{
		public static Tweener DOColor(this global::UnityEngine.SpriteRenderer target, global::UnityEngine.Color endValue, float duration)
		{
			return DOTween.To(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}

		public static Tweener DOFade(this global::UnityEngine.SpriteRenderer target, float endValue, float duration)
		{
			return DOTween.ToAlpha(() => target.color, (global::UnityEngine.Color x) =>
			{
				target.color = x;
			}, endValue, duration).SetTarget(target);
		}
	}
}
