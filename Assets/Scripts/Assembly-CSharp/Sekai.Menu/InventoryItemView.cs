using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Menu.Data;
using Sekai.UI;

namespace Sekai.Menu
{
	public class InventoryItemView : InventoryBaseView
	{
		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> viewData;

		private global::Sekai.Menu.Data.InventoryItemData inventoryItemData;

		private global::Sekai.Menu.Data.InventoryItemDataBase.Setting _currentItem;

		public override void Show()
		{
			CreateData();
			bool active = viewData.IsNullOrEmpty();
			SetCellData();
			nothing.gameObject.SetActive(active);
		}

		

		private void CreateData()
		{
			inventoryItemData = new global::Sekai.Menu.Data.InventoryItemData();
			viewData = inventoryItemData.Create();
		}

		private void SetCellData()
		{
			base.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = base.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> list = viewData;
			base.listView.CreateViewItem(list.Count);
			ResetListViewContentPosition();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteAPI(int materialExchangeId, int costGroupId)
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
			
			global::Sekai.InventoryItemDetailDialog inventoryItemDetailDialog = _inventoryItemDetailDialog;
			await _materialExchangeDataService.Exchange(materialExchangeId, costGroupId, inventoryItemDetailDialog.SelectedCost, OnExchangeAPIFinish);
			_inventoryItemDetailDialog = null;
			await ReceivedProcess();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ReceivedProcess()
		{
			if (_materialExchangeDataService.IsSuccess)
			{
				int characterId = _beforeCharacter.characterId;
				global::Sekai.UserCharacter afterCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.characters.FirstOrDefault((global::Sekai.UserCharacter character) => character.characterId == characterId);
				global::Sekai.UserCharacter beforeCharacter = _beforeCharacter;
				global::Sekai.UserCharacter userCharacter = afterCharacter;
				if (beforeCharacter.totalExp < userCharacter.totalExp)
				{
					await global::Sekai.CharacterRankExpRewardDialog.ShowCharacterRankExpRewardDialog(characterId, beforeCharacter, userCharacter);
				}
				await global::Sekai.DialogUtility.CheckRankUp(characterId, _beforeCharacter.characterRank, afterCharacter.characterRank);
				await global::Sekai.DialogUtility.ShowRewardDialogs(characterId, _beforeCharacter.characterRank, afterCharacter.characterRank, _prevStatusMissions);
				_prevStatusMissions = null;
			}
		}

		private void RefreshList()
		{
			CreateData();
			base.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = base.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> list = viewData;
			base.listView.CreateViewItem(list.Count);
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			if (item is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(item is InventoryCell))
			{
				throw new global::System.InvalidCastException();
			}
			InventoryCell inventoryCell = item as InventoryCell;
		}

		protected virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			InventoryCell inventoryCell = (InventoryCell)item;
			inventoryCell.Setup(viewData[inventoryCell.CurrentIndex], OnClickItemDetailCallback);
		}

		private void OnClickItemDetailCallback(global::Sekai.Menu.Data.InventoryItemDataBase.Setting data)
		{
			_inventoryItemDetailDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.InventoryItemDetailDialog>(global::Sekai.DialogType.InventoryItemDetailDialog, OnClickUseItem, null);
			_inventoryItemDetailDialog.Setup(data);
			_currentItem = data;
		}

		private async void OnClickUseItem()
		{
			global::Sekai.ApiData.MasterMaterialExchange masterMaterialExchange = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterialExchange(_currentItem.Resource.resourceId);
			if (masterMaterialExchange != null)
			{
				global::Sekai.MasterResourceBox box = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("material_exchange", masterMaterialExchange.resourceBoxId);
				global::Sekai.MasterResourceBox masterResourceBox = box;
				if (masterResourceBox != null && masterResourceBox.IsExistDetails() && box.details[0].ResourceType == global::Sekai.Constants.ResourceType.character_rank_exp)
				{
					_beforeCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.characters.FirstOrDefault((global::Sekai.UserCharacter character) =>
					{
						if (character == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::Sekai.ResourceBoxDetail resourceBoxDetail = box.details[0];
						return character.characterId == resourceBoxDetail.resourceId;
					});
					await ExecuteAPI(masterMaterialExchange.id, masterMaterialExchange.costs[0].costGroupId);
				}
				else
				{
					global::CP.LogUtility.LogError($"ResourceBox is null or not exist details. > id : {masterMaterialExchange.resourceBoxId}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"MaterialExchange is null. > id : {_currentItem.Resource.resourceId}");
			}
		}

		private void OnExchangeAPIFinish()
		{
			RefreshList();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
		}
	}
}
