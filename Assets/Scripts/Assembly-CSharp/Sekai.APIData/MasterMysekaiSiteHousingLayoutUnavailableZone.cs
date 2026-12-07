using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSiteHousingLayoutUnavailableZone
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiSiteLayoutId")]
		public int mysekaiSiteLayoutId;

		[global::MessagePack.KeyAttribute("startX")]
		public int startX;

		[global::MessagePack.KeyAttribute("startY")]
		public int startY;

		[global::MessagePack.KeyAttribute("startZ")]
		public int startZ;

		[global::MessagePack.KeyAttribute("width")]
		public int width;

		[global::MessagePack.KeyAttribute("height")]
		public int height;

		[global::MessagePack.KeyAttribute("depth")]
		public int depth;
	}
}
