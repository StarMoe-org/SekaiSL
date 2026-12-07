using CP;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class LiveCostumeCharacterSelectCell : CharacterSelectCellBase
	{
		private static readonly global::UnityEngine.Vector2 COSTUME_ICON_SIZE = new global::UnityEngine.Vector2
		{
			x = 64f,
			y = 64f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform costumeThunbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform unitSelectRoot;

		private UnitType subUnit;

		public UnitType SubUnit => subUnit;

		public override void Setup(MasterGameCharacter master, int index)
		{
			base.index = index;
			SetupCharacterInfo(master);
			if (CostumeUtility.IsChangeableUnit(master))
			{
				costumeThunbnailRoot.gameObject.SetActive(value: false);
				unitSelectRoot.gameObject.SetActive(value: true);
			}
			else
			{
				UserCharacterCostume3D userCharacterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(targetUnit: master.UnitType, characterId: master.id);
				unitSelectRoot.gameObject.SetActive(value: false);
				costumeThunbnailRoot.gameObject.SetActive(value: true);
				UnitType unitType = master.UnitType;
				UnitType? unitType2 = null;
				unitType2 = unitType;
				global::Sekai.Utility.ResourceBoxUtility.CreateCostumeThumbnail(userCharacterCostume3D.bodyCostume3dId, costumeThunbnailRoot, thumbnailSize: COSTUME_ICON_SIZE, setting: new UserResourceFactory.ResourceSetting.Setting
				{
					CostumeModelUnit = unitType2
				});
				global::Sekai.Utility.ResourceBoxUtility.CreateCostumeThumbnail(userCharacterCostume3D.headCostume3dId, costumeThunbnailRoot, thumbnailSize: COSTUME_ICON_SIZE, setting: new UserResourceFactory.ResourceSetting.Setting
				{
					CostumeModelUnit = unitType2
				});
				global::Sekai.Utility.ResourceBoxUtility.CreateCostumeThumbnail(userCharacterCostume3D.hairCostume3dId, costumeThunbnailRoot, thumbnailSize: COSTUME_ICON_SIZE, setting: new UserResourceFactory.ResourceSetting.Setting
				{
					CostumeModelUnit = unitType2
				});
			}
			IsNew = false;
			canvasGroup.alpha = 0f;
		}

		public void SetupSubUnit(MasterGameCharacter master, UnitType unit, int index)
		{
			subUnit = unit;
			base.index = index;
			SetupCharacterInfo(master, unit, ImageSize.S);
			UserCharacterCostume3D userCharacterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterCostume3D(master.id, subUnit);
			unitSelectRoot.gameObject.SetActive(value: false);
			costumeThunbnailRoot.gameObject.SetActive(value: true);
			UnitType value = subUnit;
			UnitType? unitType = null;
			unitType = value;
			global::Sekai.Utility.ResourceBoxUtility.CreateCostumeThumbnail(userCharacterCostume3D.bodyCostume3dId, costumeThunbnailRoot, thumbnailSize: COSTUME_ICON_SIZE, setting: new UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			});
			global::Sekai.Utility.ResourceBoxUtility.CreateCostumeThumbnail(userCharacterCostume3D.headCostume3dId, costumeThunbnailRoot, thumbnailSize: COSTUME_ICON_SIZE, setting: new UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			});
			global::Sekai.Utility.ResourceBoxUtility.CreateCostumeThumbnail(userCharacterCostume3D.hairCostume3dId, costumeThunbnailRoot, thumbnailSize: COSTUME_ICON_SIZE, setting: new UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			});
			IsNew = false;
			canvasGroup.alpha = 1f;
		}
	}
}
