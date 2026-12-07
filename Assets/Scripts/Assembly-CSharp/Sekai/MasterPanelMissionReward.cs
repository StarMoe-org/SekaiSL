using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPanelMissionReward
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("missionType")]
		public string missionType;

		[global::MessagePack.KeyAttribute("missionId")]
		public int missionId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;
	}
}
