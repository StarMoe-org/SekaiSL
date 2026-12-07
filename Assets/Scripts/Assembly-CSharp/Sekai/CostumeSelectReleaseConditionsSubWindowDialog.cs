using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class CostumeSelectReleaseConditionsSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _name;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _conditions;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _costumeSopButton;

		private MasterReleaseCondition _masterReleaseCondition;

		private CostumeSelectCell.ViewData _viewData;

		public void Setup(UserResource userResource, CostumeSelectCell.ViewData viewData, UnitType selectUnitType)
		{
			_viewData = viewData;
			_masterReleaseCondition = null;
			string resourceName = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource);
			string text = CostumeUtility.GetReleaseConditionText(targetCostume: viewData.DefautCostume, status: viewData.DefautCostumeStatus, retMasterReleaseCondition: ref _masterReleaseCondition);
			UserResourceFactory.ResourceSetting.Setting resourceSetting;
			if (selectUnitType != UnitType.none)
			{
				UnitType? unitType = null;
				unitType = selectUnitType;
				resourceSetting = new UserResourceFactory.ResourceSetting.Setting
				{
					CostumeModelUnit = unitType
				};
			}
			else
			{
				resourceSetting = default;
			}
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, _thumbnailRoot, UIPartsThumbnail.Size.L, resourceSetting);
			_name.text = resourceName;
			_conditions.text = text;
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_conditions.rectTransform);
			SetupButton();
		}

		public void SetupHairWarning(UserResource userResource, CostumeSelectCell.ViewData viewData, UnitType selectUnitType)
		{
			_viewData = viewData;
			_masterReleaseCondition = null;
			string resourceName = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource);
			UserResourceFactory.ResourceSetting.Setting resourceSetting;
			if (selectUnitType != UnitType.none)
			{
				UnitType? unitType = null;
				unitType = selectUnitType;
				resourceSetting = new UserResourceFactory.ResourceSetting.Setting
				{
					CostumeModelUnit = unitType
				};
			}
			else
			{
				resourceSetting = default;
			}
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, _thumbnailRoot, UIPartsThumbnail.Size.L, resourceSetting);
			_name.text = resourceName;
			MasterCardCostume3D masterCardCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardCostume3DList().FirstOrDefault((MasterCardCostume3D x) =>
			{
				MasterCostume3DDataModel defautCostume = viewData.DefautCostume;
				return x.costume3dId == defautCostume.Id;
			});
			if (masterCardCostume3D != null)
			{
				MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(masterCardCostume3D.cardId);
				MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
				_conditions.text = string.Format(WordingManager.Get("MSG_ACCESSORY_DEFAULT_HAIR"), masterCard.prefix, masterGameCharacter.FullName);
			}
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_conditions.rectTransform);
			SetupButton();
		}

		private void SetupButton()
		{
			global::Sekai.UI.CustomButton costumeSopButton = _costumeSopButton;
			MasterReleaseCondition masterReleaseCondition = _masterReleaseCondition;
			costumeSopButton.SetActive(!((masterReleaseCondition == null) ? (_viewData.DefautCostumeStatus.Status != CostumeStatus.sale) : (masterReleaseCondition.ReleaseConditionType != ReleaseConditionType.shop)));
			_costumeSopButton.RemoveAllAndAddListener(OnClickGoShopButton);
		}

		protected void OnClickGoShopButton()
		{
			MasterReleaseCondition masterReleaseCondition = _masterReleaseCondition;
			if (masterReleaseCondition != null && masterReleaseCondition.ReleaseConditionType == ReleaseConditionType.shop)
			{
				TransitionCostumeShop();
				return;
			}
			if (_viewData.DefautCostumeStatus.Status == CostumeStatus.sale)
			{
				TransitionCostumeShop();
			}
			Close();
		}

		private void TransitionCostumeShop()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
			if (masterShopMap != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>.ValueCollection values = masterShopMap.Values;
				if (values == null)
				{
					global::CP.LogUtility.LogError("shop is not found.");
					return;
				}
				MasterShop masterShop = values.FirstOrDefault((MasterShop x) => x.shopType == "live_costume");
				if (masterShop == null)
				{
					global::CP.LogUtility.LogError("shop is not found.");
				}
				else
				{
					ScreenManager.Instance.ChangeUIScreen(MenuScreenType.Home);
					
				}
			}
			else
			{
				global::CP.LogUtility.LogError("shop is not found.");
			}
		}
	}
}
