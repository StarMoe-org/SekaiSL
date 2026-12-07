using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRuleSlide
	{
		public const string MUSIC_SHOP = "MUSIC_SHOP";

		public const string WORLD_MAP = "WORLD_MAP";

		public const string WORLD_MAP_V2 = "WORLD_MAP_V2";

		public const string MULTI_LIVE = "MULTI_LIVE";

		public const string COSTUME_CHANGE = "COSTUME_CHANGE";

		public const string COSTUME_CHANGE_MIKU = "COSTUME_CHANGE_MIKU";

		public const string AREA_SHOP_SEKAI = "AREA_SHOP_SEKAI";

		public const string AREA_SHOP_SCHOOL = "AREA_SHOP_SCHOOL";

		public const string VIRTUAL_LIVE_OVERVIEW = "VIRTUAL_LIVE_OVERVIEW";

		public const string VIRTUAL_WAITING_ROOM = "VIRTUAL_WAITING_ROOM";

		public const string VIRTUAL_LIVE_MESSAGE = "VIRTUAL_LIVE_MESSAGE";

		public const string VIRTUAL_IN_LIVE = "VIRTUAL_IN_LIVE";

		public const string MISSION = "MISSION";

		public const string COSTUME_SHOP = "COSTUME_SHOP";

		public const string CHARACTER_RANK = "CHARACTER_RANK";

		public const string CHALLENGE_LIVE = "CHALLENGE_LIVE";

		public const string SKILL_UP = "SKILL_UP";

		public const string STAMP_SHOP = "STAMP_SHOP";

		public const string MASTER_TRAINING = "MASTER_TRAINING";

		public const string ANOTHER_VOCAL_SHOP = "ANOTHER_VOCAL_SHOP";

		public const string WAITING_ROOM = "WAITING_ROOM";

		public const string FREE_STAMP = "FREE_STAMP";

		public const string SUMMARY = "SUMMARY";

		public const string FREE_LIVE = "FREE_LIVE";

		public const string LESSON = "LESSON";

		public const string SPECIAL_TRAINING = "SPECIAL_TRAINING";

		public const string EVENT_TOP = "EVENT_TOP";

		public const string EVENT_DECK = "EVENT_DECK";

		public const string AUTO_LIVE = "AUTO_LIVE";

		public const string GUIDE_LIVE_BONUS = "LIVE_BONUS";

		public const string GUILD_VIRTUAL_LIVE_TOP = "GUILD_VIRTUAL_LIVE_TOP";

		public const string GACHA_ITEM = "GACHA_ITEM";

		public const string STORY_EVENT = "STORY_EVENT";

		public const string FRIEND_LIST = "FRIEND_LIST";

		public const string SELECT_LIST = "SELECT_LIST";

		public const string GACHA_BONUS = "GACHA_BONUS";

		public const string CHANGEROOM_MEMBER = "CHANGEROOM_MEMBER";

		public const string CUSTOM_PROFILE = "CUSTOM_PROFILE";

		public const string PIAPRO_BONUS = "PIAPRO_BONUS";

		public const string BONDS = "BONDS";

		public const string RANK_MATCH = "RANK_MATCH";

		public const string COLORFUL_SELECT_LIST = "COLORFUL_SELECT_LIST";

		public const string COLORFUL_SELECT_AND_FORTUNE_FLOWER = "COLORFUL_SELECT_AND_FORTUNE_FLOWER";

		public const string GACHA_RECOLLECTION_SELECT = "GACHA_RECOLLECTION_SELECT";

		public const string GACHA_RATE_CHOICE = "RATE_CHOICE";

		public const string STAMP_MISSION = "STAMP_MISSION";

		public const string STAMP_MISSION_3RD_ANNIV = "STAMP_MISSION_3RD_ANNIV";

		public const string MY_LIST = "MYLIST";

		public const string PLAYER_FRAME = "PLAYER_FRAME";

		public const string MYSEKAI_LAYOUT = "MYSEKAI_LAYOUT";

		public const string MYSEKAI_DISPLAY = "MYSEKAI_DISPLAY";

		public const string MYSEKAI_CONVERT = "MYSEKAI_CONVERT";

		public const string MYSEKAI_CANVAS = "MYSEKAI_CANVAS";

		public const string MYSEKAI_PHOTO = "MYSEKAI_PHOTO";

		public const string MYSEKAI_SECRET_SHOP = "MYSEKAI_SECRET_SHOP";

		public const string MYSEKAI_MULTIPLAY = "MYSEKAI_MULTIPLAY";

		public const string MYSEKAI_INVITE_CHARACTER = "MYSEKAI_INVITE_CHARACTER";

		public const string MYSEKAI_INVITE_CHEST = "MYSEKAI_INVITE_CHEST";

		public const string MYSEKAI_SKETCH = "MYSEKAI_SKETCH";

		public const string MYSEKAI_FIXTURE_BONUS = "MYSEKAI_FIXTURE_BONUS";

		public const string MYSEKAI_DELIVERY = "MYSEKAI_DELIVERY";

		public const string MYSEKAI_BIRTHDAY = "MYSEKAI_BIRTHDAY";

		public const string MYSEKAI_BULK_HARVEST = "MYSEKAI_BULK_HARVEST";

		public const string MUSIC_SCORE_MAKER_INGAME_ENTER = "MUSIC_SCORE_MAKER_INGAME_ENTER";

		public const string MUSIC_SCORE_MAKER_INGAME_LONG = "MUSIC_SCORE_MAKER_INGAME_LONG";

		public const string MUSIC_SCORE_MAKER_INGAME_COPY = "MUSIC_SCORE_MAKER_INGAME_COPY";

		public const string MUSIC_SCORE_MAKER_INGAME_BPM = "MUSIC_SCORE_MAKER_INGAME_BPM";

		public const string MUSIC_SCORE_MAKER_INGAME_ERROR = "MUSIC_SCORE_MAKER_INGAME_ERROR";

		public const string MUSIC_SCORE_MAKER_OUTGAME = "MUSIC_SCORE_MAKER_OUTGAME";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("ruleSlideType")]
		public string ruleSlideType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;
	}
}
