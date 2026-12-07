using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterLevel
	{
		public const string LEVEL_TYPE_CARD = "card";

		public const string LEVEL_TYPE_CARD_SKILL_1 = "card_skill_1";

		public const string LEVEL_TYPE_CARD_SKILL_2 = "card_skill_2";

		public const string LEVEL_TYPE_CARD_SKILL_3 = "card_skill_3";

		public const string LEVEL_TYPE_CARD_SKILL_4 = "card_skill_4";

		public const string LEVEL_TYPE_CARD_SKILL_BIRTHDAY = "card_skill_birthday";

		public const string LEVEL_TYPE_USER = "user";

		public const string LEVEL_TYPE_UNIT = "unit";

		public const string LEVEL_TYPE_CHARACTER = "character";

		public const string LEVEL_TYPE_BONDS = "bonds";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("levelType")]
		public string levelType;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("totalExp")]
		public int totalExp;
	}
}
