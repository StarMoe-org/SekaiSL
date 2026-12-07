using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGrantedChallengeLiveHighScoreReward
	{
		[global::MessagePack.KeyAttribute("challengeLiveHighScoreId")]
		public int challengeLiveHighScoreId;

		[global::MessagePack.KeyAttribute("userResources")]
		public UserResource[] userResources;
	}
}
