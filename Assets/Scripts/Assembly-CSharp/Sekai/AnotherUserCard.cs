using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AnotherUserCard
	{
		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("masterRank")]
		public int masterRank;

		[global::MessagePack.KeyAttribute("specialTrainingStatus")]
		public string specialTrainingStatus;

		[global::MessagePack.KeyAttribute("defaultImage")]
		public string defaultImage;
	}
}
