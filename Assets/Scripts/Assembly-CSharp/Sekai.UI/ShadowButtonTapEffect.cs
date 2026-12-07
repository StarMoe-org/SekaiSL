using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class ShadowButtonTapEffect : ButtonViewInteractionBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic _shadowImage;

		private global::DG.Tweening.Tweener _moveTween;

		private global::DG.Tweening.Tweener _shadowTween;

		private float _defaultY;

		protected override float FadeInTime => 0.125f;

		protected override float FadeOutTime => 0.125f;

		private void Awake()
		{
			_defaultY = transform.localPosition.y;
		}

		public override void OnPressed()
		{
			KillPressTween();
			_moveTween = transform.DOLocalMoveY(_defaultY + -1.3f, FadeInTime);
			_shadowTween = _shadowImage.DOFade(0f, FadeInTime);
		}

		public override void OnReleased()
		{
			KillPressTween();
			_moveTween = transform.DOLocalMoveY(_defaultY, FadeOutTime);
			_shadowTween = _shadowImage.DOFade(1f, FadeOutTime);
		}

		private void KillPressTween()
		{
			global::DG.Tweening.Tweener moveTween = _moveTween;
			if (moveTween != null && moveTween.IsActive())
			{
				moveTween.Kill();
			}
			global::DG.Tweening.Tweener shadowTween = _shadowTween;
			if (shadowTween != null && shadowTween.IsActive())
			{
				shadowTween.Kill();
			}
		}
	}
}
