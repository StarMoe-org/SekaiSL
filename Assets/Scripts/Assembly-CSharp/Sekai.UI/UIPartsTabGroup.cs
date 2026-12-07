using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsTabGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSelectorCell[] selectorCells;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSelectorCell cellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform cellRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject coverObj;

		private global::Sekai.UIPartsSelectorCell.ViewData[] tabDataList;

		public global::System.Action<int> OnSelectCell { get; set; }

		public int CurrentSelectedIndex { get; private set; }

		public global::Sekai.UIPartsSelectorCell CurrentCell => selectorCells[CurrentSelectedIndex];

		public global::Sekai.UIPartsSelectorCell[] SelectorCells => selectorCells;

		public void ShowCover(bool isShow)
		{
			coverObj.SetActive(isShow);
		}

		public void Setup(int defaultIndex)
		{
			SetCellViewData();
			SetCellCallback();
			CurrentSelectedIndex = defaultIndex;
			SetupCell(defaultIndex);
		}

		public void Setup(int defaultIndex, global::Sekai.UIPartsSelectorCell.ViewData[] tabDataList)
		{
			this.tabDataList = tabDataList;
			SetCellCallback();
			CurrentSelectedIndex = defaultIndex;
			SetupCell(defaultIndex);
		}

		public void Setup(global::Sekai.UIPartsSelectorCell.ViewData[] tabDataList, global::Sekai.UIPartsSelectorCell[] selectorCells)
		{
			this.selectorCells = selectorCells;
			this.tabDataList = tabDataList;
			SetCellCallback();
			SetupCell(CurrentSelectedIndex);
		}

		public void SetupReuseOrCreate(int defaultIndex, global::Sekai.UIPartsSelectorCell.ViewData[] tabDataArray)
		{
			object[] args;
			string formatMessage;
			if (global::CP.GameObjectUtility.IsNull(cellRoot))
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "UIPartsTabGroup: cellRoot is null. Please set the cellRoot in the inspector.";
			}
			else
			{
				if (!global::CP.GameObjectUtility.IsNull(cellPrefab))
				{
					tabDataList = tabDataArray;
					global::Sekai.UIPartsSelectorCell[] array = selectorCells;
					int num = 0;
					long num2 = 0L;
					while (num < array.Length)
					{
						global::Sekai.UIPartsSelectorCell.ViewData[] array2 = tabDataList;
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::Sekai.UIPartsSelectorCell uIPartsSelectorCell = array[(nint)num2];
						int num3 = array2.Length;
						uIPartsSelectorCell.gameObject.SetActive(num < num3);
						array = selectorCells;
						num2 = (uint)(num + 1);
						num++;
					}
					global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> list = array.ToList();
					global::Sekai.UIPartsSelectorCell.ViewData[] array3 = tabDataList;
					int num4 = list.Count + -1;
					while (num4 + 1 < array3.Length)
					{
						global::Sekai.UIPartsSelectorCell uIPartsSelectorCell2 = UnityEngine.Object.Instantiate(cellPrefab, cellRoot);
						uIPartsSelectorCell2.gameObject.SetActive(value: true);
						list.Add(uIPartsSelectorCell2);
						array3 = tabDataList;
						num4++;
					}
					selectorCells = list.ToArray();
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

		private void SetCellViewData()
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell.ViewData> list = new global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell.ViewData>();
			global::Sekai.UIPartsSelectorCell[] array = selectorCells;
			for (int num = 0; num < array.Length; num++)
			{
				list.Add(new global::Sekai.UIPartsSelectorCell.ViewData(num));
				array = selectorCells;
			}
			tabDataList = list.ToArray();
		}

		private void SetCellCallback()
		{
			global::Sekai.UIPartsSelectorCell[] array = selectorCells;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				int index = num;
				selectorCells[(nint)num2].SetCallback((int _) =>
				{
					OnClickCell(index);
				});
				array = selectorCells;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public void SetClickSe(string seName)
		{
			global::Sekai.UIPartsSelectorCell[] array = selectorCells;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].GetComponent<CustomButton>().ChangeOtherSE(seName);
				array = selectorCells;
				num++;
				num2++;
			}
		}

		public void SetSelectedIndex(int selectIndex)
		{
			CurrentSelectedIndex = selectIndex;
			SetupCell(selectIndex);
		}

		public void SetSelectedIndexWithoutCallback(int selectIndex)
		{
			CurrentSelectedIndex = selectIndex;
		}

		private void SetupCell(int selectIndex)
		{
			if (tabDataList.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.UIPartsSelectorCell.ViewData[] array = tabDataList;
			int num = array.Length;
			global::Sekai.UIPartsSelectorCell[] array2;
			long num4;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::Sekai.UIPartsSelectorCell.ViewData viewData = array[(nint)num2];
					viewData.Number = num3 + 1;
					viewData.IsSelected = num3 == selectIndex;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				ApplyLineVisibility(selectIndex);
				array2 = selectorCells;
				num4 = 4L;
			}
			else
			{
				ApplyLineVisibility(selectIndex);
				array2 = selectorCells;
				num4 = 4L;
			}
			while (num4 + -4L < array2.Length)
			{
				global::Sekai.UIPartsSelectorCell.ViewData[] array3 = tabDataList;
				if (num4 + -4L >= array3.Length)
				{
					break;
				}
				global::Sekai.UIPartsSelectorCell uIPartsSelectorCell = array2[(nint)(num4 + -4L)];
				global::Sekai.UIPartsImageSelectorCell uIPartsImageSelectorCell = ((uIPartsSelectorCell is null || !(uIPartsSelectorCell is global::Sekai.UIPartsImageSelectorCell)) ? null : (uIPartsSelectorCell as global::Sekai.UIPartsImageSelectorCell));
				global::Sekai.UIPartsSelectorCell.ViewData viewData2 = array3[(nint)(num4 + -4L)];
				if (uIPartsImageSelectorCell is not null)
				{
					uIPartsImageSelectorCell.Setup(viewData2);
				}
				else
				{
					uIPartsSelectorCell.Setup(viewData2);
				}
				array2 = selectorCells;
				num4++;
			}
		}

		public void RefreshLines()
		{
			if (tabDataList.IsNullOrEmpty())
			{
				return;
			}
			ApplyLineVisibility(CurrentSelectedIndex);
			global::Sekai.UIPartsSelectorCell[] array = selectorCells;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = array.Length;
				if (num + -4 >= num3)
				{
					return;
				}
				global::Sekai.UIPartsSelectorCell.ViewData[] array2 = tabDataList;
				int num4 = array2.Length;
				if (num + -4 >= num4)
				{
					return;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num + -4) >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.UIPartsSelectorCell.ViewData viewData = array2[(nint)(num2 + -4L)];
				if (viewData == null)
				{
					break;
				}
				array[(nint)(num2 + -4L)].ShowsLine(viewData.ShowsLine);
				array = selectorCells;
				num++;
				num2++;
			}
			throw new global::System.NullReferenceException();
		}

		private void ApplyLineVisibility(int selectIndex)
		{
			bool flag = IsActiveCell(selectIndex);
			global::Sekai.UIPartsSelectorCell.ViewData[] array = tabDataList;
			long num = 0L;
			int num2 = 0;
			while (num < array.Length)
			{
				int nextActiveCellIndex = GetNextActiveCellIndex(num2);
				tabDataList[(nint)num].ShowsLine = IsActiveCell(num2) && nextActiveCellIndex != -1 && (!flag || (uint)selectIndex != num);
				array = tabDataList;
				num++;
				num2++;
			}
			if (!flag)
			{
				return;
			}
			int num3 = selectIndex;
			while (true)
			{
				if (num3 + -1 < 0)
				{
					return;
				}
				if (IsActiveCell(num3 + -1))
				{
					break;
				}
				num3 += -1;
			}
			tabDataList[num3 + -1].ShowsLine = false;
		}

		private bool IsActiveCell(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				global::Sekai.UIPartsSelectorCell[] array = selectorCells;
				if (array.Length <= index)
				{
					return false;
				}
				if (!(array[index] != null))
				{
					return false;
				}
				return selectorCells[index].gameObject.activeSelf;
			}
			return false;
		}

		private int GetNextActiveCellIndex(int index)
		{
			int num = index;
			while (num + 1 < tabDataList.Length)
			{
				if (!IsActiveCell(num + 1))
				{
					num++;
					continue;
				}
				return num + 1;
			}
			return -1;
		}

		private int GetPreviousActiveCellIndex(int index)
		{
			int num = index;
			while (num + -1 >= 0)
			{
				if (!IsActiveCell(num + -1))
				{
					num += -1;
					continue;
				}
				return num + -1;
			}
			return -1;
		}

		private void OnClickCell(int selectIndex)
		{
			CurrentSelectedIndex = selectIndex;
			SetupCell(selectIndex);
			OnSelectCell?.Invoke(selectIndex);
		}

		public void Refresh()
		{
			global::Sekai.UIPartsSelectorCell[] array = selectorCells;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = array.Length;
				if (num + -4 >= num3)
				{
					return;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.UIPartsSelectorCell.ViewData[] array2 = tabDataList;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					break;
				}
				array[(nint)(num2 + -4L)].Setup(array2[(nint)(num2 + -4L)]);
				array = selectorCells;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
