using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.DOTweenAnimation
{
	public static class DOTweenAnimationUtility
	{
		public static async global::Cysharp.Threading.Tasks.UniTask FadeInAsync(this global::UnityEngine.CanvasGroup targetCanvasGroup, float delaySecond, float duration, FadeInitializeType initializeType, global::System.Threading.CancellationToken cancellationToken)
		{
			if (initializeType == FadeInitializeType.Reset)
			{
				targetCanvasGroup.alpha = 0f;
			}
			try
			{
				if (delaySecond > 0f)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(delaySecond), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				}
				if (!(duration <= 0f))
				{
					await targetCanvasGroup.DOFade(1f, duration).ToAwaiter(cancellationToken);
				}
				else
				{
					targetCanvasGroup.alpha = 1f;
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					targetCanvasGroup.alpha = 1f;
					return;
				}
				throw ex;
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask FadeOutAsync(this global::UnityEngine.CanvasGroup targetCanvasGroup, float delaySecond, float duration, FadeInitializeType initializeType, global::System.Threading.CancellationToken cancellationToken)
		{
			if (initializeType == FadeInitializeType.Reset)
			{
				targetCanvasGroup.alpha = 1f;
			}
			try
			{
				if (delaySecond > 0f)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(delaySecond), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				}
				if (!(duration <= 0f))
				{
					await targetCanvasGroup.DOFade(0f, duration).ToAwaiter(cancellationToken);
				}
				else
				{
					targetCanvasGroup.alpha = 0f;
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					targetCanvasGroup.alpha = 0f;
					return;
				}
				throw ex;
			}
		}
	}
}
