using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.AddComponentMenu("Layout/Flow Layout Group", 153)]
	public class FlowLayoutGroup : global::UnityEngine.UI.LayoutGroup
	{
		protected global::UnityEngine.Vector2 m_CellSize = new global::UnityEngine.Vector2
		{
			x = 100f,
			y = 100f
		};

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Vector2 m_Spacing = global::UnityEngine.Vector2.zero;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _layoutElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ScrollRect _scrollRect;

		private int cellsPerMainAxis;

		private int actualCellCountX;

		private int actualCellCountY;

		private int positionX;

		private int positionY;

		private float totalWidth;

		private float totalHeight;

		private float lastMaxHeight;

		public global::UnityEngine.Vector2 cellSize
		{
			get
			{
				return m_CellSize;
			}
			set
			{
				SetProperty(ref m_CellSize, value);
			}
		}

		public global::UnityEngine.Vector2 spacing
		{
			get
			{
				return m_Spacing;
			}
			set
			{
				SetProperty(ref m_Spacing, value);
			}
		}

		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			int count = rectChildren.Count;
			int horizontal = m_Padding.horizontal;
			global::UnityEngine.RectOffset rectOffset = m_Padding;
			float x = m_Spacing.x;
			float x2 = m_CellSize.x;
			int horizontal2 = rectOffset.horizontal;
			float x3 = m_CellSize.x;
			float x4 = m_Spacing.x;
			float totalMin = x + x2 + (float)horizontal - x;
			float num;
			if ((float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)count)) == float.PositiveInfinity)
			{
				num = -2.1474836E+09f;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((float)count));
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			SetLayoutInputForAxis(totalMin, num * (x3 + x4) + (float)horizontal2 - x4, -1f, 0);
		}

		public override void CalculateLayoutInputVertical()
		{
			global::UnityEngine.Rect rect = rectTransform.rect;
			int horizontal = m_Padding.horizontal;
			int vertical = m_Padding.vertical;
			float y = m_CellSize.y;
			float y2 = m_Spacing.y;
			SetLayoutInputForAxis(y + y2 + (float)vertical - y2, y + y2 + (float)vertical - y2, -1f, 1);
		}

		private void Update()
		{
			SetLayoutHorizontal();
			SetLayoutVertical();
		}

		public override void SetLayoutHorizontal()
		{
			SetCellsAlongAxis(0);
		}

		public override void SetLayoutVertical()
		{
			SetCellsAlongAxis(0);
		}

		public void ForceUpdateLayoutImmediately()
		{
			CalculateLayoutInputHorizontal();
			CalculateLayoutInputVertical();
			SetLayoutHorizontal();
			SetLayoutVertical();
			global::UnityEngine.Canvas.ForceUpdateCanvases();
		}

		private void SetCellsAlongAxis(int axis)
		{
			global::UnityEngine.Rect rect = rectTransform.rect;
			global::UnityEngine.Rect rect2 = rectTransform.rect;
			int num5;
			if (!(m_CellSize.x + m_Spacing.x <= 0f))
			{
				int horizontal = m_Padding.horizontal;
				float x = m_Spacing.x;
				float x2 = m_CellSize.x;
				int num;
				if ((float)global::System.Math.Floor((x + (rect.width - (float)horizontal) + 0.001f) / (x + x2)) == float.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor((x + (rect.width - (float)horizontal) + 0.001f) / (x + x2));
					num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				int num3;
				if (num > 1)
				{
					if ((float)global::System.Math.Floor((x + (rect.width - (float)horizontal) + 0.001f) / (x + x2)) == float.PositiveInfinity)
					{
						num3 = int.MinValue;
					}
					else
					{
						float num4 = (float)global::System.Math.Floor((x + (rect.width - (float)horizontal) + 0.001f) / (x + x2));
						num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
					}
				}
				else
				{
					num3 = 1;
				}
				num5 = num3;
			}
			else
			{
				num5 = int.MaxValue;
			}
			int num10;
			if (!(m_CellSize.y + m_Spacing.y <= 0f))
			{
				int vertical = m_Padding.vertical;
				float y = m_Spacing.y;
				float y2 = m_CellSize.y;
				int num6;
				if ((float)global::System.Math.Floor((y + (rect2.height - (float)vertical) + 0.001f) / (y + y2)) == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = (float)global::System.Math.Floor((y + (rect2.height - (float)vertical) + 0.001f) / (y + y2));
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				int num8;
				if (num6 > 1)
				{
					if ((float)global::System.Math.Floor((y + (rect2.height - (float)vertical) + 0.001f) / (y + y2)) == float.PositiveInfinity)
					{
						num8 = int.MinValue;
					}
					else
					{
						float num9 = (float)global::System.Math.Floor((y + (rect2.height - (float)vertical) + 0.001f) / (y + y2));
						num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
					}
				}
				else
				{
					num8 = 1;
				}
				num10 = num8;
			}
			else
			{
				num10 = int.MaxValue;
			}
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> list = rectChildren;
			cellsPerMainAxis = num5;
			int count = list.Count;
			actualCellCountX = ((num5 <= count) ? num5 : count);
			int num11 = actualCellCountX;
			float x3 = m_CellSize.x;
			float y3 = m_CellSize.y;
			float x4 = m_Spacing.x;
			float y4 = m_Spacing.y;
			int num12 = num10;
			int num13;
			if ((float)global::System.Math.Ceiling((float)count / (float)num5) == float.PositiveInfinity)
			{
				num13 = int.MinValue;
			}
			else
			{
				float num14 = (float)global::System.Math.Ceiling((float)count / (float)num5);
				num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
			}
			int num15;
			if (num12 > num13)
			{
				if ((float)global::System.Math.Ceiling((float)count / (float)num5) == float.PositiveInfinity)
				{
					num15 = int.MinValue;
				}
				else
				{
					float num16 = (float)global::System.Math.Ceiling((float)count / (float)num5);
					num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
				}
			}
			else
			{
				num15 = num10;
			}
			actualCellCountY = num15;
			float startOffset = GetStartOffset(0, x3 * (float)num11 + x4 * (float)(num11 + -1));
			int num17 = num10;
			int num18;
			if ((float)global::System.Math.Ceiling((float)count / (float)num5) == float.PositiveInfinity)
			{
				num18 = int.MinValue;
			}
			else
			{
				float num19 = (float)global::System.Math.Ceiling((float)count / (float)num5);
				num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
			}
			int num20;
			if (num17 > num18)
			{
				if ((float)global::System.Math.Ceiling((float)count / (float)num5) == float.PositiveInfinity)
				{
					num20 = int.MinValue;
				}
				else
				{
					float num21 = (float)global::System.Math.Ceiling((float)count / (float)num5);
					num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
				}
			}
			else
			{
				num20 = num10;
			}
			float num22 = y3 * (float)num20;
			int num23 = num10;
			int num24;
			if ((float)global::System.Math.Ceiling((float)count / (float)num5) == float.PositiveInfinity)
			{
				num24 = int.MinValue;
			}
			else
			{
				float num25 = (float)global::System.Math.Ceiling((float)count / (float)num5);
				num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
			}
			int num26;
			if (num23 > num24)
			{
				if ((float)global::System.Math.Ceiling((float)count / (float)num5) == float.PositiveInfinity)
				{
					num26 = int.MinValue;
				}
				else
				{
					float num27 = (float)global::System.Math.Ceiling((float)count / (float)num5);
					num26 = ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0);
				}
			}
			else
			{
				num26 = num10;
			}
			float startOffset2 = GetStartOffset(1, num22 + y4 * (float)(num26 + -1));
			totalWidth = 0f;
			totalHeight = 0f;
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> list2 = rectChildren;
			for (int num28 = 0; num28 < list2.Count; num28++)
			{
				SetChildAlongAxis(list2[num28], 0, startOffset + totalWidth, rectChildren[num28].rect.width);
				SetChildAlongAxis(rectChildren[num28], 1, startOffset2 + totalHeight, rectChildren[num28].rect.height);
				global::System.Collections.Generic.List<global::UnityEngine.RectTransform> list3 = rectChildren;
				float x5 = m_Spacing.x;
				float y5 = m_Spacing.y;
				float num29 = totalWidth;
				global::UnityEngine.Rect rect3 = list3[num28].rect;
				global::System.Collections.Generic.List<global::UnityEngine.RectTransform> list4 = rectChildren;
				totalWidth = num29 + (x5 + rect3.width);
				global::UnityEngine.Rect rect4 = list4[num28].rect;
				float num30 = lastMaxHeight;
				if (rect4.height > num30)
				{
					lastMaxHeight = rectChildren[num28].rect.height;
				}
				global::System.Collections.Generic.List<global::UnityEngine.RectTransform> list5 = rectChildren;
				if (num28 < list5.Count + -1 && x5 + (totalWidth + list5[num28 + 1].rect.width) > rect.width)
				{
					float num31 = totalHeight;
					float num32 = lastMaxHeight;
					totalWidth = 0f;
					lastMaxHeight = 0f;
					totalHeight = num31 + (y5 + num32);
				}
				list2 = rectChildren;
			}
			UpdateLayoutElement();
		}

		private void UpdateLayoutElement()
		{
			if (_layoutElement == null)
			{
				return;
			}
			global::UnityEngine.RectOffset rectOffset = m_Padding;
			float num = totalHeight;
			int top = rectOffset.top;
			int bottom = m_Padding.bottom;
			if (_layoutElement.preferredHeight == num + (float)top + (float)bottom)
			{
				return;
			}
			_layoutElement.preferredHeight = num + (float)top + (float)bottom;
			if (!(_scrollRect == null))
			{
				global::UnityEngine.Canvas.ForceUpdateCanvases();
				_scrollRect.verticalNormalizedPosition = 1f;
				if (_scrollRect.verticalScrollbar != null)
				{
					_scrollRect.verticalScrollbar.value = 1f;
				}
			}
		}
	}
}
