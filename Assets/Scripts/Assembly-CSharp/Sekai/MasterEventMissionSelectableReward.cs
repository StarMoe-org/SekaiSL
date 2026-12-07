using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventMissionSelectableReward
	{
		[global::MessagePack.KeyAttribute("id")]
		public int Id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int GroupId;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int ResourceBoxId;
	}
}
