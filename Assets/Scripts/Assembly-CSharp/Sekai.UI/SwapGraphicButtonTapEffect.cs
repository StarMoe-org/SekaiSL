using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class SwapGraphicButtonTapEffect : ButtonViewInteractionBase
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.Graphic _defaultGraphic;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.Graphic _effectGraphic;

		private global::DG.Tweening.Sequence _sequence;

		protected virtual void Awake()
		{
			_effectGraphic.color = global::Sekai.ColorUtility.WHITE_ALPHA_0;
		}

		public override void OnPressed()
		{
			FadeIn(FadeInTime);
		}

		public override void OnReleased()
		{
			FadeOut(FadeOutTime);
		}

		private void FadeIn(float duration)
		{
			_sequence?.Kill();
			global::DG.Tweening.DOTween.Sequence().Append(_defaultGraphic.DOFade(0f, duration)).Join(_effectGraphic.DOFade(1f, duration))
				.Play();
		}

		private void FadeOut(float duration, global::System.Action onComplete = null)
		{
			_sequence?.Kill();
			global::DG.Tweening.DOTween.Sequence().Append(_defaultGraphic.DOFade(1f, duration)).Join(_effectGraphic.DOFade(0f, duration))
				.Play();
		}
	}
}
