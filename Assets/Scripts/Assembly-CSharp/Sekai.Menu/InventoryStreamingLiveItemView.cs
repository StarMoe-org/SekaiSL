using System;
using System.Collections.Generic;
using CP;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Menu.Data;
using Sekai.UI;

namespace Sekai.Menu
{
	public class InventoryStreamingLiveItemView : InventoryBaseView
	{
		private global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> viewData;

		private global::Sekai.Menu.Data.InventoryStreamingLiveItemData inventoryStreamingLiveItemData;

		

		public override void Show()
		{
			CreateData();
			bool active = viewData.IsNullOrEmpty();
			SetupCellData();
			nothing.gameObject.SetActive(active);
		}

		

		private void CreateData()
		{
			inventoryStreamingLiveItemData = new global::Sekai.Menu.Data.InventoryStreamingLiveItemData();
			viewData = inventoryStreamingLiveItemData.Create();
		}

		private void SetupCellData()
		{
			listView.OnInstantiate = OnInstantiate;
			listView.OnCreateCell = OnCreateCell;
			global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> list = viewData;
			listView.CreateViewItem(list.Count);
			ResetListViewContentPosition();
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			if (item is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(item is InventoryImportantItemCell))
			{
				throw new global::System.InvalidCastException();
			}
			InventoryImportantItemCell inventoryImportantItemCell = item as InventoryImportantItemCell;
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			global::Sekai.Menu.Data.InventoryItemDataBase.Setting data = viewData[listIndex];
			global::System.Action<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> onClickAction = OnClickItemDetailCallback;
			((InventoryImportantItemCell)item).Setup(data, onClickAction);
		}

		private void OnClickItemDetailCallback(global::Sekai.Menu.Data.InventoryItemDataBase.Setting data)
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.InventoryItemDetailDialog>(global::Sekai.DialogType.InventoryItemDetailDialog, null, null).StreamingLiveItemSetup(data);
		}
	}
}
