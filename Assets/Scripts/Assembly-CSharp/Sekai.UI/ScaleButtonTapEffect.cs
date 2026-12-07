using DG.Tweening;
using UnityEngine;

namespace Sekai.UI
{
	public sealed class ScaleButtonTapEffect : ButtonViewInteractionBase
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("対象のRectTransform")]
		private global::UnityEngine.RectTransform _targetRectTransform;

		[global::UnityEngine.HeaderAttribute("アニメーション時のスケール")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _animationScale;

		[global::UnityEngine.HeaderAttribute("アニメーションの時間")]
		[global::UnityEngine.SerializeField]
		private float _animationTime;

		[global::UnityEngine.HeaderAttribute("再生時のAnimationCurve")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _playCurve = global::UnityEngine.AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[global::UnityEngine.HeaderAttribute("リセット時のAnimationCurve")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _resetCurve = global::UnityEngine.AnimationCurve.Linear(0f, 0f, 1f, 1f);

		private global::UnityEngine.Vector2 _defaultTargetScale;

		private global::DG.Tweening.Tweener _scaleTweener;

		public override void OnButtonViewEnabled()
		{
			global::UnityEngine.Vector3 localScale = _targetRectTransform.localScale;
			_defaultTargetScale = new global::UnityEngine.Vector2
			{
				x = localScale.x,
				y = localScale.y
			};
		}

		public override void OnButtonViewDisabled()
		{
			_scaleTweener?.Kill();
		}

		public override void OnPressed()
		{
			Play();
		}

		public override void OnReleased()
		{
			Reset();
		}

		private void Play()
		{
			_scaleTweener?.Kill();
			global::UnityEngine.RectTransform targetRectTransform = _targetRectTransform;
			float x = _animationScale.x;
			float y = _animationScale.y;
			_scaleTweener = global::DG.Tweening.ShortcutExtensions.DOScale(targetRectTransform, new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			}, _animationTime).SetEase(_playCurve);
		}

		private void Reset()
		{
			_scaleTweener?.Kill();
			global::UnityEngine.RectTransform targetRectTransform = _targetRectTransform;
			float x = _defaultTargetScale.x;
			float y = _defaultTargetScale.y;
			_scaleTweener = global::DG.Tweening.ShortcutExtensions.DOScale(targetRectTransform, new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			}, _animationTime).SetEase(_resetCurve);
		}
	}
}
