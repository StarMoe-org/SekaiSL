using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserConvertedGachaCeilItem
	{
		[global::MessagePack.KeyAttribute("gachaCeilItemId")]
		public int gachaCeilItemId;

		[global::MessagePack.KeyAttribute("beforeQuantity")]
		public int beforeQuantity;

		[global::MessagePack.KeyAttribute("afterQuantity")]
		public int afterQuantity;

		[global::MessagePack.KeyAttribute("convertedUserResources")]
		public UserResource[] convertedUserResources;
	}
}
