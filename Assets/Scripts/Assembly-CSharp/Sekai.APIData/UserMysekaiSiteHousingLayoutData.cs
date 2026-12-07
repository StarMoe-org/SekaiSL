using System.Collections.Generic;
using CP;
using CP.Extensions;
using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingLayoutData : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiLayoutType")]
		public string mysekaiLayoutType;

		[global::MessagePack.KeyAttribute("mysekaiFixtures")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> mysekaiFixtures;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixturePhotos")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> mysekaiCustomFixturePhotos;

		[global::MessagePack.KeyAttribute("mysekaiCanvases")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout> mysekaiCanvases;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureCollections")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> mysekaiCustomFixtureCollections;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixturePenlights")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout> mysekaiCustomFixturePenlights;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureHonors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout> mysekaiCustomFixtureHonors;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureBondsHonors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout> mysekaiCustomFixtureBondsHonors;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureRecordJackets")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout> mysekaiCustomFixtureRecordJackets;

		[global::MessagePack.KeyAttribute("mysekaiGrowingPlants")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout> mysekaiGrowingPlants;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}

		

		public void RemoveFixture(string mysekaiUniqueId)
		{
			foreach (UserMysekaiFixtureLayout mysekaiFixture in mysekaiFixtures)
			{
				if (!(mysekaiFixture.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag = mysekaiFixtures.Remove(mysekaiFixture);
				return;
			}
			foreach (UserMysekaiCustomFixturePhotoLayout mysekaiCustomFixturePhoto in mysekaiCustomFixturePhotos)
			{
				if (!(mysekaiCustomFixturePhoto.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag2 = mysekaiCustomFixturePhotos.Remove(mysekaiCustomFixturePhoto);
				return;
			}
			foreach (UserMysekaiCanvasLayout mysekaiCanvase in mysekaiCanvases)
			{
				if (!(mysekaiCanvase.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag3 = mysekaiCanvases.Remove(mysekaiCanvase);
				return;
			}
			foreach (UserMysekaiCustomFixtureCollectionLayout mysekaiCustomFixtureCollection in mysekaiCustomFixtureCollections)
			{
				if (!(mysekaiCustomFixtureCollection.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag4 = mysekaiCustomFixtureCollections.Remove(mysekaiCustomFixtureCollection);
				return;
			}
			foreach (UserMysekaiCustomFixturePenlightLayout mysekaiCustomFixturePenlight in mysekaiCustomFixturePenlights)
			{
				if (!(mysekaiCustomFixturePenlight.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag5 = mysekaiCustomFixturePenlights.Remove(mysekaiCustomFixturePenlight);
				return;
			}
			foreach (UserMysekaiCustomFixtureHonorLayout mysekaiCustomFixtureHonor in mysekaiCustomFixtureHonors)
			{
				if (!(mysekaiCustomFixtureHonor.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag6 = mysekaiCustomFixtureHonors.Remove(mysekaiCustomFixtureHonor);
				return;
			}
			foreach (UserMysekaiCustomFixtureBondsHonorLayout mysekaiCustomFixtureBondsHonor in mysekaiCustomFixtureBondsHonors)
			{
				if (!(mysekaiCustomFixtureBondsHonor.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag7 = mysekaiCustomFixtureBondsHonors.Remove(mysekaiCustomFixtureBondsHonor);
				return;
			}
			foreach (UserMysekaiGrowingPlantLayout mysekaiGrowingPlant in mysekaiGrowingPlants)
			{
				if (!(mysekaiGrowingPlant.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag8 = mysekaiGrowingPlants.Remove(mysekaiGrowingPlant);
				return;
			}
			foreach (UserMysekaiCustomFixtureRecordJacketLayout mysekaiCustomFixtureRecordJacket in mysekaiCustomFixtureRecordJackets)
			{
				if (!(mysekaiCustomFixtureRecordJacket.mysekaiUniqueId == mysekaiUniqueId))
				{
					continue;
				}
				bool flag9 = mysekaiCustomFixtureRecordJackets.Remove(mysekaiCustomFixtureRecordJacket);
				break;
			}
		}

		public int GetFixtureLayoutCount()
		{
			
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> list = mysekaiCustomFixturePhotos;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout> list2 = mysekaiCanvases;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> list3 = mysekaiCustomFixtureCollections;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout> list4 = mysekaiCustomFixturePenlights;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout> list5 = mysekaiCustomFixtureHonors;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout> list6 = mysekaiCustomFixtureBondsHonors;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout> list7 = mysekaiGrowingPlants;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout> list8 = mysekaiCustomFixtureRecordJackets;
			
		 return default; }

		public int GetFixtureJointLayoutCount()
		{
			
		 return default; }

		public UserMysekaiSiteHousingLayoutData Clone()
		{
			return global::MessagePack.MessagePackSerializer.Deserialize<UserMysekaiSiteHousingLayoutData>(global::MessagePack.MessagePackSerializer.Serialize(this));
		}

		public void RenewMysekaiUniqueId()
		{
			foreach (UserMysekaiFixtureLayout mysekaiFixture in mysekaiFixtures)
			{
				
			}
			foreach (UserMysekaiCustomFixturePhotoLayout mysekaiCustomFixturePhoto in mysekaiCustomFixturePhotos)
			{
				
			}
			foreach (UserMysekaiCanvasLayout mysekaiCanvase in mysekaiCanvases)
			{
				
			}
			foreach (UserMysekaiCustomFixtureCollectionLayout mysekaiCustomFixtureCollection in mysekaiCustomFixtureCollections)
			{
				
			}
			foreach (UserMysekaiCustomFixturePenlightLayout mysekaiCustomFixturePenlight in mysekaiCustomFixturePenlights)
			{
				
			}
			foreach (UserMysekaiCustomFixtureHonorLayout mysekaiCustomFixtureHonor in mysekaiCustomFixtureHonors)
			{
				
			}
			foreach (UserMysekaiCustomFixtureBondsHonorLayout mysekaiCustomFixtureBondsHonor in mysekaiCustomFixtureBondsHonors)
			{
				
			}
			foreach (UserMysekaiCustomFixtureRecordJacketLayout mysekaiCustomFixtureRecordJacket in mysekaiCustomFixtureRecordJackets)
			{
				
			}
		}
	}
}
