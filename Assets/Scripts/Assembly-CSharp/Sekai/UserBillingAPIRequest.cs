using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBillingAPIRequest
	{
		[global::MessagePack.KeyAttribute("receipt")]
		public string receipt;

		[global::MessagePack.KeyAttribute("signature")]
		public string signature;
	}
}
