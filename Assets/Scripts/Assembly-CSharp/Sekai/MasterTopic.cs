using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterTopic : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string TOPICTYPE_LIVE_COSTUME = "live_costume";

		public const string TOPICTYPE_MUSIC = "music";

		public const string TOPICTYPE_MUSIC_DIFFICULTY = "music_difficulty";

		public const string TOPICTYPE_MUSIC_VOCAL = "music_vocal";

		public const string TOPICTYPE_SHOP_ITEM = "shop_item";

		public const string TOPICTYPE_SPECIAL_STORY_EPISODE = "special_story_episode";

		public const string TOPICTYPE_UNIT_STORY_EPISODE = "unit_story_episode";

		public const string TOPICTYPE_EVENT_STORY_EPISODE = "event_story_episode";

		public const string TOPICTYPE_RULE_SLIDE = "rule_slide";

		public const string TOPICTYPE_VIRTUAL_LIVE_REWARD = "virtual_live_reward";

		public const string TOPICTYPE_VIRTUAL_LIVE_TUTORIAL = "virtual_live_tutorial";

		public const string TOPICTYPE_CHALLENGE_LIVE = "challenge_live";

		public const string TOPICTYPE_ATTRIBUTE_AREA_ITEM_SHOP = "attribute_area_item_shop";

		public const string TOPICTYPE_FACILITY_CARD_SKILL = "facility_card_skill";

		public const string TOPICTYPE_APP_RATING = "app_rating";

		public const string TOPICTYPE_INHERIT_COMPLETE = "inherit_complete";

		public const string TOPICTYPE_CUT_IN_VOICE = "cut_in_voice";

		public const string TOPICTYPE_RANK_MATCH = "rank_match_unlock";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("topicType")]
		public string topicType;

		[global::MessagePack.KeyAttribute("topicTypeId")]
		public int topicTypeId;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = topicType;
			topicType = ((text == null) ? null : string.Intern(text));
		}
	}
}
