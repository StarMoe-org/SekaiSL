using System.Threading;
using CP;
using Cysharp.Threading.Tasks;

using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveStageUpSubWindowDialog : SubWindowDialog
	{
		

		private global::System.Threading.CancellationTokenSource animationCts;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int characterId, int beforeRank, int afterRank)
		{
			bool afterStageIsEx = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CheckChallengeLivExStage(characterId, afterRank);
			
			animationCts = new global::System.Threading.CancellationTokenSource();
			global::System.Threading.CancellationTokenSource cancellationTokenSource = animationCts;
			
		}

		public override void Close()
		{
			{
				animationCts?.Cancel();
			}
		}
	}
}
