using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;
using uPalette.Generated;

namespace Sekai
{
	public sealed class RateChoiceCardList : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _headerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _headerTextBackgroundImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _headerLineImage;

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.GridLayoutGroup _cellRootGrid;

		private MasterRateChoiceGachaWishModel _rateChoiceGachaWish;

		private global::System.Action<global::Sekai.MasterRateChoiceGachaWishModel, int, global::Sekai.MasterGachaDetail> _onClickCell;

		private global::System.Action<global::Sekai.MasterRateChoiceGachaWishModel, int, global::Sekai.MasterGachaDetail> _onLongPressCell;

		

		private int _selectedCellIndex = -1;

		public void Setup(MasterRateChoiceGachaWishModel rateChoiceGachaWish, global::System.Action<global::Sekai.MasterRateChoiceGachaWishModel, int, global::Sekai.MasterGachaDetail> onClickCell, global::System.Action<global::Sekai.MasterRateChoiceGachaWishModel, int, global::Sekai.MasterGachaDetail> onLongPressCell)
		{
			_rateChoiceGachaWish = rateChoiceGachaWish;
			_onClickCell = onClickCell;
			_onLongPressCell = onLongPressCell;
			
			SetupHeader();
			CreateCell();
		}

		public void SetHeaderWidth(float width)
		{
			_headerLineImage.rectTransform.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, width);
		}

		public void UpdateCards(global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterGachaDetail> selectedDetails)
		{
			int count = selectedDetails.Count;
			
			
			RefreshSelectedFrame();
		}

		public void ShowSelectedFrame(int cellIndex)
		{
			_selectedCellIndex = cellIndex;
			RefreshSelectedFrame();
		}

		public void HideSelectedFrame()
		{
			_selectedCellIndex = -1;
			RefreshSelectedFrame();
		}

		private void RefreshSelectedFrame()
		{
			
			
		}

		public float GetGridWidth()
		{
			int selectCount = _rateChoiceGachaWish.SelectCount;
			int left = _cellRootGrid.padding.left;
			int right = _cellRootGrid.padding.right;
			global::UnityEngine.UI.GridLayoutGroup cellRootGrid = _cellRootGrid;
			return cellRootGrid.cellSize.x * (float)selectCount + (float)(right + left) + cellRootGrid.spacing.x * (float)((selectCount + -1) & ~((int)((uint)(selectCount + -1) >> 31 << 31) >> 31));
		}

		public float GetHeight()
		{
			global::UnityEngine.Rect rect = _headerTextBackgroundImage.rectTransform.rect;
			float gridHeight = GetGridHeight();
			return rect.height + gridHeight + 8f;
		}

		public void Dispose()
		{
			_rateChoiceGachaWish = null;
			_onClickCell = null;
			_onLongPressCell = null;
			
			
			
			
			
			
			
			
		}

		private void SetupHeader()
		{
			string headerText = GetHeaderText();
			_headerText.SetText(headerText);
			global::UnityEngine.Color headerColor = GetHeaderColor();
			_headerTextBackgroundImage.color = headerColor;
			_headerLineImage.color = headerColor;
		}

		private string GetHeaderText()
		{
			
			string key;
			
			
		 return default; }

		private global::UnityEngine.Color GetHeaderColor()
		{
			
			global::uPalette.Generated.ColorEntry entry;
			
			
		 return default; }

		private void CreateCell()
		{
			int selectCount = _rateChoiceGachaWish.SelectCount;
			if (selectCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				
				
				
				if (selectCount == num + 1)
				{
					break;
				}
				num++;
			}
		}

		private float GetGridHeight()
		{
			int selectCount = _rateChoiceGachaWish.SelectCount;
			global::UnityEngine.UI.GridLayoutGroup cellRootGrid = _cellRootGrid;
			if (selectCount > 0)
			{
				int num;
				switch (cellRootGrid.constraint)
				{
				case global::UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount:
				{
					int constraintCount2 = cellRootGrid.constraintCount;
					cellRootGrid = _cellRootGrid;
					int num2;
					if ((float)global::System.Math.Ceiling((float)selectCount / (float)((constraintCount2 <= 1) ? 1 : constraintCount2)) == float.PositiveInfinity)
					{
						num2 = int.MinValue;
					}
					else
					{
						float num3 = (float)global::System.Math.Ceiling((float)selectCount / (float)((constraintCount2 <= 1) ? 1 : constraintCount2));
						num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
					}
					num = num2;
					break;
				}
				default:
					num = 1;
					break;
				case global::UnityEngine.UI.GridLayoutGroup.Constraint.FixedRowCount:
				{
					int constraintCount = cellRootGrid.constraintCount;
					num = ((constraintCount <= 1) ? 1 : constraintCount);
					break;
				}
				}
				int top = cellRootGrid.padding.top;
				int bottom = _cellRootGrid.padding.bottom;
				global::UnityEngine.UI.GridLayoutGroup cellRootGrid2 = _cellRootGrid;
				return cellRootGrid2.cellSize.y * (float)num + (float)(bottom + top) + cellRootGrid2.spacing.y * (float)((num + -1) & ~((int)((uint)(num + -1) >> 31 << 31) >> 31));
			}
			int top2 = cellRootGrid.padding.top;
			return _cellRootGrid.padding.bottom + top2;
		}
	}
}
