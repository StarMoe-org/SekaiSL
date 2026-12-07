using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sekai.UI.Interface
{
	public interface IShuffleList
	{
		global::Cysharp.Threading.Tasks.UniTask ExecuteShuffleAsync(float power = 10000f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken));

		global::Cysharp.Threading.Tasks.UniTask ExecuteShuffleAsync<T>(T listViewItem, float power = 10000f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken));
	}
}
