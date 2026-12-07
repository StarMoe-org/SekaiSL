using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHarvestRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtureTarget")]
		public MysekaiSiteHarvestFixtureTarget mysekaiSiteHarvestFixtureTarget;

		[global::MessagePack.KeyAttribute("mysekaiToolUsed")]
		public MysekaiToolUsed mysekaiToolUsed;

		[global::MessagePack.KeyAttribute("mysekaiStaminaUseds")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiStaminaUsed> mysekaiStaminaUseds;
	}
}
