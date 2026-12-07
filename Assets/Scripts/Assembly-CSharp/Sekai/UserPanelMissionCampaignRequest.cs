using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPanelMissionCampaignRequest
	{
		[global::MessagePack.KeyAttribute("panelMissionCampaignId")]
		public int panelMissionCampaignId;

		[global::MessagePack.KeyAttribute("panelMissionSheetIds")]
		public int[] panelMissionSheetIds;
	}
}
