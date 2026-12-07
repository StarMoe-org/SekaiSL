using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class EventRankingRewardCondition : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.EventRankingRewardConditionType RewardConditionType;

		[global::MessagePack.KeyAttribute("rewardConditionType")]
		public string rewardConditionType;

		[global::MessagePack.KeyAttribute("conditionValue")]
		public int conditionValue;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			RewardConditionType = global::CP.TextUtility.StringToEnum(rewardConditionType, global::Sekai.EventRankingRewardConditionType.leader_character_play_count);
		}
	}
}
