using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SRF.UI.Layout
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/Layout/Flow Layout Group")]
	public class FlowLayoutGroup : global::UnityEngine.UI.LayoutGroup
	{
		private readonly global::System.Collections.Generic.IList<global::UnityEngine.RectTransform> _rowList = new global::System.Collections.Generic.List<global::UnityEngine.RectTransform>();

		private float _layoutHeight;

		public bool ChildForceExpandHeight;

		public bool ChildForceExpandWidth;

		public float Spacing;

		protected bool IsCenterAlign
		{
			get
			{
				global::UnityEngine.TextAnchor textAnchor = m_ChildAlignment;
				if ((uint)(textAnchor + -1) <= 6u)
				{
					return ((73u >> (int)(textAnchor + -1)) & 1) != 0;
				}
				return false;
			}
		}

		protected bool IsRightAlign
		{
			get
			{
				global::UnityEngine.TextAnchor textAnchor = m_ChildAlignment;
				if ((uint)(textAnchor + -2) <= 6u)
				{
					return ((73u >> (int)(textAnchor + -2)) & 1) != 0;
				}
				return false;
			}
		}

		protected bool IsMiddleAlign => (uint)(m_ChildAlignment + -3) < 3u;

		protected bool IsLowerAlign => (uint)(m_ChildAlignment + -6) < 3u;

		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();
			SetLayoutInputForAxis(GetGreatestMinimumChildWidth() + (float)m_Padding.left + (float)m_Padding.right, -1f, -1f, 0);
		}

		public override void SetLayoutHorizontal()
		{
			SetLayout(rectTransform.rect.x, 0, layoutInput: false);
		}

		public override void SetLayoutVertical()
		{
			SetLayout(rectTransform.rect.x, 1, layoutInput: false);
		}

		public override void CalculateLayoutInputVertical()
		{
			_layoutHeight = SetLayout(rectTransform.rect.x, 1, layoutInput: true);
		}

		public float SetLayout(float width, int axis, bool layoutInput)
		{
			global::UnityEngine.Rect rect = base.rectTransform.rect;
			global::UnityEngine.Rect rect2 = base.rectTransform.rect;
			int left = m_Padding.left;
			int right = m_Padding.right;
			global::UnityEngine.RectOffset rectOffset = m_Padding;
			int num = (((uint)(m_ChildAlignment + -6) >= 3u) ? rectOffset.top : rectOffset.bottom);
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> list = rectChildren;
			int num2 = 0;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = num;
			while (true)
			{
				int count = list.Count;
				if (num2 >= count)
				{
					break;
				}
				global::UnityEngine.RectTransform rectTransform = list[((uint)(m_ChildAlignment + -6) >= 3u) ? num2 : (count + ~num2)];
				float preferredSize = global::UnityEngine.UI.LayoutUtility.GetPreferredSize(rectTransform, 0);
				float preferredSize2 = global::UnityEngine.UI.LayoutUtility.GetPreferredSize(rectTransform, 1);
				if (_rowList.Count >= 1)
				{
					num4 += Spacing;
				}
				if (((!(preferredSize < rect2.width - (float)left - (float)right)) ? (rect2.width - (float)left - (float)right) : preferredSize) + num4 > rect2.width - (float)left - (float)right)
				{
					if (!layoutInput)
					{
						global::UnityEngine.TextAnchor textAnchor = m_ChildAlignment;
						float yOffset;
						if ((uint)(textAnchor + -6) <= 2u)
						{
							yOffset = rect.height - num5 - num3;
						}
						else if ((uint)(textAnchor + -3) > 2u)
						{
							yOffset = num5;
						}
						else
						{
							float layoutHeight = _layoutHeight;
							yOffset = num5 + (rect.height * 0.5f + layoutHeight * -0.5f);
						}
						global::UnityEngine.RectOffset rectOffset2 = m_Padding;
						float spacing = Spacing;
						LayoutRow(null, num4 - spacing, num3, rect2.width - (float)left - (float)right, rectOffset2.left, yOffset, axis);
					}
					_rowList.Clear();
					float spacing2 = Spacing;
					num4 = 0f;
					num5 = num3 + num5 + spacing2;
					num3 = 0f;
				}
				_rowList.Add(rectTransform);
				list = rectChildren;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num6 = num2 + 1;
				float num7 = ((!(preferredSize2 > num3)) ? num3 : preferredSize2);
				num4 = ((!(preferredSize < rect2.width - (float)left - (float)right)) ? (rect2.width - (float)left - (float)right) : preferredSize) + num4;
				num3 = num7;
				num2 = num6;
			}
			if (!layoutInput)
			{
				global::UnityEngine.TextAnchor textAnchor2 = m_ChildAlignment;
				float yOffset2;
				if ((uint)(textAnchor2 + -6) <= 2u)
				{
					yOffset2 = rect.height - num5 - num3;
				}
				else if ((uint)(textAnchor2 + -3) > 2u)
				{
					yOffset2 = num5;
				}
				else
				{
					float layoutHeight2 = _layoutHeight;
					yOffset2 = num5 + (rect.height * 0.5f + layoutHeight2 * -0.5f);
				}
				LayoutRow(null, num4, num3, rect2.width - (float)left - (float)right, m_Padding.left, yOffset2, axis);
			}
			_rowList.Clear();
			global::UnityEngine.RectOffset rectOffset3 = m_Padding;
			int num8 = (((uint)(m_ChildAlignment + -6) >= 3u) ? rectOffset3.bottom : rectOffset3.top);
			if (axis == 1 && layoutInput)
			{
				SetLayoutInputForAxis(num3 + num5 + (float)num8, num3 + num5 + (float)num8, -1f, 1);
			}
			return num3 + num5 + (float)num8;
		}

		private float CalculateRowVerticalOffset(float groupHeight, float yOffset, float currentRowHeight)
		{
			global::UnityEngine.TextAnchor textAnchor = m_ChildAlignment;
			if ((uint)(textAnchor + -6) <= 2u)
			{
				return groupHeight - yOffset - currentRowHeight;
			}
			if ((uint)(textAnchor + -3) > 2u)
			{
				return yOffset;
			}
			return groupHeight * 0.5f - _layoutHeight * 0.5f + yOffset;
		}

		protected void LayoutRow(global::System.Collections.Generic.IList<global::UnityEngine.RectTransform> contents, float rowWidth, float rowHeight, float maxWidth, float xOffset, float yOffset, int axis)
		{
			float num5;
			float num6;
			if (ChildForceExpandWidth)
			{
				global::System.Collections.Generic.IList<global::UnityEngine.RectTransform> rowList = _rowList;
				int num = 0;
				int num2 = 0;
				while (num < rowList.Count)
				{
					float num3 = global::UnityEngine.UI.LayoutUtility.GetFlexibleWidth(_rowList[num]);
					rowList = _rowList;
					int num4 = num + 1;
					num2 += ((num3 > 0f) ? 1 : 0) & 1;
					num = num4;
				}
				if (num2 >= 1)
				{
					num5 = (maxWidth - rowWidth) / (float)num2;
					num6 = xOffset;
				}
				else
				{
					num5 = 0f;
					num6 = xOffset;
				}
			}
			else
			{
				global::UnityEngine.TextAnchor textAnchor = m_ChildAlignment;
				if ((uint)textAnchor > 8u)
				{
					num5 = 0f;
					num6 = xOffset;
				}
				else if ((((((uint)(1 << (int)textAnchor) >> 1) & 1) << 1) | ((((uint)(1 << (int)textAnchor) >> 4) & 1) << 4) | ((((uint)(1 << (int)textAnchor) >> 7) & 1) << 7)) == 0)
				{
					if ((((((uint)(1 << (int)textAnchor) >> 2) & 1) << 2) | ((((uint)(1 << (int)textAnchor) >> 5) & 1) << 5) | ((((uint)(1 << (int)textAnchor) >> 8) & 1) << 8)) == 0)
					{
						num5 = 0f;
						num6 = xOffset;
					}
					else
					{
						float num7 = maxWidth - rowWidth;
						num5 = 0f;
						num6 = num7 + xOffset;
					}
				}
				else
				{
					float num7 = (maxWidth - rowWidth) * 0.5f;
					num5 = 0f;
					num6 = num7 + xOffset;
				}
			}
			global::System.Collections.Generic.IList<global::UnityEngine.RectTransform> rowList2 = _rowList;
			int num8 = 0;
			while (true)
			{
				if (num8 >= rowList2.Count)
				{
					return;
				}
				int index = (((uint)(m_ChildAlignment + -6) <= 2u) ? (_rowList.Count + ~num8) : num8);
				global::UnityEngine.RectTransform rect = _rowList[index];
				float preferredSize = global::UnityEngine.UI.LayoutUtility.GetPreferredSize(rect, 0);
				float num9 = global::UnityEngine.UI.LayoutUtility.GetFlexibleWidth(rect);
				float preferredSize2 = global::UnityEngine.UI.LayoutUtility.GetPreferredSize(rect, 1);
				bool childForceExpandHeight = ChildForceExpandHeight;
				global::UnityEngine.TextAnchor textAnchor2 = m_ChildAlignment;
				float num10;
				float pos;
				if ((uint)(textAnchor2 + -3) <= 2u)
				{
					num10 = (rowHeight - (childForceExpandHeight ? rowHeight : preferredSize2)) * 0.5f;
				}
				else
				{
					if ((uint)(textAnchor2 + -6) > 2u)
					{
						pos = yOffset;
						goto IL_0587;
					}
					num10 = rowHeight - (childForceExpandHeight ? rowHeight : preferredSize2);
				}
				pos = num10 + yOffset;
				IL_0587:
				float size;
				int axis2;
				if (axis != 0)
				{
					size = (childForceExpandHeight ? rowHeight : preferredSize2);
					axis2 = 1;
				}
				else
				{
					float num11 = num6;
					size = ((!(((!(num9 > 0f)) ? preferredSize : (num5 + preferredSize)) < maxWidth)) ? maxWidth : ((!(num9 > 0f)) ? preferredSize : (num5 + preferredSize)));
					pos = num11;
					axis2 = 0;
				}
				SetChildAlongAxis(rect, axis2, pos, size);
				float spacing = Spacing;
				rowList2 = _rowList;
				if (rowList2 == null)
				{
					break;
				}
				int num12 = num8 + 1;
				num6 += ((!(((!(num9 > 0f)) ? preferredSize : (num5 + preferredSize)) < maxWidth)) ? maxWidth : ((!(num9 > 0f)) ? preferredSize : (num5 + preferredSize))) + spacing;
				num8 = num12;
			}
			throw new global::System.NullReferenceException();
		}

		public float GetGreatestMinimumChildWidth()
		{
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> list = rectChildren;
			int num = 0;
			float num2 = 0f;
			while (num < list.Count)
			{
				float num3 = global::UnityEngine.UI.LayoutUtility.GetMinWidth(list[num]);
				list = rectChildren;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = num + 1;
				num2 = ((!(num3 > num2)) ? num2 : num3);
				num = num4;
			}
			return num2;
		}
	}
}
