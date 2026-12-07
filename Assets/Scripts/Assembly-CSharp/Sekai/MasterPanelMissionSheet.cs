using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPanelMissionSheet
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("panelMissionSheetGroupId")]
		public int panelMissionSheetGroupId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("panelMissions")]
		public MasterPanelMission[] panelMissions;

		[global::MessagePack.KeyAttribute("rewards")]
		public MasterPanelMissionReward[] rewards;

		[global::MessagePack.KeyAttribute("isInitialSelected")]
		public bool isInitialSelected;
	}
}
