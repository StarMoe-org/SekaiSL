using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAfterBillingAPIRequest
	{
		[global::MessagePack.KeyAttribute("receipt")]
		public string receipt;
	}
}
