using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterShop
	{
		public const string TYPE_NORMAL = "area_item";

		public const string TYPE_MUSIC = "music";

		public const string TYPE_COSTUME = "live_costume";

		public const string TYPE_MOVIE = "movie";

		public const string TYPE_MUSIC_VOCAL = "music_vocal";

		public const string TYPE_STAMP = "stamp";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("shopType")]
		public string shopType;

		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;
	}
}
