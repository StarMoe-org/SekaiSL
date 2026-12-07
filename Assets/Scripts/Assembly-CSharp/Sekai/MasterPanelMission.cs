using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPanelMission
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("panelMissionSheetId")]
		public int panelMissionSheetId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("requirement1")]
		public int requirement1;

		[global::MessagePack.KeyAttribute("requirement2")]
		public int requirement2;

		[global::MessagePack.KeyAttribute("panelMissionType")]
		public string panelMissionType;

		[global::MessagePack.KeyAttribute("rewards")]
		public MasterPanelMissionReward[] rewards;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsAmPmMission
		{
			get
			{
				
				return false;
			}
		}
	}
}
