using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBirthdayParty
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("birthdayStartAt")]
		public long birthdayStartAt;

		[global::MessagePack.KeyAttribute("closedAt")]
		public long closedAt;

		[global::MessagePack.KeyAttribute("deliveryItemMaterialId")]
		public int deliveryItemMaterialId;

		[global::MessagePack.KeyAttribute("deliveryRewardMysekaiMaterialId")]
		public int deliveryRewardMysekaiMaterialId;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestSpawnLimitedRelationGroupId")]
		public int mysekaiSiteHarvestSpawnLimitedRelationGroupId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtureId")]
		public int mysekaiSiteHarvestFixtureId;
	}
}
