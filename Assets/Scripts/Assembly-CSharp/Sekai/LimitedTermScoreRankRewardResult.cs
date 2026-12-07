using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class LimitedTermScoreRankRewardResult
	{
		[global::MessagePack.KeyAttribute("obtainedRewards")]
		public UserResource[] obtainedRewards;

		[global::MessagePack.KeyAttribute("scoreRankRewardType")]
		public string scoreRankRewardType;

		[global::MessagePack.IgnoreMemberAttribute]
		public ScoreRankRewardType ScoreRankRewardType => global::CP.TextUtility.StringToEnum(scoreRankRewardType, ScoreRankRewardType.birthday);
	}
}
