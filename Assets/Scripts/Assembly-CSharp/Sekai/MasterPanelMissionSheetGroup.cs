using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPanelMissionSheetGroup
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("panelMissionCampaignId")]
		public int panelMissionCampaignId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("selectableLimit")]
		public int selectableLimit;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("panelMissionSheets")]
		public MasterPanelMissionSheet[] panelMissionSheets;
	}
}
