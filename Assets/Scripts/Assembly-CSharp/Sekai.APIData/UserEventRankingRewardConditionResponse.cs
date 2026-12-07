using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventRankingRewardConditionResponse
	{
		[global::MessagePack.KeyAttribute("rewardCondition")]
		public EventRankingRewardCondition rewardCondition;
	}
}
