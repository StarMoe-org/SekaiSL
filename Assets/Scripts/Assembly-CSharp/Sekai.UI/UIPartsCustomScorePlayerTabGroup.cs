using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsCustomScorePlayerTabGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCustomScorePlayerSelectorCell[] _selectorCells;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCustomScorePlayerSelectorCell _cellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _cellRoot;

		private global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData[] _tabDataList;

		public global::System.Action<int> OnSelectCell { get; set; }

		public int CurrentSelectedIndex { get; private set; }

		public void SetupReuseOrCreate(int defaultIndex, global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData[] tabDataArray)
		{
			object[] args;
			string formatMessage;
			if (global::CP.GameObjectUtility.IsNull(_cellRoot))
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "UIPartsTabGroup: cellRoot is null. Please set the cellRoot in the inspector.";
			}
			else
			{
				if (!global::CP.GameObjectUtility.IsNull(_cellPrefab))
				{
					_tabDataList = tabDataArray;
					global::Sekai.UIPartsCustomScorePlayerSelectorCell[] selectorCells = _selectorCells;
					int num = 0;
					long num2 = 0L;
					while (num < selectorCells.Length)
					{
						global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData[] tabDataList = _tabDataList;
						if (tabDataList == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::Sekai.UIPartsCustomScorePlayerSelectorCell uIPartsCustomScorePlayerSelectorCell = selectorCells[(nint)num2];
						int num3 = tabDataList.Length;
						uIPartsCustomScorePlayerSelectorCell.gameObject.SetActive(num < num3);
						selectorCells = _selectorCells;
						num2 = (uint)(num + 1);
						num++;
					}
					global::System.Collections.Generic.List<global::Sekai.UIPartsCustomScorePlayerSelectorCell> list = selectorCells.ToList();
					global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData[] tabDataList2 = _tabDataList;
					int num4 = list.Count + -1;
					while (num4 + 1 < tabDataList2.Length)
					{
						global::Sekai.UIPartsCustomScorePlayerSelectorCell uIPartsCustomScorePlayerSelectorCell2 = UnityEngine.Object.Instantiate(_cellPrefab, _cellRoot);
						uIPartsCustomScorePlayerSelectorCell2.gameObject.SetActive(value: true);
						list.Add(uIPartsCustomScorePlayerSelectorCell2);
						tabDataList2 = _tabDataList;
						num4++;
					}
					_selectorCells = list.ToArray();
					SetCellCallback();
					CurrentSelectedIndex = defaultIndex;
					SetupCell(defaultIndex);
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "UIPartsTabGroup: cellPrefab is null. Please set the cellPrefab in the inspector.";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private void SetCellCallback()
		{
			global::Sekai.UIPartsCustomScorePlayerSelectorCell[] selectorCells = _selectorCells;
			int num = 0;
			long num2 = 0L;
			while (num < selectorCells.Length)
			{
				int index = num;
				_selectorCells[(nint)num2].SetCallback((int _) =>
				{
					OnClickCell(index);
				});
				selectorCells = _selectorCells;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public void SetSelectedIndex(int selectIndex)
		{
			CurrentSelectedIndex = selectIndex;
			SetupCell(selectIndex);
		}

		private void SetupCell(int selectIndex)
		{
			if (_tabDataList.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData[] tabDataList = _tabDataList;
			int num = tabDataList.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData viewData = tabDataList[(nint)num2];
					viewData.Number = num3 + 1;
					viewData.IsSelected = num3 == selectIndex;
					int num4 = _selectorCells.Length;
					viewData.ShowsLine = num3 != selectIndex && num3 != num4 + -1;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			if (selectIndex >= 1)
			{
				tabDataList[selectIndex + -1].ShowsLine = false;
			}
			global::Sekai.UIPartsCustomScorePlayerSelectorCell[] selectorCells = _selectorCells;
			int num5 = 4;
			long num6 = 4L;
			while (true)
			{
				int num7 = selectorCells.Length;
				if (num5 + -4 >= num7)
				{
					return;
				}
				global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData[] tabDataList2 = _tabDataList;
				int num8 = tabDataList2.Length;
				if (num5 + -4 >= num8)
				{
					return;
				}
				if ((uint)(num5 + -4) >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num5 + -4) >= (uint)num8)
				{
					break;
				}
				selectorCells[(nint)(num6 + -4L)].Setup(tabDataList2[(nint)(num6 + -4L)]);
				selectorCells = _selectorCells;
				num5++;
				num6++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void OnClickCell(int selectIndex)
		{
			CurrentSelectedIndex = selectIndex;
			SetupCell(selectIndex);
			OnSelectCell?.Invoke(selectIndex);
		}
	}
}
