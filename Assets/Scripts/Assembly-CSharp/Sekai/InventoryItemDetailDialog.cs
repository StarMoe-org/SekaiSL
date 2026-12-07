using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Menu;
using Sekai.Menu.Data;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class InventoryItemDetailDialog : Common2ButtonDialog
	{
		private const int USABLE_PADDING_BOTTOM = 150;

		private const float USABLE_SPACING = -30f;

		[global::UnityEngine.SerializeField]
		private UIPartsIcon icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh descriptionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject areaItemNameRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh areaItemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh areaItemLevelText;

		[global::UnityEngine.SerializeField]
		private DialogSetting _dialogSetting;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup _layoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _selectCost;

		private bool _isUsableItem;

		public int SelectedCost => _selectCost.SliderValue;

		protected override void OnCloseExternal()
		{
			base.OnCloseExternal();
			Close();
		}

		public void StreamingLiveItemSetup(global::Sekai.Menu.Data.InventoryItemDataBase.Setting data)
		{
			Setup(data);
		}

		public void Setup(global::Sekai.Menu.Data.InventoryItemDataBase.Setting data)
		{
			bool flag = data.CanUse;
			if (flag)
			{
				flag = data.IsRelease;
			}
			_isUsableItem = flag;
			bool isUsableItem = _isUsableItem;
			global::UnityEngine.Vector2 positionOffsetNameText = UIPartsIcon.IconSetting.InventoryItemSetting.PositionOffsetNameText;
			int fontSizeOffsetNameText = UIPartsIcon.IconSetting.InventoryItemSetting.FontSizeOffsetNameText;
			bool visibleMask = UIPartsIcon.IconSetting.InventoryItemSetting.VisibleMask;
			global::UnityEngine.Vector2 positionOffsetNameText2 = UIPartsIcon.IconSetting.InventoryItemSetting.PositionOffsetNameText;
			UIPartsIcon uIPartsIcon = icon;
			UserResource resource = data.Resource;
			if (uIPartsIcon is null)
			{
				throw new global::System.NullReferenceException();
			}
			uIPartsIcon.Setup(resource, new UIPartsIcon.IconSetting.Setting
			{
				VisibleInnerText = isUsableItem,
				PositionOffsetNameText = positionOffsetNameText2,
				FontSizeOffsetNameText = fontSizeOffsetNameText,
				VisibleMask = visibleMask
			});
			icon.SetQuantity(data.Amount);
			string value = data.ItemName.Replace(" ", "\u00a0").Replace("\n", string.Empty);
			itemNameText.gameObject.SetActive(value: true);
			itemNameText.SetText(value);
			areaItemNameRoot.SetActive(value: false);
			bool isRelease = data.IsRelease;
			descriptionText.SetText((!isRelease) ? data.Description : data.MaterialModel.FlavorText2);
			_layoutGroup.padding.bottom = (_isUsableItem ? 150 : 0);
			_layoutGroup.spacing = (_isUsableItem ? (-30f) : 0f);
			SetupUsableItem(_isUsableItem, data.Amount);
			SetupPositiveButton(data);
		}

		public void SetupAreaItem(int id)
		{
			MasterAreaItem masterAreaItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItem(id);
			UserResource userResource = new UserResource(masterAreaItem.id, global::Sekai.Constants.ResourceType.area_item, 1, 1);
			global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> list = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaItemEffectList.FindAll((MasterAreaItemLevel x) => x.areaItemId == id);
			if (list.Count != 0)
			{
				string value = AreaItemUtility.CombineAreaItemSentence(list);
				icon.Setup(userResource, UIPartsIcon.IconSetting.InventoryAreaItemSetting);
				descriptionText.SetText(value);
				MasterAreaItemLevel masterAreaItemLevel = list[0];
				global::Sekai.UI.CustomTextMesh customTextMesh = itemNameText;
				int level = masterAreaItemLevel.level;
				customTextMesh.gameObject.SetActive(value: false);
				areaItemNameRoot.SetActive(value: true);
				areaItemNameText.SetText(masterAreaItem.name);
				global::Sekai.UI.CustomTextMesh customTextMesh2 = areaItemLevelText;
				object[] array = new object[1];
				object obj = level;
				if (obj != null)
				{
					array[0] = obj;
					customTextMesh2.SetWordingText("FORMAT_LEVEL", array);
					SetupPositiveButton();
				}
				else
				{
					array[0] = obj;
					customTextMesh2.SetWordingText("FORMAT_LEVEL", array);
					SetupPositiveButton();
				}
			}
			else
			{
				object[] array2 = new object[1];
				object obj2 = id;
				if (obj2 != null)
				{
					array2[0] = obj2;
					global::CP.LogUtility.LogError("設置済みエリアアイテムの効果行がありません。 areaItemId.{0}", array2);
					Close();
				}
				else
				{
					array2[0] = obj2;
					global::CP.LogUtility.LogError("設置済みエリアアイテムの効果行がありません。 areaItemId.{0}", array2);
					Close();
				}
			}
		}

		private void SetupUsableItem(bool isUsableItem, int max)
		{
			if (isUsableItem)
			{
				_dialogSetting.SetSize(DialogSize.Large);
				negativeButtonLabelMesh.SetWordingText("WORD_CANCEL");
				_selectCost.SetActive(active: true);
				_selectCost.Setup(new global::Sekai.UI.UIPartsSelectCost.ViewData(0, 0, max, UpdateView));
				UpdateView(_selectCost.SliderValue);
			}
		}

		private void UpdateView(int slideValue)
		{
			positiveButton.enabled = slideValue > 0;
		}

		private void SetupPositiveButton(global::Sekai.Menu.Data.InventoryItemDataBase.Setting data = null)
		{
			global::Sekai.Menu.Data.InventoryItemDataBase.Setting setting = data;
			if (setting != null)
			{
				switch (setting.ResourceType)
				{
				case global::Sekai.Constants.ResourceType.virtual_live_pamphlet:
					positiveButton.gameObject.SetActive(value: true);
					positiveButtonLabelMesh.SetWordingText("WORD_LOOK_BUTTON");
					positiveButton.RemoveAllAndAddListener(() =>
					{
						MasterVirtualLivePamphlet masterVirtualLivePamphlet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLivePamphlet(data.Resource.resourceId);
						OpenInventoryPamphletDetail(AssetBundleNames.GetVirtualLivePamphletName(masterVirtualLivePamphlet.assetbundleName)).Forget();
					});
					break;
				default:
				{
					global::Sekai.UI.CustomButton customButton = positiveButton;
					bool isUsableItem = _isUsableItem;
					customButton.gameObject.SetActive(isUsableItem);
					break;
				}
				case global::Sekai.Constants.ResourceType.serial_code_item:
					positiveButton.gameObject.SetActive(value: true);
					positiveButtonLabelMesh.SetWordingText("WORD_CONFIRM_SERIAL_CODE");
					positiveButton.RemoveAllAndAddListener(() =>
					{
						global::Sekai.ApiData.UserSerialCodeItemProcessRequest userSerialCodeItemProcessRequest = new global::Sekai.ApiData.UserSerialCodeItemProcessRequest
						{
							serialCodeItemId = data.Resource.resourceId
						};
						APICoreParam aPICoreParam = APIExecutor.Instance.Execute(new global::Sekai.Api.PutUserSerialCodeItemApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userSerialCodeItemProcessRequest), OnFinishGetSerialCode, null, APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Stay);
					});
					break;
				case global::Sekai.Constants.ResourceType.virtual_live_transition_item:
					SetupVirtualLiveTransitionItem(setting);
					break;
				}
			}
			else
			{
				positiveButton.SetActive(isActive: false);
			}
		}

		private void OnFinishGetSerialCode(APICore<global::Sekai.ApiData.UserSerialCodeItemProcessRequest, global::Sekai.ApiData.UserSerialCodeItemProcessResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				string serialCode = (global::UnityEngine.GUIUtility.systemCopyBuffer = apiCore.Response.serialCode);
				
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OpenInventoryPamphletDetail(string assetBundleName)
		{
			ScreenManager.Instance.DisableTapScreen(this);
			global::Sekai.Menu.InventoryPamphletDetailDialog dialog = ScreenManager.Instance.InstantiateDialog<global::Sekai.Menu.InventoryPamphletDetailDialog>(DialogType.InventoryPamphletDetailDialog, DisplayLayerType.Layer_Dialog);
			bool finishedDownload = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(assetBundleName, showDLIndicator: true, (AssetManager.BundleElement bundleElement) =>
			{
				finishedDownload = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => finishedDownload);
			await dialog.Initialize(assetBundleName);
			dialog.OnOpen += () =>
			{
				ScreenManager.Instance.EnableTapScreen(this);
			};
			dialog.Open();
		}

		private void SetupVirtualLiveTransitionItem(global::Sekai.Menu.Data.InventoryItemDataBase.Setting setting)
		{
			positiveButton.gameObject.SetActive(value: true);
			positiveButtonLabelMesh.SetWordingText("WORD_LOOK_BUTTON");
			positiveButton.RemoveAllAndAddListener(() =>
			{
				this.TransitionVirtualLive(setting);
			});
		}

		private void TransitionVirtualLive(global::Sekai.Menu.Data.InventoryItemDataBase.Setting setting)
		{
			global::Sekai.ApiData.MasterVirtualLiveTransitionItem masterVirtualLiveTransitionItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLiveTransitionItem(setting.Resource.resourceId);
			if (masterVirtualLiveTransitionItem != null)
			{
				MasterVirtualLive masterVirtualLive = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterVirtualLive(masterVirtualLiveTransitionItem.virtualLiveId);
				if (masterVirtualLive != null)
				{
					
				}
			}
		}
	}
}
