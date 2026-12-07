using System;

namespace UnityEngine.UI
{
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.AddComponentMenu("UI/Loop Horizontal Scroll Rect(MultiPrefab)", 52)]
	public class LoopHorizontalScrollRectMulti : LoopScrollRectMulti
	{
		protected override float GetSize(global::UnityEngine.RectTransform item, bool includeSpacing)
		{
			return ((includeSpacing ? contentSpacing : 0f) + ((!(m_GridLayout != null)) ? LayoutUtility.GetPreferredWidth(item) : m_GridLayout.cellSize.x)) * m_Content.localScale.x;
		}

		protected override float GetDimension(global::UnityEngine.Vector2 vector)
		{
			return -vector.x;
		}

		protected override float GetAbsDimension(global::UnityEngine.Vector2 vector)
		{
			return vector.x;
		}

		public override global::UnityEngine.Vector2 GetVector(float value)
		{
			return new global::UnityEngine.Vector2
			{
				x = -value
			};
		}

		protected override void Awake()
		{
			direction = LoopScrollRectDirection.Horizontal;
			base.Awake();
			if ((bool)m_Content)
			{
				GridLayoutGroup component = m_Content.GetComponent<GridLayoutGroup>();
				if (component != null && component.constraint != GridLayoutGroup.Constraint.FixedRowCount)
				{
					global::UnityEngine.Debug.LogError("[LoopScrollRect] unsupported GridLayoutGroup constraint");
				}
			}
		}

		protected override bool UpdateItems(ref global::UnityEngine.Bounds viewBounds, ref global::UnityEngine.Bounds contentBounds)
		{
			float x = viewBounds.extents.x;
			float x2 = contentBounds.center.x;
			float num = contentBounds.extents.x;
			float x3 = viewBounds.center.x;
			float num3;
			bool flag;
			int num4;
			if (x + x < x2 - num - (x + x3))
			{
				int num2 = itemTypeStart;
				if (itemTypeEnd <= num2)
				{
					num3 = x + x;
					flag = false;
					num4 = 0;
				}
				else
				{
					float num5 = contentSpacing;
					int currentLines = CurrentLines;
					int currentLines2 = CurrentLines;
					int num6 = itemTypeStart;
					ReturnToTempPool(fromStart: false, itemTypeEnd - num6);
					itemTypeEnd = itemTypeStart;
					float x4 = contentBounds.center.x;
					float x5 = contentBounds.extents.x;
					float x6 = viewBounds.center.x;
					float x7 = viewBounds.extents.x;
					float num7 = contentSpacing;
					int num10;
					if ((uint)totalCount >> 31 << 31 != 0)
					{
						int num8;
						if ((float)global::System.Math.Floor((x4 - x5 - (x6 + x7)) / ((num + num - num5 * (float)(currentLines + -1)) / (float)currentLines2 + num7)) == float.PositiveInfinity)
						{
							num8 = int.MinValue;
						}
						else
						{
							float num9 = (float)global::System.Math.Floor((x4 - x5 - (x6 + x7)) / ((num + num - num5 * (float)(currentLines + -1)) / (float)currentLines2 + num7));
							num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
						}
						num10 = num8;
					}
					else
					{
						int num11 = itemTypeStart;
						int num12 = contentConstraintCount;
						int num13 = num11;
						int num14 = num12;
						int num15;
						if ((float)global::System.Math.Floor((x4 - x5 - (x6 + x7)) / ((num + num - num5 * (float)(currentLines + -1)) / (float)currentLines2 + num7)) == float.PositiveInfinity)
						{
							num15 = int.MinValue;
						}
						else
						{
							float num16 = (float)global::System.Math.Floor((x4 - x5 - (x6 + x7)) / ((num + num - num5 * (float)(currentLines + -1)) / (float)currentLines2 + num7));
							num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
						}
						if ((uint)(num13 - num14 * num15) >> 31 << 31 == 0)
						{
							int num17;
							if ((float)global::System.Math.Floor((x4 - x5 - (x6 + x7)) / ((num + num - num5 * (float)(currentLines + -1)) / (float)currentLines2 + num7)) == float.PositiveInfinity)
							{
								num17 = int.MinValue;
							}
							else
							{
								float num18 = (float)global::System.Math.Floor((x4 - x5 - (x6 + x7)) / ((num + num - num5 * (float)(currentLines + -1)) / (float)currentLines2 + num7));
								num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
							}
							num10 = num17;
						}
						else
						{
							int num19 = itemTypeStart;
							int num20 = contentConstraintCount;
							int num21;
							if ((float)global::System.Math.Floor((float)num19 / (float)num20) == float.PositiveInfinity)
							{
								num21 = int.MinValue;
							}
							else
							{
								float num22 = (float)global::System.Math.Floor((float)num19 / (float)num20);
								num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
							}
							num10 = num21;
						}
					}
					int num23 = itemTypeStart - contentConstraintCount * num10;
					int num24 = totalCount;
					itemTypeStart = num23;
					itemTypeEnd = (((uint)num24 >> 31 << 31 == 0) ? (itemTypeStart = num23 & ~((int)((uint)num23 >> 31 << 31) >> 31)) : num23);
					float num25 = contentSpacing;
					global::UnityEngine.RectTransform rectTransform = m_Content;
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					bool flag2 = reverseDirection;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x - (((num + num - num5 * (float)(currentLines + -1)) / (float)currentLines2 + num25) * (float)num10 + (flag2 ? (num + num) : 0f)),
						y = anchoredPosition.y
					};
					float x8 = contentBounds.center.x;
					global::UnityEngine.Vector3 center = contentBounds.center;
					center.x = x8 - ((num + num) * 0.5f + ((num + num - num5 * (float)(currentLines + -1)) / (float)currentLines2 + num25) * (float)num10);
					contentBounds.center = center;
					x2 = contentBounds.center.x;
					float x9 = global::UnityEngine.Vector3.zero.x;
					float y = global::UnityEngine.Vector3.zero.y;
					float z = global::UnityEngine.Vector3.zero.z;
					contentBounds.extents = new global::UnityEngine.Vector3
					{
						x = x9 * 0.5f,
						y = y * 0.5f,
						z = z * 0.5f
					};
					x = viewBounds.extents.x;
					x3 = viewBounds.center.x;
					num = x9 * 0.5f;
					num3 = x + x;
					flag = true;
					num4 = 1;
				}
			}
			else
			{
				num3 = x + x;
				flag = false;
				num4 = 0;
			}
			float num26;
			if (!(x3 - x - (x2 + num) > num3))
			{
				num26 = x2 + num;
			}
			else
			{
				int num27 = itemTypeStart;
				int num28 = itemTypeEnd;
				if (num27 >= num28)
				{
					num26 = x2 + num;
				}
				else
				{
					int num29 = totalCount;
					int num39;
					bool flag4;
					if ((uint)num29 >> 31 << 31 == 0)
					{
						int num30 = num29 + (num27 - num28);
						num30 &= ~((int)((uint)num30 >> 31 << 31) >> 31);
						int num31 = contentConstraintCount;
						int num32 = contentConstraintCount;
						num = contentBounds.extents.x;
						int num33 = num30;
						int num34 = num31;
						int num35 = num33;
						bool flag3 = (uint)(num34 switch
						{
							0 => 0, 
							-1 => -num35, 
							_ => num35 / num34, 
						} * num32) >> 31 != 0;
						int num36 = num30;
						int num37 = num31;
						int num38 = num36;
						num39 = num37 switch
						{
							0 => 0, 
							-1 => -num38, 
							_ => num38 / num37, 
						} * num32;
						flag4 = flag3;
					}
					else
					{
						flag4 = true;
						num39 = -1;
					}
					float num40 = contentSpacing;
					int currentLines3 = CurrentLines;
					int currentLines4 = CurrentLines;
					int num41 = itemTypeStart;
					ReturnToTempPool(fromStart: true, itemTypeEnd - num41);
					itemTypeStart = itemTypeEnd;
					float x10 = viewBounds.center.x;
					float x11 = viewBounds.extents.x;
					float x12 = contentBounds.center.x;
					float x13 = contentBounds.extents.x;
					float num42 = contentSpacing;
					int num45;
					if (flag4)
					{
						int num43;
						if ((float)global::System.Math.Floor((x10 - x11 - (x12 + x13)) / ((num + num - num40 * (float)(currentLines3 + -1)) / (float)currentLines4 + num42)) == float.PositiveInfinity)
						{
							num43 = int.MinValue;
						}
						else
						{
							float num44 = (float)global::System.Math.Floor((x10 - x11 - (x12 + x13)) / ((num + num - num40 * (float)(currentLines3 + -1)) / (float)currentLines4 + num42));
							num43 = ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
						}
						num45 = num43;
					}
					else
					{
						int num46 = itemTypeStart;
						int num47 = contentConstraintCount;
						int num48 = num46;
						int num49 = num47;
						int num50;
						if ((float)global::System.Math.Floor((x10 - x11 - (x12 + x13)) / ((num + num - num40 * (float)(currentLines3 + -1)) / (float)currentLines4 + num42)) == float.PositiveInfinity)
						{
							num50 = int.MinValue;
						}
						else
						{
							float num51 = (float)global::System.Math.Floor((x10 - x11 - (x12 + x13)) / ((num + num - num40 * (float)(currentLines3 + -1)) / (float)currentLines4 + num42));
							num50 = ((num51 == num51) ? ((!(num51 < 2.1474836E+09f)) ? int.MaxValue : ((num51 > -2.1474836E+09f) ? ((int)num51) : int.MinValue)) : 0);
						}
						if (num48 + num49 * num50 <= num39)
						{
							int num52;
							if ((float)global::System.Math.Floor((x10 - x11 - (x12 + x13)) / ((num + num - num40 * (float)(currentLines3 + -1)) / (float)currentLines4 + num42)) == float.PositiveInfinity)
							{
								num52 = int.MinValue;
							}
							else
							{
								float num53 = (float)global::System.Math.Floor((x10 - x11 - (x12 + x13)) / ((num + num - num40 * (float)(currentLines3 + -1)) / (float)currentLines4 + num42));
								num52 = ((num53 == num53) ? ((!(num53 < 2.1474836E+09f)) ? int.MaxValue : ((num53 > -2.1474836E+09f) ? ((int)num53) : int.MinValue)) : 0);
							}
							num45 = num52;
						}
						else
						{
							int num54 = itemTypeStart;
							int num55 = contentConstraintCount;
							int num56;
							if ((float)global::System.Math.Floor((float)(num39 - num54) / (float)num55) == float.PositiveInfinity)
							{
								num56 = int.MinValue;
							}
							else
							{
								float num57 = (float)global::System.Math.Floor((float)(num39 - num54) / (float)num55);
								num56 = ((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0);
							}
							num45 = num56;
						}
					}
					int num58 = itemTypeStart + contentConstraintCount * num45;
					int num59 = totalCount;
					itemTypeStart = num58;
					itemTypeEnd = (((uint)num59 >> 31 << 31 == 0) ? (itemTypeStart = num58 & ~((int)((uint)num58 >> 31 << 31) >> 31)) : num58);
					float num60 = contentSpacing;
					global::UnityEngine.RectTransform rectTransform2 = m_Content;
					global::UnityEngine.Vector2 anchoredPosition2 = rectTransform2.anchoredPosition;
					bool flag5 = reverseDirection;
					rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition2.x + (((num + num - num40 * (float)(currentLines3 + -1)) / (float)currentLines4 + num60) * (float)num45 + (flag5 ? 0f : (num + num))),
						y = anchoredPosition2.y + 0f
					};
					float x14 = contentBounds.center.x;
					float y2 = contentBounds.center.y;
					float z2 = contentBounds.center.z;
					contentBounds.center = new global::UnityEngine.Vector3
					{
						x = (num + num) * 0.5f + ((num + num - num40 * (float)(currentLines3 + -1)) / (float)currentLines4 + num60) * (float)num45 + x14,
						y = 0f + y2,
						z = z2 + 0f
					};
					float x15 = contentBounds.center.x;
					float x16 = global::UnityEngine.Vector3.zero.x;
					float y3 = global::UnityEngine.Vector3.zero.y;
					float z3 = global::UnityEngine.Vector3.zero.z;
					contentBounds.extents = new global::UnityEngine.Vector3
					{
						x = x16 * 0.5f,
						y = y3 * 0.5f,
						z = z3 * 0.5f
					};
					x3 = viewBounds.center.x;
					x = viewBounds.extents.x;
					num26 = x15 + x16 * 0.5f;
					flag = true;
					num4 = 1;
				}
			}
			if (x3 + x > num26 - m_ContentRightPadding)
			{
				float num61 = NewItemAtEnd();
				if (num61 > 0f)
				{
					while (viewBounds.center.x + viewBounds.extents.x > num61 + (contentBounds.center.x + contentBounds.extents.x - m_ContentRightPadding))
					{
						float num62 = NewItemAtEnd();
						if (!(num62 > 0f))
						{
							num61 += num62;
							break;
						}
						num61 += num62;
					}
				}
				if (num61 > 0f)
				{
					flag = true;
					num4 = 1;
				}
			}
			if (viewBounds.center.x - viewBounds.extents.x < contentBounds.center.x - contentBounds.extents.x + m_ContentLeftPadding)
			{
				float num63 = NewItemAtStart();
				if (num63 > 0f)
				{
					while (viewBounds.center.x - viewBounds.extents.x < contentBounds.center.x - contentBounds.extents.x + m_ContentLeftPadding - num63)
					{
						float num64 = NewItemAtStart();
						if (!(num64 > 0f))
						{
							num63 += num64;
							break;
						}
						num63 += num64;
					}
				}
				if (num63 > 0f)
				{
					flag = true;
					num4 = 1;
				}
			}
			if (viewBounds.center.x + viewBounds.extents.x < contentBounds.center.x + contentBounds.extents.x - threshold - m_ContentRightPadding)
			{
				float num65 = DeleteItemAtEnd();
				if (num65 > 0f)
				{
					while (viewBounds.center.x + viewBounds.extents.x < contentBounds.center.x + contentBounds.extents.x - threshold - m_ContentRightPadding - num65)
					{
						float num66 = DeleteItemAtEnd();
						if (!(num66 > 0f))
						{
							num65 += num66;
							break;
						}
						num65 += num66;
					}
				}
				if (num65 > 0f)
				{
					flag = true;
					num4 = 1;
				}
			}
			if (viewBounds.center.x - viewBounds.extents.x > contentBounds.center.x - contentBounds.extents.x + threshold + m_ContentLeftPadding)
			{
				float num67 = DeleteItemAtStart();
				if (num67 > 0f)
				{
					while (viewBounds.center.x - viewBounds.extents.x > num67 + (contentBounds.center.x - contentBounds.extents.x + threshold + m_ContentLeftPadding))
					{
						float num68 = DeleteItemAtStart();
						if (!(num68 > 0f))
						{
							num67 += num68;
							break;
						}
						num67 += num68;
					}
				}
				if (flag || num67 > 0f)
				{
					goto IL_1ade;
				}
			}
			else if (num4 != 0)
			{
				goto IL_1ade;
			}
			return false;
			IL_1ade:
			ClearTempPool();
			return true;
		}
	}
}
