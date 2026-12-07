using System;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UnlockEffect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage lockIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage lockIconEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage cover;

		public global::System.Action OnAnimationStart;

		public global::System.Action OnFinishAnimation;

		private global::DG.Tweening.Sequence cachedSequence;

		public void PlayAnimation()
		{
			global::DG.Tweening.Sequence sequence = cachedSequence;
			if (sequence != null)
			{
				sequence.Kill(complete: true);
				cachedSequence = null;
			}
			cachedSequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = cachedSequence.OnStart(() =>
			{
				cover.color = new global::UnityEngine.Color
				{
					a = 0.5f
				};
				lockIconEffect.transform.localScale = global::UnityEngine.Vector3.one;
				lockIconEffect.color = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f
				};
				lockIcon.color = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
				OnAnimationStart?.Invoke();
			}).Append(lockIconEffect.DOFade(1f, 1f).SetDelay(0.25f)).AppendCallback(() =>
			{
				lockIcon.color = default;
			})
				.AppendCallback(() =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CHALLENGE_UNLOCK");
				})
				.Append(cover.DOColor(new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 0.8f
				}, 0.3f))
				.Append(lockIconEffect.transform.DOScale(new global::UnityEngine.Vector3
				{
					x = 2.2f,
					y = 2.2f,
					z = 1f
				}, 0.75f).SetEase(global::DG.Tweening.Ease.OutCubic))
				.Join(lockIconEffect.DOFade(0f, 0.75f))
				.Join(cover.DOFade(0f, 0.3f))
				.OnComplete(() =>
				{
					OnFinishAnimation?.Invoke();
				});
			cachedSequence.Play();
		}
	}
}
