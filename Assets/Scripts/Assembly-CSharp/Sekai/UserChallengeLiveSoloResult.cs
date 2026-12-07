using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveSoloResult
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("highScore")]
		public int highScore;

		public UserChallengeLiveSoloResult()
		{
		}

		public UserChallengeLiveSoloResult(int characterId)
		{
			this.characterId = characterId;
			highScore = 0;
		}
	}
}
