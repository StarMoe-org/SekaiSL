using System.Threading;
using CP;
using Cysharp.Threading.Tasks;

using UnityEngine;

namespace Sekai
{
	public class CharacterRankUpSubWindowDialog : SubWindowDialog
	{
		

		private global::System.Threading.CancellationTokenSource animationCts;

		public static async global::Cysharp.Threading.Tasks.UniTask ShowRankUpDialog(int characterId, int beforeRank, int currentRank)
		{
			CharacterRankUpSubWindowDialog rankUpDialog = ScreenManager.Instance.ShowDialog<CharacterRankUpSubWindowDialog>(DialogType.CharacterRankUpSubWindowDialog);
			rankUpDialog.Setup(characterId, beforeRank, currentRank);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => rankUpDialog == null);
		}

		public void Setup(int characterId, int beforeRank, int afterRank)
		{
			animationCts = new global::System.Threading.CancellationTokenSource();
			
			global::System.Threading.CancellationTokenSource cancellationTokenSource = animationCts;
			
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_RANKUP");
		}

		public override void Close()
		{
			{
				animationCts.Cancel();
			}
		}
	}
}
