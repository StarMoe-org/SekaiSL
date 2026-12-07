using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCraftRequest
	{
		[global::MessagePack.KeyAttribute("blueprintId")]
		public int blueprintId;

		[global::MessagePack.KeyAttribute("textureId")]
		public int? textureId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int? cardId;

		[global::MessagePack.KeyAttribute("isSpecialTraining")]
		public bool? isSpecialTraining;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintTermId")]
		public int? mysekaiBlueprintTermId;
	}
}
