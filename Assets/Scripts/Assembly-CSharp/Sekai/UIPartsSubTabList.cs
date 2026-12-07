using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsSubTabList : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		private UIPartsTabListCellBase.ViewData[] cellDataList;

		private UIPartsTabListCellBase.ViewData selectCellData;

		private global::UnityEngine.RectOffset defaultPadding;

		public global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> OnSelectCell;

		public global::System.Action<global::Sekai.UIPartsTabListCellBase, int> OnSetupCell;

		public global::Sekai.UI.ListView ListView
		{
			get
			{
				return listView;
			}
			set
			{
				listView = value;
			}
		}

		private void Awake()
		{
			defaultPadding = new global::UnityEngine.RectOffset();
			global::UnityEngine.RectOffset padding = listView.Padding;
			defaultPadding.top = padding.top;
			global::UnityEngine.RectOffset padding2 = listView.Padding;
			defaultPadding.left = padding2.left;
			global::UnityEngine.RectOffset padding3 = listView.Padding;
			defaultPadding.right = padding3.right;
			global::UnityEngine.RectOffset padding4 = listView.Padding;
			defaultPadding.bottom = padding4.bottom;
		}

		public void DefaultPadding()
		{
			global::Sekai.UI.ListView listView = this.listView;
			global::UnityEngine.RectOffset rectOffset = defaultPadding;
			listView.Padding.top = rectOffset.top;
			global::Sekai.UI.ListView listView2 = this.listView;
			global::UnityEngine.RectOffset rectOffset2 = defaultPadding;
			listView2.Padding.left = rectOffset2.left;
			global::Sekai.UI.ListView listView3 = this.listView;
			global::UnityEngine.RectOffset rectOffset3 = defaultPadding;
			listView3.Padding.right = rectOffset3.right;
			global::Sekai.UI.ListView listView4 = this.listView;
			global::UnityEngine.RectOffset rectOffset4 = defaultPadding;
			listView4.Padding.bottom = rectOffset4.bottom;
		}

		public void Initialize(UIPartsTabListCellBase.ViewData[] data, UIPartsTabListCellBase.ViewData parentCellData)
		{
			cellDataList = data;
			selectCellData = parentCellData;
			listView.OnInstantiate = null;
			listView.OnCreateCell = OnCreateCell;
			UIPartsTabListCellBase.ViewData[] array = cellDataList;
			listView.CreateViewItem(array.Length);
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			UIPartsTabListCellBase uIPartsTabListCellBase = (UIPartsTabListCellBase)item;
			uIPartsTabListCellBase.Setup(cellDataList[uIPartsTabListCellBase.CurrentIndex], OnSelect);
			OnUpdateSelectedDisplay(uIPartsTabListCellBase, listIndex);
			global::CP.SystemUtility.SafeCallback(OnSetupCell, uIPartsTabListCellBase, listIndex);
		}

		public void OnExcuteAllCell(global::System.Action<global::Sekai.UI.ListViewItem, int> onExcuteAllCell)
		{
			listView.OnExcuteAllCell(onExcuteAllCell);
		}

		public void OnSelect(UIPartsTabListCellBase.ViewData data)
		{
			selectCellData = data;
			listView.OnExcuteAllCell(OnUpdateSelectedDisplay);
			global::CP.SystemUtility.SafeCallback(OnSelectCell, data);
		}

		private void OnUpdateSelectedDisplay(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			UIPartsTabListCellBase uIPartsTabListCellBase = (UIPartsTabListCellBase)item;
			if (cellDataList[uIPartsTabListCellBase.CurrentIndex] != selectCellData)
			{
				uIPartsTabListCellBase.ChangeNotSelectedDisplay();
			}
			else
			{
				uIPartsTabListCellBase.ChangeSelectDisplay();
			}
		}

		public void UpdateAllTabCell()
		{
			listView.OnExcuteAllCell(OnUpdateSelectedDisplay);
		}

		public void SetupMiddleAlign(int cellCount)
		{
			global::UnityEngine.RectOffset padding = listView.Padding;
			float y = ScreenManager.Instance.ContentSize.y;
			int top;
			if ((y + (float)cellCount * -112f) * 0.5f == float.PositiveInfinity)
			{
				top = int.MinValue;
			}
			else
			{
				float num = (y + (float)cellCount * -112f) * 0.5f;
				top = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			padding.top = top;
		}
	}
}
