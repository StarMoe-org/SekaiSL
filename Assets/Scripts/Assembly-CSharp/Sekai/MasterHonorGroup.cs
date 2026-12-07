using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterHonorGroup
	{
		public const string TYPE_CHARACTER = "character";

		public const string TYPE_ACHIEVEMENT = "achievement";

		public const string TYPE_EVENT = "event";

		public const string TYPE_BONDS = "bonds";

		public const string TYPE_RANK_LIVE = "rank_match";

		public const string TYPE_BIRTHDAY = "birthday";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("honorType")]
		public string honorType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("backgroundAssetbundleName")]
		public string backgroundAssetbundleName;

		[global::MessagePack.KeyAttribute("frameName")]
		public string frameName;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		[global::MessagePack.KeyAttribute("isMedalDisplayed")]
		public bool isMedalDisplayed;
	}
}
