using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class SubWindowFadeAnimation : SubWindowAnimationBase
	{
		private readonly float OPEN_ANIMATION_DURATION = 0.2f;

		private readonly float CLOSE_ANIMATION_DURATION = 0.2f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		public override async global::Cysharp.Threading.Tasks.UniTask OpenAnimation(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			canvasGroup.alpha = 0f;
			canvasGroup.blocksRaycasts = false;
			canvasGroup.DOKill();
			await canvasGroup.DOFade(1f, OPEN_ANIMATION_DURATION).ToAwaiter(ct);
			canvasGroup.blocksRaycasts = true;
		}

		public override void InitializeAnimation()
		{
			int num = canvasGroup.DOKill();
			canvasGroup.alpha = 0f;
			canvasGroup.blocksRaycasts = false;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask CloseAnimation(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (!(gameObject == null) && gameObject.activeSelf)
			{
				canvasGroup.blocksRaycasts = false;
				await canvasGroup.DOFade(0f, CLOSE_ANIMATION_DURATION).ToAwaiter(ct);
				if (!ct.IsCancellationRequested && !(gameObject == null) && gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
			}
		}

		public override async global::Cysharp.Threading.Tasks.UniTask CloseAnimation(float duration, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (!(gameObject == null) && gameObject.activeSelf)
			{
				canvasGroup.blocksRaycasts = false;
				await canvasGroup.DOFade(0f, duration).ToAwaiter(ct);
				if (!ct.IsCancellationRequested && !(gameObject == null) && gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
			}
		}

		public override void OpenImmediately()
		{
			int num = canvasGroup.DOKill();
			canvasGroup.alpha = 1f;
			canvasGroup.blocksRaycasts = true;
		}

		public override void CloseImmediately()
		{
			int num = canvasGroup.DOKill();
			canvasGroup.alpha = 0f;
			canvasGroup.blocksRaycasts = false;
		}
	}
}
