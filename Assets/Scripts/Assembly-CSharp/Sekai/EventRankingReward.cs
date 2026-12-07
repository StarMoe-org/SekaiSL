using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class EventRankingReward : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventRankingRewardRangeId")]
		public int eventRankingRewardRangeId;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("rewardConditionType")]
		public string rewardConditionType;

		[global::MessagePack.KeyAttribute("conditionValue")]
		public int conditionValue;

		[global::MessagePack.IgnoreMemberAttribute]
		public EventRankingRewardConditionType RewardConditionType;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			RewardConditionType = global::CP.TextUtility.StringToEnum(rewardConditionType, EventRankingRewardConditionType.leader_character_play_count);
		}
	}
}
