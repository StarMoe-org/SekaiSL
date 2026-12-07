using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHarvestMap
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("userMysekaiSiteHarvestFixtures")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestFixture> userMysekaiSiteHarvestFixtures;

		[global::MessagePack.KeyAttribute("userMysekaiSiteHarvestResourceDrops")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> userMysekaiSiteHarvestResourceDrops;
	}
}
