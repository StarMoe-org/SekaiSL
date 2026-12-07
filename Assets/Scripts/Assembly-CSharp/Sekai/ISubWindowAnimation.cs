using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public interface ISubWindowAnimation
	{
		void InitializeAnimation();

		global::Cysharp.Threading.Tasks.UniTask OpenAnimation(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken));

		global::Cysharp.Threading.Tasks.UniTask CloseAnimation(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken));

		void OpenImmediately();

		void CloseImmediately();

		void Complete();
	}
}
