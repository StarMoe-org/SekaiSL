using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveSoloDeck
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("leader")]
		public int? leader;

		[global::MessagePack.KeyAttribute("support1")]
		public int? support1;

		[global::MessagePack.KeyAttribute("support2")]
		public int? support2;

		[global::MessagePack.KeyAttribute("support3")]
		public int? support3;

		[global::MessagePack.KeyAttribute("support4")]
		public int? support4;

		public UserChallengeLiveSoloDeck()
		{
		}

		public UserChallengeLiveSoloDeck(int characterId)
		{
			this.characterId = characterId;
			leader = null;
			support1 = null;
			support2 = null;
			support3 = null;
			support4 = null;
		}
	}
}
