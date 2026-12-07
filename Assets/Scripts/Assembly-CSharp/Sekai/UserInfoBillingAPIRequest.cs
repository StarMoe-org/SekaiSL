using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserInfoBillingAPIRequest
	{
		[global::MessagePack.KeyAttribute("receipt")]
		public string receipt;
	}
}
