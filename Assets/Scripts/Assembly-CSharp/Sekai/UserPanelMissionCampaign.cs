using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPanelMissionCampaign
	{
		[global::MessagePack.KeyAttribute("panelMissionCampaignId")]
		public int panelMissionCampaignId;

		[global::MessagePack.KeyAttribute("userPanelMissionSheets")]
		public UserPanelMissionSheet[] userPanelMissionSheets;
	}
}
