using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiTutorialMysekaiStaminaLimit
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiSiteHarvestFixtureGroupId")]
		public int mysekaiTutorialMysekaiSiteHarvestFixtureGroupId;

		[global::MessagePack.KeyAttribute("staminaLimit")]
		public int staminaLimit;
	}
}
