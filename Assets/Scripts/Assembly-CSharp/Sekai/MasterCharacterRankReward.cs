using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacterRankReward
	{
		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceLevel")]
		public int resourceLevel;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
