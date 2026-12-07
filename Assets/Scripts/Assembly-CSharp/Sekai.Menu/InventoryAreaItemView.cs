using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Menu
{
	public class InventoryAreaItemView : InventoryBaseView
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton confirmationButton;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> viewData;

		private global::System.Collections.Generic.List<global::Sekai.Menu.InventoryAreaItemCell.ViewData> cellData;

		private void Awake()
		{
			confirmationButton.RemoveAllAndAddListener(OnClickAreaItemDetailButton);
		}

		

		public override void Show()
		{
			viewData = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AreaItemEffectList;
			bool flag = viewData.IsNullOrEmpty();
			global::System.Collections.Generic.List<global::Sekai.Menu.InventoryAreaItemCell.ViewData> list;
			if (flag)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.Menu.InventoryAreaItemCell.ViewData>();
			}
			else
			{
				list = (from x in viewData
					group x by x.areaItemId).Select(CreateCellViewData).ToList();
				if (this is null || flag)
				{
					throw new global::System.NullReferenceException();
				}
			}
			cellData = list;
			SetCellData();
			nothing.gameObject.SetActive(flag);
		}

		private InventoryAreaItemCell.ViewData CreateCellViewData(global::System.Linq.IGrouping<int, global::Sekai.MasterAreaItemLevel> effectLevels)
		{
			global::Sekai.MasterAreaItemLevel masterAreaItemLevel = effectLevels.FirstOrDefault((global::Sekai.MasterAreaItemLevel x) => x.targetUnit != "multi_unit");
			global::Sekai.MasterAreaItemLevel masterAreaItemLevel2 = effectLevels.FirstOrDefault((global::Sekai.MasterAreaItemLevel x) => x.targetUnit == "multi_unit");
			InventoryAreaItemCell.ViewData viewData = new InventoryAreaItemCell.ViewData();
			viewData.BaseLevel = ((masterAreaItemLevel != null) ? masterAreaItemLevel : masterAreaItemLevel2);
			viewData.MultiUnitLevel = ((masterAreaItemLevel != null) ? masterAreaItemLevel2 : null);
			return viewData;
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
			global::System.Collections.Generic.List<global::Sekai.Menu.InventoryAreaItemCell.ViewData> list = cellData;
			base.listView.CreateViewItem(list.Count);
			ResetListViewContentPosition();
		}

		private async void OnClickAreaItemDetailButton()
		{
			global::Sekai.InventoryAreaItemEffectDialog dialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.InventoryAreaItemEffectDialog>(global::Sekai.DialogType.InventoryAreaItemEffectDialog, null);
			await dialog.Initialize(viewData);
			await dialog.Setup();
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			if (item is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(item is InventoryAreaItemCell))
			{
				throw new global::System.InvalidCastException();
			}
		}

		protected virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			InventoryAreaItemCell inventoryAreaItemCell = (InventoryAreaItemCell)item;
			inventoryAreaItemCell.Setup(cellData[inventoryAreaItemCell.CurrentIndex], OnClickAreaItemDetailCallback);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		private void OnClickAreaItemDetailCallback(int areaItemId)
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.InventoryItemDetailDialog>(global::Sekai.DialogType.InventoryItemDetailDialog, null, null).SetupAreaItem(areaItemId);
		}
	}
}
