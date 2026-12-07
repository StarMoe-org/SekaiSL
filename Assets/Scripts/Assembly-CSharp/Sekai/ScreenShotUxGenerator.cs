using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class ScreenShotUxGenerator : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image ssUxImage;

		private static readonly global::UnityEngine.Color white = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 0.5f
		};

		private static readonly global::UnityEngine.Color alpha = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float duration;

		public void PlayUx(global::System.Action onComplete = null)
		{
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.OnComplete(() =>
			{
				onComplete?.Invoke();
			});
			global::DG.Tweening.Sequence sequence3 = sequence.Append(ssUxImage.DOColor(duration: duration, endValue: white));
			global::DG.Tweening.Sequence sequence4 = sequence.Append(ssUxImage.DOColor(duration: duration, endValue: alpha));
			sequence.Play();
		}
	}
}
