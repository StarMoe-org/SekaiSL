using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiRecycleMaterialRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiMaterialId")]
		public int mysekaiMaterialId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
