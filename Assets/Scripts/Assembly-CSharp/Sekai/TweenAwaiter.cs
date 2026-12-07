using System;
using System.Runtime.CompilerServices;
using System.Threading;
using DG.Tweening;

namespace Sekai
{
	public struct TweenAwaiter : global::System.Runtime.CompilerServices.ICriticalNotifyCompletion, global::System.Runtime.CompilerServices.INotifyCompletion
	{
		private global::DG.Tweening.Tween tween;

		private global::System.Threading.CancellationToken cancellationToken;

		public bool IsCompleted => !tween.IsPlaying();

		public TweenAwaiter(global::DG.Tweening.Tween tween, global::System.Threading.CancellationToken cancellationToken)
		{
			this.tween = tween;
			this.cancellationToken = cancellationToken;
		}

		public void GetResult()
		{
			cancellationToken.ThrowIfCancellationRequested();
		}

		public void OnCompleted(global::System.Action continuation)
		{
			UnsafeOnCompleted(continuation);
		}

		public void UnsafeOnCompleted(global::System.Action continuation)
		{
			global::System.Threading.CancellationTokenRegistration regist = default;
			global::DG.Tweening.Tween tweenObj = this.tween;
			global::DG.Tweening.Tween tween = tweenObj.OnKill(() =>
			{
				regist.Dispose();
				continuation();
			});
			global::System.Action callback = () =>
			{
				tweenObj.Kill(complete: true);
			};
			regist = cancellationToken.Register(callback);
		}

		public TweenAwaiter GetAwaiter()
		{
			return this;
		}
	}
}
