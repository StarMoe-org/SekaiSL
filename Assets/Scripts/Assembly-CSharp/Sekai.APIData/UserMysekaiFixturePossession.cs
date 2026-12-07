using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiFixturePossession
	{
		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
