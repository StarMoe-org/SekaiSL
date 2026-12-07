using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Menu
{
	public class InventoryContent : global::UnityEngine.MonoBehaviour
	{
		internal class TabCellData
		{
			public PageType PageType { get; }

			public global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData TextViewData { get; }

			public TabCellData(PageType pageType, string text)
			{
				PageType = pageType;
				TextViewData = new global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData(text);
			}
		}

		public enum PageType
		{
			Item,
			AreaItem,
			ImportantItem
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsLeftTabList tabList;

		[global::UnityEngine.SerializeField]
		private InventoryItemView itemView;

		[global::UnityEngine.SerializeField]
		private InventoryAreaItemView areaItemView;

		[global::UnityEngine.SerializeField]
		private InventoryStreamingLiveItemView streamingLiveItemView;

		private PageType currentPage;

		private TabCellData[] tabCellDataList;

		private TabCellData selectTabCellData;

		private InventoryBaseView baseView;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.Menu.InventoryContent.PageType, global::Sekai.Menu.InventoryBaseView> inventories = new global::System.Collections.Generic.Dictionary<global::Sekai.Menu.InventoryContent.PageType, global::Sekai.Menu.InventoryBaseView>();

		public PageType CurrentPage => currentPage;

		public async global::Cysharp.Threading.Tasks.UniTask Initialize()
		{
			currentPage = PageType.Item;
			InitializeViews();
			InitializeTab();
			SelectedViews(currentPage);
			baseView.Show();
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public void SelectPage(PageType pageType)
		{
			TabCellData[] array = tabCellDataList;
			currentPage = pageType;
			selectTabCellData = array[(int)pageType];
			RefreshTabList();
			SelectPageView(currentPage);
		}

		

		private void Execute()
		{
			baseView.Show();
		}

		private void InitializeViews()
		{
			inventories.Clear();
			inventories.Add(PageType.Item, itemView);
			inventories.Add(PageType.AreaItem, areaItemView);
			inventories.Add(PageType.ImportantItem, streamingLiveItemView);
		}

		private void InitializeTab()
		{
			TabCellData[] array = tabCellDataList;
			if (array == null)
			{
				TabCellData[] array2 = new TabCellData[3]
				{
					new TabCellData(PageType.Item, global::Sekai.WordingManager.Get("WORD_ITEM")),
					new TabCellData(PageType.AreaItem, global::Sekai.WordingManager.Get("WORD_AREA_ITEM_NL")),
					null
				};
				TabCellData tabCellData = new TabCellData(PageType.ImportantItem, global::Sekai.WordingManager.Get("WORD_IMPORTANT_ITEM"));
				if (tabCellData != null)
				{
					array2[2] = tabCellData;
					tabCellDataList = array2;
					array = tabCellDataList;
				}
				else
				{
					array2[2] = tabCellData;
					tabCellDataList = array2;
					array = tabCellDataList;
				}
			}
			selectTabCellData = array[(int)currentPage];
			tabList.OnSelectCell = OnSelectCellTabList;
			RefreshTabList();
		}

		private void RefreshTabList()
		{
			tabList.Initialize(tabCellDataList.Select((TabCellData x) => x.TextViewData).ToArray(), selectTabCellData.TextViewData);
		}

		private void SelectedViews(PageType page)
		{
			baseView = inventories[page];
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Menu.InventoryContent.PageType, global::Sekai.Menu.InventoryBaseView> inventory in inventories)
			{
				inventory.Value.gameObject.SetActive(inventory.Key == page);
			}
		}

		private void SelectPageView(PageType pageType)
		{
			SelectedViews(pageType);
			baseView.Show();
		}

		private void OnSelectCellTabList(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data)
		{
			global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData textData;
			if (data != null)
			{
				if (!(data is global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData))
				{
					throw new global::System.InvalidCastException();
				}
				textData = data as global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData;
			}
			else
			{
				textData = null;
			}
			global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData textViewData = data as global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData;
			selectTabCellData = tabCellDataList.FirstOrDefault((TabCellData x) => x.TextViewData == textData);
			PageType pageType = selectTabCellData.PageType;
			if (pageType != currentPage)
			{
				currentPage = pageType;
				SelectPageView(pageType);
			}
		}
	}
}
