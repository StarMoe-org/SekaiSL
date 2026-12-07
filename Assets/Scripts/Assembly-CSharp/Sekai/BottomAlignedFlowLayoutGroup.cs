using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.AddComponentMenu("Layout/Bottom Aligned Flow Layout Group", 154)]
	public class BottomAlignedFlowLayoutGroup : global::UnityEngine.UI.LayoutGroup
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 m_Spacing = global::UnityEngine.Vector2.zero;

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
		}

		public override void CalculateLayoutInputVertical()
		{
		}

		public override void SetLayoutHorizontal()
		{
			SetChildrenAlongAxis();
		}

		public override void SetLayoutVertical()
		{
			SetChildrenAlongAxis();
		}

		private void SetChildrenAlongAxis()
		{
			if (rectChildren.Count == 0)
			{
				return;
			}
			global::UnityEngine.Rect rect = base.rectTransform.rect;
			global::UnityEngine.Rect rect2 = base.rectTransform.rect;
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>();
			global::System.Collections.Generic.List<float> list2 = new global::System.Collections.Generic.List<float>();
			global::System.Collections.Generic.List<int> list3 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> list4 = rectChildren;
			int num = 0;
			float num2 = 0f;
			float num3 = 0f;
			while (num < list4.Count)
			{
				global::UnityEngine.Rect rect3 = list4[num].rect;
				global::UnityEngine.Rect rect4 = rectChildren[num].rect;
				int count = list3.Count;
				if (count < 1)
				{
					long num4 = (uint)count;
				}
				else
				{
					global::UnityEngine.RectOffset rectOffset = m_Padding;
					float x = m_Spacing.x;
					int horizontal = rectOffset.horizontal;
					if (!(num2 + rect3.width + x > rect.width - (float)horizontal + 0.001f))
					{
						count = list3.Count;
						if (count < 1)
						{
							long num4 = (uint)count;
						}
						else
						{
							float x2 = m_Spacing.x;
							long num4 = (uint)count;
							num2 += x2;
						}
					}
					else
					{
						list.Add(new global::System.Collections.Generic.List<int>(list3));
						list2.Add(num3);
						list3.Clear();
						count = 0;
						long num4 = 0L;
						num2 = 0f;
						num3 = 0f;
					}
				}
				list3.Add(num);
				list4 = rectChildren;
				if (list4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num5 = num + 1;
				float num6 = rect3.width + num2;
				num3 = ((!(num3 > rect4.height)) ? rect4.height : num3);
				num2 = num6;
				num = num5;
			}
			if (list3.Count >= 1)
			{
				list.Add(list3);
				list2.Add(num3);
			}
			float num8;
			if (list.Count >= 1)
			{
				int num7 = 0;
				num8 = 0f;
				while (true)
				{
					float num9 = list2[num7];
					int count2 = list.Count;
					num8 = ((num7 < count2 + -1) ? (num8 + num9 + m_Spacing.y) : (num8 + num9));
					if (num7 + 1 >= count2)
					{
						break;
					}
					num7++;
				}
			}
			else
			{
				num8 = 0f;
			}
			int bottom = m_Padding.bottom;
			if (list.Count < 1)
			{
				return;
			}
			float num10 = rect2.height - (float)bottom - num8;
			int num11 = 0;
			while (true)
			{
				int left = m_Padding.left;
				int count3 = list[num11].Count;
				int num12 = 0;
				float num13 = left;
				while (num12 < count3)
				{
					global::UnityEngine.RectTransform rectTransform = rectChildren[list[num11][num12]];
					SetChildAlongAxis(rectTransform, 0, num13, rectTransform.rect.width);
					SetChildAlongAxis(rectTransform, 1, num10, rectTransform.rect.height);
					global::UnityEngine.Rect rect5 = rectTransform.rect;
					float x3 = m_Spacing.x;
					count3 = list[num11].Count;
					int num14 = num12 + 1;
					num13 += rect5.width + x3;
					num12 = num14;
				}
				float num15 = list2[num11];
				int count4 = list.Count;
				num10 = ((num11 < count4 + -1) ? (num10 + num15 + m_Spacing.y) : (num10 + num15));
				if (num11 + 1 >= count4)
				{
					break;
				}
				num11++;
			}
		}
	}
}
