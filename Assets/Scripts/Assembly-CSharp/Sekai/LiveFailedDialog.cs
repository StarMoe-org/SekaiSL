using CP;
using Sekai.UI;

namespace Sekai
{
	public class LiveFailedDialog : CommonMultiButtonDialog
	{
		public void Setup(LiveTournamentMode tournamentMode = LiveTournamentMode.None)
		{
			CommonMultiButtonDialogObjects commonMultiButtonDialogObjects = dialogButtonObjectList.FirstOrDefault((CommonMultiButtonDialogObjects obj) => obj.Key == "Continue");
			if (commonMultiButtonDialogObjects != null)
			{
				global::Sekai.UI.CustomButton dialogButton = commonMultiButtonDialogObjects.DialogButton;
				if (tournamentMode == LiveTournamentMode.PreliminaryTournament)
				{
					dialogButton.enabled = false;
					messageBodyTextMesh.text = string.Format(WordingManager.Get("MSG_TOURNAMENT_LIVE_FAILED"));
				}
				else
				{
					dialogButton.enabled = true;
					messageBodyTextMesh.text = string.Format(WordingManager.Get("MSG_LIVE_FAILED"), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("continue_cost"));
				}
			}
		}
	}
}
