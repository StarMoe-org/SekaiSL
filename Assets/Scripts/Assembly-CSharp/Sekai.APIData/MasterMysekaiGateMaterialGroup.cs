using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGateMaterialGroup
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("mysekaiMaterialId")]
		public int mysekaiMaterialId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
