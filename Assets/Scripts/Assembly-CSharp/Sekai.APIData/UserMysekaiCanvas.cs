using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCanvas
	{
		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("isSpecialTraining")]
		public bool isSpecialTraining;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("lastObtainedAt")]
		public long lastObtainedAt;
	}
}
