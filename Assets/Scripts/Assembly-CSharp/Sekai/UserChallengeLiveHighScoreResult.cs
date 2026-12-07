using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveHighScoreResult
	{
		[global::MessagePack.KeyAttribute("beforeHighScore")]
		public int beforeHighScore;

		[global::MessagePack.KeyAttribute("afterHighScore")]
		public int afterHighScore;

		[global::MessagePack.KeyAttribute("rewards")]
		public UserGrantedChallengeLiveHighScoreReward[] rewards;
	}
}
