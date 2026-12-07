using System.Threading;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class UIParticleExtensions
	{
		public static async global::Cysharp.Threading.Tasks.UniTask<bool> PlayAsync(this global::Coffee.UIExtensions.UIParticle self, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			self.Play();
			global::System.Threading.CancellationTokenSource tokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(new global::System.Threading.CancellationToken[2]
			{
				cancellationToken,
				self.GetCancellationTokenOnDestroy()
			});
			return await global::Cysharp.Threading.Tasks.UniTask.WhenAll(self.particles.Select((global::UnityEngine.ParticleSystem x) => global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => x.isPlaying, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, tokenSource.Token))).SuppressCancellationThrow();
		}
	}
}
