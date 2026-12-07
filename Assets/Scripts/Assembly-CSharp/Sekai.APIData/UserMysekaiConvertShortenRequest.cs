using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiConvertShortenRequest
	{
		[global::MessagePack.KeyAttribute("consumeJewelQuantity")]
		public int consumeJewelQuantity;
	}
}
