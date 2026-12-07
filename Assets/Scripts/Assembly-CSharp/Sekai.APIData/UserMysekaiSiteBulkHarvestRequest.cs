using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteBulkHarvestRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiSiteBulkHarvestTargetIds")]
		public global::System.Collections.Generic.List<int> mysekaiSiteBulkHarvestTargetIds;

		[global::MessagePack.KeyAttribute("targetMysekaiSiteHarvestFixtures")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.BulkHarvestFixture> targetMysekaiSiteHarvestFixtures;

		[global::MessagePack.KeyAttribute("gatherMysekaiSiteHarvestResourceDrops")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiSiteHarvestResourceDrop> gatherMysekaiSiteHarvestResourceDrops;

		[global::MessagePack.KeyAttribute("mysekaiStaminaUseds")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> mysekaiStaminaUseds;
	}
}
