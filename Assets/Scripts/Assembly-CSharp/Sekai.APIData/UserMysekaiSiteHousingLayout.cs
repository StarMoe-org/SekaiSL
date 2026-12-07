using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingLayout : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiSiteHousingLayouts")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSurfaceAppearances")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaId")]
		public int mysekaiPhenomenaId;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public bool HasAnyFixtures()
		{
			return mysekaiSiteHousingLayouts.Any((UserMysekaiSiteHousingLayoutData layout) => layout.mysekaiFixtures.Count > 0 || layout.mysekaiCustomFixturePhotos.Count > 0 || layout.mysekaiCanvases.Count > 0 || layout.mysekaiCustomFixtureCollections.Count > 0 || layout.mysekaiCustomFixturePenlights.Count > 0 || layout.mysekaiCustomFixtureHonors.Count > 0 || layout.mysekaiCustomFixtureBondsHonors.Count > 0 || layout.mysekaiCustomFixtureRecordJackets.Count > 0 || layout.mysekaiGrowingPlants.Count > 0);
		}

		public UserMysekaiSiteHousingLayout Clone()
		{
			return global::MessagePack.MessagePackSerializer.Deserialize<UserMysekaiSiteHousingLayout>(global::MessagePack.MessagePackSerializer.Serialize(this));
		}

		public MysekaiFixtureSurfaceAppearanceData GetFloorAppearanceData()
		{
			foreach (MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearance in mysekaiFixtureSurfaceAppearances)
			{
				
				return mysekaiFixtureSurfaceAppearance;
			}
			return null;
		}

		public MysekaiFixtureSurfaceAppearanceData GetWallAppearanceData()
		{
			foreach (MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearance in mysekaiFixtureSurfaceAppearances)
			{
				
				return mysekaiFixtureSurfaceAppearance;
			}
			return null;
		}
	}
}
