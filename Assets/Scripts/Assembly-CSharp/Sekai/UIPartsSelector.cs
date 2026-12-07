using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsSelector : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform cellRoot;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton leftArrow;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton rightArrow;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject coverObject;

		protected int _cellCount;

		protected internal int _currentPage;

		protected int _currentSelectedNumber;

		protected global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> _selectorCells = new global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell>();

		protected bool _isActiveArrow;

		protected int _totalCellCount;

		public global::UnityEngine.Transform CellRoot => cellRoot;

		public global::System.Action<int> OnSelectCell { get; set; }

		public global::System.Action OnUpdatePage { get; set; }

		protected bool IsActiveArrow
		{
			set
			{
				global::Sekai.UI.CustomButton customButton = leftArrow;
				_isActiveArrow = value;
				customButton.SetActive(value);
				rightArrow.SetActive(value);
			}
		}

		private int _totalPage => global::System.Convert.ToInt32(global::System.Math.Ceiling((double)_totalCellCount / (double)_cellCount));

		public virtual void Setup(int defaultNumber, int totalCellCount, global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsSelectorCell> cellList, bool isActiveArrow = false)
		{
			_selectorCells = cellList.ToList();
			SetupCount(totalCellCount);
			IsActiveArrow = _totalPage != 1;
			SetCallback();
			SetCells();
			UpdateSelector(defaultNumber);
		}

		protected virtual void SetupCount(int totalCellCount)
		{
			_totalCellCount = totalCellCount;
			_cellCount = _selectorCells.Count();
		}

		private void SetCallback()
		{
			leftArrow.onClick.RemoveAllListeners();
			rightArrow.onClick.RemoveAllListeners();
			leftArrow.onClick.AddListener(OnClickDeckSelectArrowLeft);
			rightArrow.onClick.AddListener(OnClickDeckSelectArrowRight);
		}

		private void SetCells()
		{
			_selectorCells.ForEach((UIPartsSelectorCell x) =>
			{
				x.SetCallback(OnClickDeckSelectorCell);
			});
		}

		private void SetPage(int number)
		{
			int cellCount = _cellCount;
			int num = number;
			int num2 = cellCount;
			int num3 = num;
			uint num4 = num2 switch
			{
				0 => 0u, 
				-1 => (uint)(-num3), 
				_ => (uint)(num3 / num2), 
			};
			int num5 = number;
			int num6 = number;
			int num7 = cellCount;
			int num8 = num6;
			_currentPage = (int)num4 - (((num5 - num7 switch
			{
				0 => 0, 
				-1 => -num8, 
				_ => num8 / num7, 
			} * cellCount == 0) ? 1 : 0) & 1);
		}

		private bool IsPageLast(int number)
		{
			int cellCount = _cellCount;
			int num = number;
			int num2 = number;
			int num3 = cellCount;
			int num4 = num2;
			return num - num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			} * cellCount == 0;
		}

		public void UpdateSelector(int selectNumber)
		{
			int num;
			if (selectNumber > 0)
			{
				num = selectNumber;
			}
			else
			{
				global::CP.LogUtility.LogError("初期選択のタブが0以下のため、1番目のタブを初期選択とします");
				num = 1;
			}
			int cellCount = _cellCount;
			int num2 = num;
			int num3 = cellCount;
			int num4 = num2;
			uint num5 = num3 switch
			{
				0 => 0u, 
				-1 => (uint)(-num4), 
				_ => (uint)(num4 / num3), 
			};
			int num6 = num;
			int num7 = num;
			int num8 = cellCount;
			int num9 = num7;
			_currentPage = (int)num5 - (((num6 - num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			} * cellCount == 0) ? 1 : 0) & 1);
			_currentSelectedNumber = num;
			SetCell(num);
		}

		public int GetCellIndex(int selectedNumber)
		{
			int count = _selectorCells.Count;
			int num = 0;
			while (true)
			{
				if (num < count)
				{
					if (selectedNumber - _cellCount * _currentPage == num + 1)
					{
						break;
					}
					num++;
					continue;
				}
				num = 0;
				break;
			}
			return num;
		}

		protected virtual void SetCell(int selectedNumber)
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> selectorCells = _selectorCells;
			int num = 1;
			while (num + -1 < selectorCells.Count)
			{
				UIPartsSelectorCell uIPartsSelectorCell = selectorCells[num + -1];
				int cellCount = _cellCount;
				int currentPage = _currentPage;
				int num2 = cellCount * currentPage;
				int num3 = cellCount * currentPage;
				uIPartsSelectorCell.SetView(num + num3);
				num3 += 0 - selectedNumber + num;
				uIPartsSelectorCell.SetSelected(num3 == 0);
				int cellCount2 = _cellCount;
				int shows;
				if (num3 != 0)
				{
					int num4 = num + num2;
					int num5 = num + num2;
					int num6 = cellCount2;
					int num7 = num5;
					shows = ((num4 - num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					} * cellCount2 != 0) ? 1 : 0);
				}
				else
				{
					shows = 0;
				}
				uIPartsSelectorCell.ShowsLine((byte)shows != 0);
				selectorCells = _selectorCells;
				num++;
			}
			int num8 = selectorCells.FindIndex((UIPartsSelectorCell x) => x.IsSelected);
			if (num8 >= 1)
			{
				_selectorCells[num8 + -1].ShowsLine(shows: false);
			}
		}

		private void OnClickDeckSelectorCell(int deckNum)
		{
			UpdateSelector(deckNum);
			OnSelectCell?.Invoke(deckNum);
		}

		private void OnClickDeckSelectArrowLeft()
		{
			UpdatePage(_currentPage + -1);
		}

		private void OnClickDeckSelectArrowRight()
		{
			UpdatePage(_currentPage + 1);
		}

		private void UpdatePage(int pageIndex)
		{
			_currentPage = global::CP.MathUtility.Wrap(pageIndex, 0, _totalPage);
			UpdateViewPage();
			SetCell(_currentSelectedNumber);
			OnUpdatePage?.Invoke();
		}

		protected virtual void UpdateViewPage()
		{
		}

		public bool IsShowingSelectedCell(int selectedNumber)
		{
			int count = _selectorCells.Count;
			int num = 0;
			while (num < count)
			{
				if (selectedNumber - _cellCount * _currentPage != num + 1)
				{
					num++;
					continue;
				}
				return num < count;
			}
			return num < count;
		}

		public void SetInteractive(bool interactive)
		{
			coverObject.SetActive(!interactive);
			if (_isActiveArrow)
			{
				leftArrow.gameObject.SetActive(interactive);
				rightArrow.gameObject.SetActive(interactive);
			}
		}
	}
}
