using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterShopItem
	{
		public const string TYPE_NORMAL = "area_item";

		public const string TYPE_MUSIC = "music";

		public const string TYPE_MUSIC_VOCAL = "music_vocal";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("shopId")]
		public int shopId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long? endAt;

		[global::MessagePack.KeyAttribute("costs")]
		public MasterShopItemCost[] costs;
	}
}
