using System.Collections.Generic;
using CP;
using Sekai.Extensions;

namespace Sekai
{
	public class UIPartsTextSelector : UIPartsSelector
	{
		private int _currentMaxIndex;

		private int _currentMinIndex;

		public override void Setup(int defaultNumber, int viewCellCount, global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsSelectorCell> cellList, bool isActiveArrow = false)
		{
			base.Setup(defaultNumber, viewCellCount, cellList);
			SetupCellNumber();
			SetActivePaging();
			if (isActiveArrow)
			{
				SetupArrow();
			}
		}

		protected override void SetupCount(int viewCellCount)
		{
			_cellCount = viewCellCount;
			int num = _selectorCells.Count();
			int cellCount = _cellCount;
			int currentPage = _currentPage;
			_totalCellCount = num;
			_currentMaxIndex = global::CP.MathUtility.ClampMax(cellCount * (currentPage + 1), num);
			_currentMinIndex = 0;
		}

		private void SetActivePaging()
		{
			if (_isActiveArrow)
			{
				global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> selectorCells = _selectorCells;
				for (int num = _cellCount; num < selectorCells.Count; num++)
				{
					selectorCells[num].SetActive(active: false);
					selectorCells = _selectorCells;
				}
			}
		}

		private void SetupCellNumber()
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> selectorCells = _selectorCells;
			for (int num = 0; num < selectorCells.Count; num++)
			{
				selectorCells[num].SetView(num + 1);
				selectorCells = _selectorCells;
			}
		}

		private void SetupArrow()
		{
			IsActiveArrow = true;
			leftArrow.RemoveAllAndAddListener(OnClickDeckSelectArrowLeft);
			rightArrow.RemoveAllAndAddListener(OnClickDeckSelectArrowRight);
		}

		protected override void SetCell(int selectedNumber)
		{
			SetSelectedCell(selectedNumber);
		}

		private void SetSelectedCell(int selectedNumber)
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> selectorCells = _selectorCells;
			for (int num = 0; num < selectorCells.Count; num++)
			{
				UIPartsSelectorCell uIPartsSelectorCell = selectorCells[num];
				uIPartsSelectorCell.SetSelected(num + 1 == selectedNumber);
				int currentMaxIndex = _currentMaxIndex;
				uIPartsSelectorCell.ShowsLine(num + 1 != selectedNumber + -1 && num + 1 != selectedNumber && num + 1 != currentMaxIndex);
				selectorCells = _selectorCells;
			}
		}

		protected override void UpdateViewPage()
		{
			int num = global::CP.MathUtility.ClampMax(_cellCount * (_currentPage + 1), _totalCellCount);
			int cellCount = _cellCount;
			int totalCellCount = _totalCellCount;
			_currentMaxIndex = num;
			_currentMinIndex = num - cellCount;
			if (totalCellCount < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				_selectorCells[num2].SetActive(num2 >= _currentMinIndex && num2 < _currentMaxIndex);
				if (num2 + 1 >= _totalCellCount)
				{
					break;
				}
				num2++;
			}
		}

		private void OnClickDeckSelectArrowLeft()
		{
			int currentSelectedNumber = _currentSelectedNumber;
			int cellCount = _cellCount;
			UpdateSelector((currentSelectedNumber + -1 <= 0) ? cellCount : ((cellCount < currentSelectedNumber + -1) ? 1 : (currentSelectedNumber + -1)));
			OnSelectCell?.Invoke(_currentSelectedNumber);
		}

		private void OnClickDeckSelectArrowRight()
		{
			int currentSelectedNumber = _currentSelectedNumber;
			int cellCount = _cellCount;
			UpdateSelector((currentSelectedNumber + 1 <= 0) ? cellCount : ((cellCount < currentSelectedNumber + 1) ? 1 : (currentSelectedNumber + 1)));
			OnSelectCell?.Invoke(_currentSelectedNumber);
		}

		private int GetNextCellNumber(int nextNumber)
		{
			int num = _cellCount;
			if (nextNumber >= 1)
			{
				num = ((num < nextNumber) ? 1 : nextNumber);
			}
			return num;
		}

		private bool IsShowLine(int currentIndex, int maxIndex, int selectedIndex, bool isSelected)
		{
			if (currentIndex == maxIndex)
			{
				return false;
			}
			if (isSelected)
			{
				return false;
			}
			return currentIndex + 1 != selectedIndex;
		}
	}
}
