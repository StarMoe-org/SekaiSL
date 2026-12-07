using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class AnimatorExtensions
	{
		public static async global::Cysharp.Threading.Tasks.UniTask PlayAsync(this global::UnityEngine.Animator self, string stateName, global::System.Threading.CancellationToken ctx = default(global::System.Threading.CancellationToken), bool skipAnimationOnCancel = false)
		{
			self.Play(stateName);
			try
			{
				await self.WaitUntilEndStateAsync(stateName, ctx);
			}
			catch (global::System.Exception)
			{
				if (skipAnimationOnCancel && self != null)
				{
					self.PlaySkip(stateName);
				}
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask PlayFromStartAsync(this global::UnityEngine.Animator self, string stateName, int layer = -1, global::System.Threading.CancellationToken ctx = default(global::System.Threading.CancellationToken))
		{
			self.Play(stateName, layer, 0f);
			await self.WaitUntilEndStateAsync(stateName, ctx).SuppressCancellationThrow();
			if (ctx.IsCancellationRequested)
			{
				self.Play(stateName, 0, 1f);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask WaitUntilEndStateAsync(this global::UnityEngine.Animator self, string stateName, global::System.Threading.CancellationToken ctx = default(global::System.Threading.CancellationToken))
		{
			self.Update(0f);
			global::System.Threading.CancellationToken combineCtx = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ctx, self.gameObject.GetCancellationTokenOnDestroy()).Token;
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => combineCtx.IsCancellationRequested || self.GetCurrentAnimatorStateInfo(0).IsName(stateName), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, combineCtx);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => combineCtx.IsCancellationRequested || self.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, combineCtx);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask CrossFadeInFixedTimeAsync(this global::UnityEngine.Animator self, string stateName, float fixedTransitionDuration, global::System.Threading.CancellationToken ctx = default(global::System.Threading.CancellationToken))
		{
			self.CrossFadeInFixedTime(stateName, fixedTransitionDuration);
			await self.WaitUntilEndStateAsync(stateName, ctx).SuppressCancellationThrow();
		}

		public static void InitializeState(this global::UnityEngine.Animator self, string stateName, int layer = 0)
		{
			self.Play(stateName, layer, 0f);
		}

		public static void PlaySkip(this global::UnityEngine.Animator self, string stateName, int layer = 0)
		{
			self.Play(stateName, layer, 0f);
			self.ForceStateNormalizedTime(1f);
			self.Update(0f);
		}

		public static void Skip(this global::UnityEngine.Animator self, string stateName, int layer = 0)
		{
			self.Play(stateName, layer, 1f);
		}

		public static global::UnityEngine.AnimationClip GetAnimationClip(this global::UnityEngine.Animator self, string clipName)
		{
			return self.runtimeAnimatorController.animationClips.FirstOrDefault((global::UnityEngine.AnimationClip x) => x.name == clipName);
		}

		public static float GetAnimationClipLength(this global::UnityEngine.Animator self, string clipName)
		{
			return self.GetAnimationClip(clipName).length;
		}
	}
}
