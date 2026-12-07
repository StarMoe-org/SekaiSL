using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaCeilExchangeRequest
	{
		[global::MessagePack.KeyAttribute("gachaCeilExchangeIds")]
		public int[] gachaCeilExchangeIds;

		[global::MessagePack.KeyAttribute("gachaCeilExchangeRequest")]
		public UserGachaCeilItemExchangeRequest gachaCeilExchangeRequest;
	}
}
