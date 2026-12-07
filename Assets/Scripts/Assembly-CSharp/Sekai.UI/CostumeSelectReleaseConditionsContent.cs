using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class CostumeSelectReleaseConditionsContent : global::UnityEngine.MonoBehaviour, ICostumeSelectInfoViewContent
	{
		public enum ViewType
		{
			Default,
			Warning
		}

		public class ViewData : ICostumeSelectInfoViewContentData
		{
			public ViewType Type;

			public global::Sekai.UserResource UserResource;

			public global::Sekai.CostumeSelectCell.ViewData cellData;

			public global::Sekai.UnitType SelectUnitType;

			private global::Sekai.MasterReleaseCondition masterReleaseCondition;

			public string CostumeName => global::Sekai.Utility.ResourceBoxUtility.GetResourceName(UserResource);

			public bool ShowsTransitionButton
			{
				get
				{
					global::Sekai.MasterReleaseCondition masterReleaseCondition = this.masterReleaseCondition;
					if (masterReleaseCondition != null)
					{
						if (masterReleaseCondition.ReleaseConditionType != global::Sekai.ReleaseConditionType.shop)
						{
							return cellData.DefautCostumeStatus.Status == global::Sekai.CostumeStatus.sale;
						}
						return true;
					}
					return cellData.DefautCostumeStatus.Status == global::Sekai.CostumeStatus.sale;
				}
			}

			public string Conditions
			{
				get
				{
					masterReleaseCondition = null;
					ViewType type = Type;
					string empty = string.Empty;
					switch (type)
					{
					case ViewType.Default:
					{
						global::Sekai.CostumeSelectCell.ViewData viewData = cellData;
						return global::Sekai.CostumeUtility.GetReleaseConditionText(targetCostume: viewData.DefautCostume, status: viewData.DefautCostumeStatus, retMasterReleaseCondition: ref masterReleaseCondition);
					}
					case ViewType.Warning:
					{
						global::Sekai.MasterCardCostume3D masterCardCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardCostume3DList().FirstOrDefault((global::Sekai.MasterCardCostume3D x) =>
						{
							global::Sekai.MasterCostume3DDataModel defautCostume = cellData.DefautCostume;
							return x.costume3dId == defautCostume.Id;
						});
						if (masterCardCostume3D == null)
						{
							break;
						}
						global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(masterCardCostume3D.cardId);
						return string.Format(global::Sekai.WordingManager.Get("MSG_ACCESSORY_DEFAULT_HAIR"), masterCard.prefix, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId).FullName);
					}
					}
					return empty;
				}
			}
		}

		public class ShopViewData : ICostumeSelectInfoViewContentData
		{
			private readonly global::System.Collections.Generic.List<global::Sekai.UserResource> userResources = new global::System.Collections.Generic.List<global::Sekai.UserResource>();

			public global::Sekai.MasterCostume3DShopItem CostumeShopItem { get; set; }

			public string Name => CostumeShopItem.name;

			public string Sentence => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(CostumeShopItem.releaseConditionId).sentence;

			public global::Sekai.UserResource[] UserResources
			{
				get
				{
					bool flag = userResources.IsNullOrEmpty();
					global::System.Collections.Generic.List<global::Sekai.UserResource> list = userResources;
					if (flag)
					{
						int count = list.Count;
						list.Clear();
						int bodyCostume3dId = CostumeShopItem.bodyCostume3dId;
						if (bodyCostume3dId >= 1 && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(bodyCostume3dId) != null)
						{
							userResources.Add(new global::Sekai.UserResource(bodyCostume3dId, "costume_3d", 1, 1));
						}
						int headCostume3dId = CostumeShopItem.headCostume3dId;
						if (headCostume3dId >= 1)
						{
							if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(headCostume3dId) == null)
							{
								list = userResources;
							}
							else
							{
								userResources.Add(new global::Sekai.UserResource(headCostume3dId, "costume_3d", 1, 1));
								list = userResources;
							}
						}
						else
						{
							list = userResources;
						}
					}
					return list.ToArray();
				}
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform[] thumbnailRoots;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh conditionsText;

		[global::UnityEngine.SerializeField]
		private CustomButton transitionButton;

		private void Awake()
		{
			transitionButton.onClick.RemoveAllListeners();
			transitionButton.onClick.AddListener(Transition);
		}

		public void Setup(ViewData viewData)
		{
			global::Sekai.UnitType selectUnitType = viewData.SelectUnitType;
			global::Sekai.UnitType? unitType = null;
			unitType = selectUnitType;
			SetThumbnail(new global::Sekai.UserResource[1] { viewData.UserResource }, new global::Sekai.UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			});
			SetName(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(viewData.UserResource));
			SetConditions(viewData.Conditions);
			bool showsTransitionButton = viewData.ShowsTransitionButton;
			transitionButton.SetActive(showsTransitionButton);
		}

		public void Setup(ShopViewData viewData)
		{
			SetThumbnail(viewData.UserResources.ToArray());
			SetName(viewData.CostumeShopItem.name);
			SetConditions(viewData.Sentence);
			transitionButton.SetActive(isActive: false);
		}

		private void SetThumbnail(global::Sekai.UserResource[] userResources, global::Sekai.UserResourceFactory.ResourceSetting.Setting setting = default(global::Sekai.UserResourceFactory.ResourceSetting.Setting))
		{
			thumbnailRoots.ForEach((global::UnityEngine.Transform x, int i) =>
			{
				x.gameObject.SetActive(value: false);
			});
			int num = userResources.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Transform[] array = thumbnailRoots;
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResources[(nint)num3], array[(nint)num3], global::Sekai.UIPartsThumbnail.Size.Manual, setting).Stretch();
				thumbnailRoots[(nint)num3].gameObject.SetActive(value: true);
				num = userResources.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetName(string name)
		{
			nameText.SetText(name);
		}

		private void SetupButton(bool active)
		{
			transitionButton.SetActive(active);
		}

		private void SetConditions(string conditions)
		{
			conditionsText.SetText(conditions);
		}

		private void Transition()
		{
			global::Sekai.Utility.ScreenUtility.ToCostumeShop();
		}
	}
}
