using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public sealed class ActionSetReleaseSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsActionSetThumbnail _actionSetThumbnail;

		public static async global::Cysharp.Threading.Tasks.UniTask Show(ReleasedActionSets[] releasedActionSets, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			foreach (ReleasedActionSets item in releasedActionSets.Where((ReleasedActionSets releasedActionSet) => releasedActionSet._actionSet != null && releasedActionSet._area != null && releasedActionSet.IsPublishingArea))
			{
				bool isFinish = false;
				ScreenManager.Instance.ShowSubWindowDialog<ActionSetReleaseSubWindowDialog>("", () =>
				{
					isFinish = true;
				}, allowCloseExternal: true, DialogType.ActionSetReleaseSubWindowDialog).Setup(item.AreaName, item.ReleasedActionSetCount);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			}
		}

		public void Setup(string areaName, int releasedActionSetCount)
		{
			_actionSetThumbnail.Setup(releasedActionSetCount);
			string value = string.Format(WordingManager.Get("WORD_ACTION_SET_RELEASE_FORMAT"), areaName);
			messageBodyText.SetText(value);
		}
	}
}
