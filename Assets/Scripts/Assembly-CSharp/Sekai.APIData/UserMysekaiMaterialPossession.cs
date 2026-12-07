using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiMaterialPossession
	{
		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
