using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiBlueprintMysekaiCanvasRelation
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintId")]
		public int mysekaiBlueprintId;

		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
