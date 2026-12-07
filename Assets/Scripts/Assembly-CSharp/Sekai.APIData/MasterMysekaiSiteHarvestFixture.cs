using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSiteHarvestFixture : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtureType")]
		public string mysekaiSiteHarvestFixtureType;

		[global::MessagePack.KeyAttribute("mysekaiSiteBulkHarvestTargetId")]
		public int mysekaiSiteBulkHarvestTargetId;

		[global::MessagePack.KeyAttribute("hp")]
		public int hp;

		[global::MessagePack.KeyAttribute("lastAttackStamina")]
		public int lastAttackStamina;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtureRarityType")]
		public string mysekaiSiteHarvestFixtureRarityType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
			
		}
	}
}
