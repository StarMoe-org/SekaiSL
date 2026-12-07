using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserNews
	{
		public const string TAG_INFORMATION = "information";

		public const string TAG_EVENT = "event";

		public const string TAG_GACHA = "gacha";

		public const string TAG_MUSIC = "music";

		public const string TAG_CAMPAIGN = "campaign";

		public const string TAG_BUG = "bug";

		public const string TAG_UPDATE = "update";

		public const string TYPE_NEWS = "normal";

		public const string TYPE_BUG = "bug";

		public const string TYPE_CONTENT = "content";

		public const string BROWSE_INTERNAL = "internal";

		public const string BROWSE_EXTERNAL = "external";

		public const string IOS = "iOS";

		public const string ANDROID = "Android";

		public const string ALL = "all";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("displayOrder")]
		public int displayOrder;

		[global::MessagePack.KeyAttribute("informationType")]
		public string informationType;

		[global::MessagePack.KeyAttribute("informationTag")]
		public string informationTag;

		[global::MessagePack.KeyAttribute("browseType")]
		public string browseType;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("path")]
		public string path;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long? endAt;

		[global::MessagePack.KeyAttribute("bannerAssetbundleName")]
		public string bannerAssetbundleName;

		[global::MessagePack.KeyAttribute("platform")]
		public string platform;
	}
}
