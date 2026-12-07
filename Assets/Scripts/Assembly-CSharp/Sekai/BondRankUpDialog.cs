using System.Threading;
using Beebyte.Obfuscator;
using Cysharp.Threading.Tasks;

using UnityEngine;

namespace Sekai
{
	public class BondRankUpDialog : SubWindowDialog
	{
		

		private global::System.Threading.CancellationTokenSource animationCts;

		private UnitType type;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(int characterId1, int characterId2, int beforeRank, int afterRank)
		{
			global::UnityEngine.Canvas component = GetComponent<global::UnityEngine.Canvas>();
			int live2DSortingOrder = ((!(component != null)) ? 302 : (component.sortingOrder + 1));
			
			animationCts = new global::System.Threading.CancellationTokenSource();
			global::System.Threading.CancellationTokenSource cancellationTokenSource = animationCts;
			
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			
			{
				animationCts?.Cancel();
			}
		}
	}
}
