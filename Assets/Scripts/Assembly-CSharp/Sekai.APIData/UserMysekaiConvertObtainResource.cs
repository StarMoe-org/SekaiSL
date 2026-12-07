using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiConvertObtainResource
	{
		[global::MessagePack.KeyAttribute("slotId")]
		public int slotId;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
