using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;

namespace Sekai
{
	public static class TweenAwaiterExtention
	{
		public static TweenAwaiter ToAwaiter(this global::DG.Tweening.Tween self, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			return new TweenAwaiter(self, cancellationToken);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ToUniTask(this TweenAwaiter awaiter, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => !awaiter.IsCompleted, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
		}
	}
}
