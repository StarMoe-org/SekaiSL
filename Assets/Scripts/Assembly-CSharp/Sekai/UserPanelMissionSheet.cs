using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPanelMissionSheet
	{
		[global::MessagePack.KeyAttribute("panelMissionCampaignId")]
		public int panelMissionCampaignId;

		[global::MessagePack.KeyAttribute("panelMissionSheetId")]
		public int panelMissionSheetId;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsDummy;
	}
}
