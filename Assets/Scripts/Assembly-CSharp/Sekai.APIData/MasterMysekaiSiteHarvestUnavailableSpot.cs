using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSiteHarvestUnavailableSpot
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("startX")]
		public int startX;

		[global::MessagePack.KeyAttribute("startZ")]
		public int startZ;

		[global::MessagePack.KeyAttribute("width")]
		public int width;

		[global::MessagePack.KeyAttribute("height")]
		public int height;
	}
}
