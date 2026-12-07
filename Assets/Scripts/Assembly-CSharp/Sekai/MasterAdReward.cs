using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAdReward : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string AD_REWARD_PLAY_TYPE_CRYSTAL_SHOP = "billing_shop_for_jewel";

		public const string AD_REWARD_PLAY_TYPE_PRESENT_BOX = "present_box";

		public const string AD_REWARD_PLAY_TYPE_EVENT_EXCHANGE = "event_exchange";

		public const string AD_REWARD_PLAY_TYPE_LIVE_BONUS = "boost";

		public const string AD_REWARD_PLAY_TYPE_LIVE_MISSION = "live_mission";

		public const string AD_REWARD_PLAY_TYPE_MUSIC_SHOP = "music_shop";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("adRewardPlayType")]
		public string adRewardPlayType;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("liveBonusCount")]
		public int liveBonusCount;

		[global::MessagePack.KeyAttribute("dailyLimitCount")]
		public int dailyLimitCount;

		[global::MessagePack.KeyAttribute("displayFlg")]
		public bool displayFlg;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool CheckPeriod => TimeUtility.IsWithinCurrentTime(startAt, endAt);

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
