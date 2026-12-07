using System;

namespace UnityEngine.UI
{
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.AddComponentMenu("UI/Loop Vertical Scroll Rect(MultiPrefab)", 53)]
	public class LoopVerticalScrollRectMulti : LoopScrollRectMulti
	{
		protected override float GetSize(global::UnityEngine.RectTransform item, bool includeSpacing)
		{
			return ((includeSpacing ? contentSpacing : 0f) + ((!(m_GridLayout != null)) ? LayoutUtility.GetPreferredHeight(item) : m_GridLayout.cellSize.y)) * m_Content.localScale.y;
		}

		protected override float GetDimension(global::UnityEngine.Vector2 vector)
		{
			return vector.y;
		}

		protected override float GetAbsDimension(global::UnityEngine.Vector2 vector)
		{
			return vector.y;
		}

		public override global::UnityEngine.Vector2 GetVector(float value)
		{
			return new global::UnityEngine.Vector2
			{
				y = value
			};
		}

		protected override void Awake()
		{
			direction = LoopScrollRectDirection.Vertical;
			base.Awake();
			if ((bool)m_Content)
			{
				GridLayoutGroup component = m_Content.GetComponent<GridLayoutGroup>();
				if (component != null && component.constraint != GridLayoutGroup.Constraint.FixedColumnCount)
				{
					global::UnityEngine.Debug.LogError("[LoopScrollRect] unsupported GridLayoutGroup constraint");
				}
			}
		}

		protected override bool UpdateItems(ref global::UnityEngine.Bounds viewBounds, ref global::UnityEngine.Bounds contentBounds)
		{
			float y = viewBounds.extents.y;
			float y2 = contentBounds.center.y;
			float num = contentBounds.extents.y;
			float y3 = viewBounds.center.y;
			float num4;
			bool flag;
			int num5;
			if (y + y < y2 - num - (y + y3))
			{
				int num2 = itemTypeStart;
				int num3 = itemTypeEnd;
				if (num2 >= num3)
				{
					num4 = y + y;
					flag = false;
					num5 = 0;
				}
				else
				{
					int num6 = totalCount;
					int num7 = num6 + (num2 - num3);
					int num8 = (int)((uint)num7 >> 31);
					int num9 = num8 << 31 >> 31;
					float num10 = contentSpacing;
					int currentLines = CurrentLines;
					int currentLines2 = CurrentLines;
					int num11 = itemTypeStart;
					ReturnToTempPool(fromStart: true, itemTypeEnd - num11);
					itemTypeStart = itemTypeEnd;
					float y4 = contentBounds.center.y;
					float y5 = contentBounds.extents.y;
					float y6 = viewBounds.center.y;
					float y7 = viewBounds.extents.y;
					float num12 = contentSpacing;
					int num15;
					if (((num6 < 0) ? 1 : (((num8 != 0 && (uint)num9 >> 31 == 0) ? 1 : 0) & 1)) << 31 != 0)
					{
						int num13;
						if ((float)global::System.Math.Floor((y4 - y5 - (y6 + y7)) / ((num + num - num10 * (float)(currentLines + -1)) / (float)currentLines2 + num12)) == float.PositiveInfinity)
						{
							num13 = int.MinValue;
						}
						else
						{
							float num14 = (float)global::System.Math.Floor((y4 - y5 - (y6 + y7)) / ((num + num - num10 * (float)(currentLines + -1)) / (float)currentLines2 + num12));
							num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
						}
						num15 = num13;
					}
					else
					{
						num7 &= ~num9;
						int num16 = itemTypeStart;
						int num17 = contentConstraintCount;
						int num18 = num16;
						int num19 = num17;
						int num20;
						if ((float)global::System.Math.Floor((y4 - y5 - (y6 + y7)) / ((num + num - num10 * (float)(currentLines + -1)) / (float)currentLines2 + num12)) == float.PositiveInfinity)
						{
							num20 = int.MinValue;
						}
						else
						{
							float num21 = (float)global::System.Math.Floor((y4 - y5 - (y6 + y7)) / ((num + num - num10 * (float)(currentLines + -1)) / (float)currentLines2 + num12));
							num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
						}
						if (num18 + num19 * num20 <= ((num6 < 0) ? (-1) : num7))
						{
							int num22;
							if ((float)global::System.Math.Floor((y4 - y5 - (y6 + y7)) / ((num + num - num10 * (float)(currentLines + -1)) / (float)currentLines2 + num12)) == float.PositiveInfinity)
							{
								num22 = int.MinValue;
							}
							else
							{
								float num23 = (float)global::System.Math.Floor((y4 - y5 - (y6 + y7)) / ((num + num - num10 * (float)(currentLines + -1)) / (float)currentLines2 + num12));
								num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
							}
							num15 = num22;
						}
						else
						{
							int num24 = itemTypeStart;
							int num25 = contentConstraintCount;
							int num26;
							if ((float)global::System.Math.Floor((float)(((num6 < 0) ? (-1) : num7) - num24) / (float)num25) == float.PositiveInfinity)
							{
								num26 = int.MinValue;
							}
							else
							{
								float num27 = (float)global::System.Math.Floor((float)(((num6 < 0) ? (-1) : num7) - num24) / (float)num25);
								num26 = ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0);
							}
							num15 = num26;
						}
					}
					int num28 = itemTypeStart + contentConstraintCount * num15;
					int num29 = totalCount;
					itemTypeStart = num28;
					itemTypeEnd = (((uint)num29 >> 31 << 31 == 0) ? (itemTypeStart = num28 & ~((int)((uint)num28 >> 31 << 31) >> 31)) : num28);
					float num30 = contentSpacing;
					global::UnityEngine.RectTransform rectTransform = m_Content;
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					bool flag2 = reverseDirection;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = anchoredPosition.y - (((num + num - num10 * (float)(currentLines + -1)) / (float)currentLines2 + num30) * (float)num15 + (flag2 ? 0f : (num + num)))
					};
					float y8 = contentBounds.center.y;
					global::UnityEngine.Vector3 center = contentBounds.center;
					center.y = y8 - ((num + num) * 0.5f + ((num + num - num10 * (float)(currentLines + -1)) / (float)currentLines2 + num30) * (float)num15);
					contentBounds.center = center;
					y2 = contentBounds.center.y;
					float x = global::UnityEngine.Vector3.zero.x;
					float y9 = global::UnityEngine.Vector3.zero.y;
					float z = global::UnityEngine.Vector3.zero.z;
					contentBounds.extents = new global::UnityEngine.Vector3
					{
						x = x * 0.5f,
						y = y9 * 0.5f,
						z = z * 0.5f
					};
					y = viewBounds.extents.y;
					y3 = viewBounds.center.y;
					num = y9 * 0.5f;
					num4 = y + y;
					flag = true;
					num5 = 1;
				}
			}
			else
			{
				num4 = y + y;
				flag = false;
				num5 = 0;
			}
			float num31;
			if (!(y3 - y - (y2 + num) > num4))
			{
				num31 = y3 - y;
			}
			else
			{
				int num32 = itemTypeStart;
				if (itemTypeEnd <= num32)
				{
					num31 = y3 - y;
				}
				else
				{
					float num33 = contentSpacing;
					int currentLines3 = CurrentLines;
					int currentLines4 = CurrentLines;
					int num34 = itemTypeStart;
					ReturnToTempPool(fromStart: false, itemTypeEnd - num34);
					itemTypeEnd = itemTypeStart;
					float y10 = viewBounds.center.y;
					float y11 = viewBounds.extents.y;
					float y12 = contentBounds.center.y;
					float y13 = contentBounds.extents.y;
					float num35 = contentSpacing;
					int num38;
					if ((uint)totalCount >> 31 << 31 != 0)
					{
						int num36;
						if ((float)global::System.Math.Floor((y10 - y11 - (y12 + y13)) / ((num + num - num33 * (float)(currentLines3 + -1)) / (float)currentLines4 + num35)) == float.PositiveInfinity)
						{
							num36 = int.MinValue;
						}
						else
						{
							float num37 = (float)global::System.Math.Floor((y10 - y11 - (y12 + y13)) / ((num + num - num33 * (float)(currentLines3 + -1)) / (float)currentLines4 + num35));
							num36 = ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
						}
						num38 = num36;
					}
					else
					{
						int num39 = itemTypeStart;
						int num40 = contentConstraintCount;
						int num41 = num39;
						int num42 = num40;
						int num43;
						if ((float)global::System.Math.Floor((y10 - y11 - (y12 + y13)) / ((num + num - num33 * (float)(currentLines3 + -1)) / (float)currentLines4 + num35)) == float.PositiveInfinity)
						{
							num43 = int.MinValue;
						}
						else
						{
							float num44 = (float)global::System.Math.Floor((y10 - y11 - (y12 + y13)) / ((num + num - num33 * (float)(currentLines3 + -1)) / (float)currentLines4 + num35));
							num43 = ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
						}
						if ((uint)(num41 - num42 * num43) >> 31 << 31 == 0)
						{
							int num45;
							if ((float)global::System.Math.Floor((y10 - y11 - (y12 + y13)) / ((num + num - num33 * (float)(currentLines3 + -1)) / (float)currentLines4 + num35)) == float.PositiveInfinity)
							{
								num45 = int.MinValue;
							}
							else
							{
								float num46 = (float)global::System.Math.Floor((y10 - y11 - (y12 + y13)) / ((num + num - num33 * (float)(currentLines3 + -1)) / (float)currentLines4 + num35));
								num45 = ((num46 == num46) ? ((!(num46 < 2.1474836E+09f)) ? int.MaxValue : ((num46 > -2.1474836E+09f) ? ((int)num46) : int.MinValue)) : 0);
							}
							num38 = num45;
						}
						else
						{
							int num47 = itemTypeStart;
							int num48 = contentConstraintCount;
							int num49;
							if ((float)global::System.Math.Floor((float)num47 / (float)num48) == float.PositiveInfinity)
							{
								num49 = int.MinValue;
							}
							else
							{
								float num50 = (float)global::System.Math.Floor((float)num47 / (float)num48);
								num49 = ((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0);
							}
							num38 = num49;
						}
					}
					int num51 = itemTypeStart - contentConstraintCount * num38;
					int num52 = totalCount;
					itemTypeStart = num51;
					itemTypeEnd = (((uint)num52 >> 31 << 31 == 0) ? (itemTypeStart = num51 & ~((int)((uint)num51 >> 31 << 31) >> 31)) : num51);
					float num53 = contentSpacing;
					global::UnityEngine.RectTransform rectTransform2 = m_Content;
					global::UnityEngine.Vector2 anchoredPosition2 = rectTransform2.anchoredPosition;
					bool flag3 = reverseDirection;
					rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition2.x + 0f,
						y = anchoredPosition2.y + (((num + num - num33 * (float)(currentLines3 + -1)) / (float)currentLines4 + num53) * (float)num38 + (flag3 ? (num + num) : 0f))
					};
					float x2 = contentBounds.center.x;
					float y14 = contentBounds.center.y;
					float z2 = contentBounds.center.z;
					contentBounds.center = new global::UnityEngine.Vector3
					{
						x = x2 + 0f,
						y = (num + num) * 0.5f + ((num + num - num33 * (float)(currentLines3 + -1)) / (float)currentLines4 + num53) * (float)num38 + y14,
						z = 0f + z2
					};
					y2 = contentBounds.center.y;
					float x3 = global::UnityEngine.Vector3.zero.x;
					float y15 = global::UnityEngine.Vector3.zero.y;
					float z3 = global::UnityEngine.Vector3.zero.z;
					contentBounds.extents = new global::UnityEngine.Vector3
					{
						x = x3 * 0.5f,
						y = y15 * 0.5f,
						z = z3 * 0.5f
					};
					num31 = viewBounds.center.y - viewBounds.extents.y;
					num = y15 * 0.5f;
					flag = true;
					num5 = 1;
				}
			}
			if (num31 < y2 - num + m_ContentBottomPadding)
			{
				float num54 = NewItemAtEnd();
				if (num54 > 0f)
				{
					while (viewBounds.center.y - viewBounds.extents.y < contentBounds.center.y - contentBounds.extents.y + m_ContentBottomPadding - num54)
					{
						float num55 = NewItemAtEnd();
						if (!(num55 > 0f))
						{
							num54 += num55;
							break;
						}
						num54 += num55;
					}
				}
				if (num54 > 0f)
				{
					flag = true;
					num5 = 1;
				}
			}
			if (viewBounds.center.y + viewBounds.extents.y > contentBounds.center.y + contentBounds.extents.y - m_ContentTopPadding)
			{
				float num56 = NewItemAtStart();
				if (num56 > 0f)
				{
					while (viewBounds.center.y + viewBounds.extents.y > num56 + (contentBounds.center.y + contentBounds.extents.y - m_ContentTopPadding))
					{
						float num57 = NewItemAtStart();
						if (!(num57 > 0f))
						{
							num56 += num57;
							break;
						}
						num56 += num57;
					}
				}
				if (num56 > 0f)
				{
					flag = true;
					num5 = 1;
				}
			}
			if (viewBounds.center.y - viewBounds.extents.y > contentBounds.center.y - contentBounds.extents.y + threshold + m_ContentBottomPadding)
			{
				float num58 = DeleteItemAtEnd();
				if (num58 > 0f)
				{
					while (viewBounds.center.y - viewBounds.extents.y > num58 + (contentBounds.center.y - contentBounds.extents.y + threshold + m_ContentBottomPadding))
					{
						float num59 = DeleteItemAtEnd();
						if (!(num59 > 0f))
						{
							num58 += num59;
							break;
						}
						num58 += num59;
					}
				}
				if (num58 > 0f)
				{
					flag = true;
					num5 = 1;
				}
			}
			if (viewBounds.center.y + viewBounds.extents.y < contentBounds.center.y + contentBounds.extents.y - threshold - m_ContentTopPadding)
			{
				float num60 = DeleteItemAtStart();
				if (num60 > 0f)
				{
					while (viewBounds.center.y + viewBounds.extents.y < contentBounds.center.y + contentBounds.extents.y - threshold - m_ContentTopPadding - num60)
					{
						float num61 = DeleteItemAtStart();
						if (!(num61 > 0f))
						{
							num60 += num61;
							break;
						}
						num60 += num61;
					}
				}
				if (flag || num60 > 0f)
				{
					goto IL_1a63;
				}
			}
			else if (num5 != 0)
			{
				goto IL_1a63;
			}
			return false;
			IL_1a63:
			ClearTempPool();
			return true;
		}
	}
}
