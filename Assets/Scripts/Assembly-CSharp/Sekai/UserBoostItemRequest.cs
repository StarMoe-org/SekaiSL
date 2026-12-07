using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBoostItemRequest
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class Cost
		{
			[global::MessagePack.KeyAttribute("resourceId")]
			public int resourceId;

			[global::MessagePack.KeyAttribute("resourceType")]
			public string resourceType;

			[global::MessagePack.KeyAttribute("quantity")]
			public int quantity;
		}

		[global::MessagePack.KeyAttribute("costs")]
		public Cost[] costs;
	}
}
