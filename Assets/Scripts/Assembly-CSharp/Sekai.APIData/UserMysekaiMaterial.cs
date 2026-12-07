using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiMaterial
	{
		[global::MessagePack.KeyAttribute("mysekaiMaterialId")]
		public int mysekaiMaterialId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("lastObtainedAt")]
		public long lastObtainedAt;
	}
}
