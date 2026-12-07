using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHarvestSpawnRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestRefreshType")]
		public string mysekaiSiteHarvestRefreshType;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("positionX")]
		public int positionX;

		[global::MessagePack.KeyAttribute("positionZ")]
		public int positionZ;
	}
}
