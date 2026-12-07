using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicSelectUnitTabList : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectUnitTab> itemCacheTable;

		private CategoryTabType[] dataList;

		private CategoryTabType selectedTabType;

		public global::System.Action<global::Sekai.CategoryTabType> OnSelectCategory { get; set; }

		public void Initialize(CategoryTabType[] tabTypes, CategoryTabType selectTabType)
		{
			dataList = tabTypes;
			selectedTabType = selectTabType;
			itemCacheTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectUnitTab>();
			listView.OnCreateCell = OnCreateCell;
			listView.CreateViewItem(tabTypes.Length);
			int num = global::System.Array.FindIndex(tabTypes, (CategoryTabType x) => selectedTabType == x);
			global::UnityEngine.Vector2 contentPosition = listView.GetContentPosition((num != -1) ? num : 0);
			listView.SetContentPosition(contentPosition, snapSkip: true);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int dataIndex)
		{
			if (!itemCacheTable.ContainsKey(dataIndex))
			{
				itemCacheTable.Add(dataIndex, item.GetComponent<MusicSelectUnitTab>());
			}
			itemCacheTable[dataIndex].Setup(dataList[dataIndex], OnClickTab);
			MusicSelectUnitTab musicSelectUnitTab = itemCacheTable[dataIndex];
			CategoryTabType[] array = dataList;
			int num = array.Length;
			musicSelectUnitTab.SwitchActive((MusicSelectUnitTab.Status)(((array[dataIndex] == selectedTabType) ? 1 : 0) & 1));
		}

		private void OnClickTab(CategoryTabType tabType)
		{
			global::System.Action<global::Sekai.CategoryTabType> action = OnSelectCategory;
			selectedTabType = tabType;
			action?.Invoke(tabType);
			foreach (MusicSelectUnitTab value in itemCacheTable.Values)
			{
				value.SwitchActive((MusicSelectUnitTab.Status)(((value.CategoryTabType == tabType) ? 1 : 0) & 1));
			}
		}

		public void UpdateTabText(CategoryTabType tabType, string text)
		{
			foreach (MusicSelectUnitTab value in itemCacheTable.Values)
			{
				if (value.CategoryTabType == tabType)
				{
					value.UpdateText(text);
				}
			}
		}

		public string GetTabText(CategoryTabType tabType)
		{
			foreach (MusicSelectUnitTab value in itemCacheTable.Values)
			{
				if (value.CategoryTabType != tabType)
				{
					continue;
				}
				return value.GetText();
			}
			return string.Empty;
		}

		public void Clear()
		{
			dataList = null;
			selectedTabType = CategoryTabType.ALL;
		}
	}
}
