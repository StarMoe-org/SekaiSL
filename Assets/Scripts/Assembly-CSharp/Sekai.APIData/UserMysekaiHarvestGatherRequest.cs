using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHarvestGatherRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestResourceDrops")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop> mysekaiSiteHarvestResourceDrops;
	}
}
