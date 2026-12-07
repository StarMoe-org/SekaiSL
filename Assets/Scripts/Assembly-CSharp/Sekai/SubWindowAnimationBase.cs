using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public abstract class SubWindowAnimationBase : global::UnityEngine.MonoBehaviour, ISubWindowAnimation
	{
		public virtual void InitializeAnimation()
		{
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask OpenAnimation(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask CloseAnimation(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask CloseAnimation(float duration, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
		}

		public virtual void OpenImmediately()
		{
		}

		public virtual void CloseImmediately()
		{
		}

		public virtual void Complete()
		{
		}
	}
}
