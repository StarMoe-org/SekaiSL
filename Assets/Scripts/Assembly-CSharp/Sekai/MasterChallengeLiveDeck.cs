using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterChallengeLiveDeck
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("cardLimit")]
		public int cardLimit;
	}
}
