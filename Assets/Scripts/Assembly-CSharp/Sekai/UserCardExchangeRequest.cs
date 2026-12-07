using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardExchangeRequest
	{
		[global::MessagePack.KeyAttribute("userCards")]
		public UserCard[] userCards;
	}
}
