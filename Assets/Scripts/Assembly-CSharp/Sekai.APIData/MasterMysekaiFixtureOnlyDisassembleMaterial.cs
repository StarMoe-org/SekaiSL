using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureOnlyDisassembleMaterial
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiMaterialId")]
		public int mysekaiMaterialId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
