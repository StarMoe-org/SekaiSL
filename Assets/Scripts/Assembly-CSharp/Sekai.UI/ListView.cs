using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	public class ListView : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IEndDragHandler
	{
		private delegate void SetListViewItem(ListViewItem listViewItem, int dataIndex);

		[global::UnityEngine.SerializeField]
		protected CustomScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private float horizontalSpacing;

		[global::UnityEngine.SerializeField]
		protected float verticalSpacing;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectOffset padding;

		[global::UnityEngine.SerializeField]
		private int rowCount = 1;

		[global::UnityEngine.SerializeField]
		protected int columnCount = 1;

		[global::UnityEngine.SerializeField]
		private bool snap;

		[global::UnityEngine.SerializeField]
		protected float snapSpeed = 500f;

		[global::UnityEngine.SerializeField]
		private bool offSnapTypeCalc;

		private global::UnityEngine.Vector2 beginDragPos;

		private global::System.Collections.IEnumerator snapCoroutine;

		private float snapTargetPosOffset;

		protected float currectSnapPosOffset;

		[global::UnityEngine.SerializeField]
		private ListViewItem listViewItemPrefab;

		protected global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> listViewItems = new global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem>();

		protected int firstIndexNow;

		protected float oneViewItemSizeX;

		protected float oneViewItemSizeY;

		protected int dataNum;

		private SetListViewItem setListViewItem;

		private global::UnityEngine.MonoBehaviour coroutineExecutor;

		private bool _isFastMode;

		public float HorizontalSpacing
		{
			get
			{
				return horizontalSpacing;
			}
			set
			{
				horizontalSpacing = value;
			}
		}

		public float VerticalSpacing
		{
			get
			{
				return verticalSpacing;
			}
			set
			{
				verticalSpacing = value;
			}
		}

		public ListViewItem ListViewItemPrefab
		{
			get
			{
				return listViewItemPrefab;
			}
			set
			{
				listViewItemPrefab = value;
			}
		}

		protected int needViewItemNum { get; set; }

		public global::System.Action<global::Sekai.UI.ListViewItem> OnInstantiate { get; set; }

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCell { get; set; }

		public global::System.Action OnExecuteSnapStart { get; set; }

		public global::System.Action OnExecuteSnapEnd { get; set; }

		public global::UnityEngine.MonoBehaviour CoroutineExecutor
		{
			get
			{
				if (coroutineExecutor == null)
				{
					coroutineExecutor = this;
				}
				return coroutineExecutor;
			}
			set
			{
				coroutineExecutor = value;
			}
		}

		public CustomScrollRect ScrollRect
		{
			get
			{
				return scrollRect;
			}
			set
			{
				scrollRect = value;
			}
		}

		public int DataNum => dataNum;

		public global::UnityEngine.RectOffset Padding
		{
			get
			{
				return padding;
			}
			set
			{
				padding = value;
			}
		}

		public int RowCount
		{
			get
			{
				return rowCount;
			}
			set
			{
				rowCount = value;
			}
		}

		public int ColumnCount
		{
			get
			{
				return columnCount;
			}
			set
			{
				columnCount = value;
			}
		}

		public float SnapTargetPosOffset
		{
			get
			{
				return snapTargetPosOffset;
			}
			set
			{
				snapTargetPosOffset = value;
			}
		}

		public void SetPaddingTargetFittingWidth(global::UnityEngine.RectTransform targetRect)
		{
			global::UnityEngine.Rect rect = scrollRect.viewport.rect;
			global::UnityEngine.Rect rect2 = targetRect.rect;
			global::UnityEngine.RectOffset rectOffset = padding;
			int left;
			if ((rect.width - rect2.width) * 0.5f == float.PositiveInfinity)
			{
				left = int.MinValue;
			}
			else
			{
				float num = (rect.width - rect2.width) * 0.5f;
				left = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			rectOffset.left = left;
			global::UnityEngine.RectOffset rectOffset2 = padding;
			int right;
			if ((rect.width - rect2.width) * 0.5f == float.PositiveInfinity)
			{
				right = int.MinValue;
			}
			else
			{
				float num2 = (rect.width - rect2.width) * 0.5f;
				right = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			rectOffset2.right = right;
		}

		public void SetPaddingTargetFittingHeight(global::UnityEngine.RectTransform targetRect)
		{
			global::UnityEngine.Rect rect = scrollRect.viewport.rect;
			global::UnityEngine.Rect rect2 = targetRect.rect;
			global::UnityEngine.RectOffset rectOffset = padding;
			int top;
			if ((rect.height - rect2.height) * 0.5f == float.PositiveInfinity)
			{
				top = int.MinValue;
			}
			else
			{
				float num = (rect.height - rect2.height) * 0.5f;
				top = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			rectOffset.top = top;
			global::UnityEngine.RectOffset rectOffset2 = padding;
			int bottom;
			if ((rect.height - rect2.height) * 0.5f == float.PositiveInfinity)
			{
				bottom = int.MinValue;
			}
			else
			{
				float num2 = (rect.height - rect2.height) * 0.5f;
				bottom = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			rectOffset2.bottom = bottom;
		}

		public void SetContentFirstIndex(int firstIndex, bool snapSkip = false)
		{
			SetContentPosition(firstIndex);
			ResetScrollRectVelocity();
			SetLoopListView();
			StartSnap(snapSkip);
		}

		private void SetContentPosition(int firstIndex)
		{
			float y;
			float num;
			if (scrollRect.HasMask)
			{
				global::UnityEngine.Vector2 maskSoftness = scrollRect.MaskSoftness;
				float x = maskSoftness.x;
				y = maskSoftness.y;
				num = x;
			}
			else
			{
				num = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
			}
			CustomScrollRect customScrollRect = scrollRect;
			if (customScrollRect.horizontal)
			{
				if (customScrollRect.vertical)
				{
					num = -y;
				}
			}
			else
			{
				num = -y;
			}
			global::UnityEngine.Vector2 contentPosition;
			CustomScrollRect customScrollRect2;
			if (num > 0f)
			{
				contentPosition = GetContentPosition(firstIndex, num * 0.5f);
				customScrollRect2 = scrollRect;
			}
			else
			{
				contentPosition = GetContentPosition(firstIndex);
				customScrollRect2 = scrollRect;
			}
			customScrollRect2.content.anchoredPosition = contentPosition;
		}

		public virtual global::UnityEngine.Vector2 GetContentPosition(int firstIndex, float offsetPos = 0f)
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			float y;
			float x;
			if (horizontal)
			{
				if (vertical)
				{
					goto IL_05ad;
				}
				float num = ((firstIndex == 0) ? ((float)padding.left + offsetPos) : offsetPos);
				global::UnityEngine.RectOffset rectOffset = padding;
				int num2 = rowCount;
				float num3 = oneViewItemSizeX;
				int left = rectOffset.left;
				float contentPosMinHorizontal = GetContentPosMinHorizontal();
				global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
				float num4 = -num3;
				int num5 = firstIndex;
				int num6 = num2;
				int num7 = num5;
				float num17;
				if (!(num + (num4 * (float)(num6 switch
				{
					0 => 0, 
					-1 => -num7, 
					_ => num7 / num6, 
				}) - (float)left) < contentPosMinHorizontal))
				{
					float num8 = -num3;
					int num9 = firstIndex;
					int num10 = num2;
					int num11 = num9;
					float num12 = num + (num8 * (float)(num10 switch
					{
						0 => 0, 
						-1 => -num11, 
						_ => num11 / num10, 
					}) - (float)left);
					float num13 = 0f;
					float num14 = num12;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
				}
				else
				{
					num17 = contentPosMinHorizontal;
				}
				y = anchoredPosition.y;
				x = num17;
			}
			else
			{
				if (!vertical)
				{
					goto IL_05ad;
				}
				float num18;
				if (firstIndex != 0)
				{
					num18 = offsetPos;
				}
				else
				{
					int top = padding.top;
					customScrollRect = scrollRect;
					num18 = offsetPos - (float)top;
				}
				global::UnityEngine.Vector2 anchoredPosition2 = customScrollRect.content.anchoredPosition;
				global::UnityEngine.RectOffset rectOffset2 = padding;
				int num19 = columnCount;
				float num20 = oneViewItemSizeY;
				int top2 = rectOffset2.top;
				float contentPosMaxVertical = GetContentPosMaxVertical();
				float num21 = num18;
				int num22 = firstIndex;
				int num23 = num19;
				int num24 = num22;
				if (num21 + (num20 * (float)(num23 switch
				{
					0 => 0, 
					-1 => -num24, 
					_ => num24 / num23, 
				}) + (float)top2) < 0f)
				{
					float x2 = anchoredPosition2.x;
					y = 0f;
					x = x2;
				}
				else
				{
					float x3 = anchoredPosition2.x;
					float num25 = num18;
					int num26 = firstIndex;
					int num27 = num19;
					int num28 = num26;
					float num29;
					if (num25 + (num20 * (float)(num27 switch
					{
						0 => 0, 
						-1 => -num28, 
						_ => num28 / num27, 
					}) + (float)top2) > contentPosMaxVertical)
					{
						num29 = contentPosMaxVertical;
					}
					else
					{
						float num30 = num18;
						int num31 = firstIndex;
						int num32 = num19;
						int num33 = num31;
						num29 = num30 + (num20 * (float)(num32 switch
						{
							0 => 0, 
							-1 => -num33, 
							_ => num33 / num32, 
						}) + (float)top2);
					}
					y = num29;
					x = x3;
				}
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
			IL_05ad:
			x = global::UnityEngine.Vector2.zero.x;
			y = global::UnityEngine.Vector2.zero.y;
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		public virtual int GetContentFirstIndex()
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			int num2;
			int num3;
			float num4;
			int num5;
			float num7;
			float num8;
			if (horizontal)
			{
				if (!vertical)
				{
					global::UnityEngine.Vector2 anchoredPosition = customScrollRect.content.anchoredPosition;
					int left = padding.left;
					global::UnityEngine.RectOffset rectOffset = padding;
					float num = oneViewItemSizeX;
					num2 = rowCount;
					num3 = rectOffset.left;
					num4 = oneViewItemSizeX;
					num5 = rowCount;
					float num6 = (float)global::System.Math.Floor((-anchoredPosition.x - (float)left) / num);
					num7 = (-anchoredPosition.x - (float)left) / num;
					num8 = num6;
					goto IL_01eb;
				}
			}
			else if (vertical)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = customScrollRect.content.anchoredPosition;
				int top = padding.top;
				global::UnityEngine.RectOffset rectOffset2 = padding;
				float num9 = oneViewItemSizeY;
				num2 = columnCount;
				num3 = rectOffset2.top;
				num4 = oneViewItemSizeY;
				num5 = columnCount;
				float num10 = (float)global::System.Math.Floor((anchoredPosition2.y - (float)top) / num9);
				num7 = (anchoredPosition2.y - (float)top) / num9;
				num8 = num10;
				goto IL_01eb;
			}
			return 0;
			IL_01eb:
			int num11;
			if (num8 == float.PositiveInfinity)
			{
				num11 = int.MinValue;
			}
			else
			{
				float num12 = (float)global::System.Math.Floor(num7);
				num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
			}
			int num13 = num11 * num2;
			int num14 = num5;
			int num15;
			if ((float)global::System.Math.Ceiling((float)num3 / num4) == float.PositiveInfinity)
			{
				num15 = int.MinValue;
			}
			else
			{
				float num16 = (float)global::System.Math.Ceiling((float)num3 / num4);
				num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
			}
			if (num13 < -(num14 * num15))
			{
				int num17 = num5;
				int num18;
				if ((float)global::System.Math.Ceiling((float)num3 / num4) == float.PositiveInfinity)
				{
					num18 = int.MinValue;
				}
				else
				{
					float num19 = (float)global::System.Math.Ceiling((float)num3 / num4);
					num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
				}
				return -(num17 * num18);
			}
			int num20 = dataNum;
			int num21;
			if (num8 == float.PositiveInfinity)
			{
				num21 = int.MinValue;
			}
			else
			{
				float num22 = (float)global::System.Math.Floor(num7);
				num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
			}
			int result;
			if (num21 * num2 > num20)
			{
				result = num20;
			}
			else
			{
				int num23;
				if (num8 == float.PositiveInfinity)
				{
					num23 = int.MinValue;
				}
				else
				{
					float num24 = (float)global::System.Math.Floor(num7);
					num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
				}
				result = num23 * num2;
			}
			return result;
		}

		public virtual int GetContentCenterIndex(float offsetPos = 0f)
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			int num2;
			int num3;
			float num4;
			int num5;
			float num7;
			float num8;
			if (horizontal)
			{
				if (!vertical)
				{
					global::UnityEngine.Vector2 anchoredPosition = customScrollRect.content.anchoredPosition;
					int left = padding.left;
					global::UnityEngine.Rect rect = (scrollRect.transform as global::UnityEngine.RectTransform).rect;
					global::UnityEngine.RectOffset rectOffset = padding;
					float num = oneViewItemSizeX;
					num2 = rowCount;
					num3 = rectOffset.left;
					num4 = oneViewItemSizeX;
					num5 = rowCount;
					float num6 = (float)global::System.Math.Floor((-anchoredPosition.x - (float)left + offsetPos + rect.width * 0.5f) / num);
					num7 = (-anchoredPosition.x - (float)left + offsetPos + rect.width * 0.5f) / num;
					num8 = num6;
					goto IL_029d;
				}
			}
			else if (vertical)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = customScrollRect.content.anchoredPosition;
				int top = padding.top;
				global::UnityEngine.Rect rect2 = (scrollRect.transform as global::UnityEngine.RectTransform).rect;
				global::UnityEngine.RectOffset rectOffset2 = padding;
				float num9 = oneViewItemSizeY;
				num2 = columnCount;
				num3 = rectOffset2.top;
				num4 = oneViewItemSizeY;
				num5 = columnCount;
				float num10 = (float)global::System.Math.Floor((anchoredPosition2.y - (float)top + offsetPos + rect2.height * 0.5f) / num9);
				num7 = (anchoredPosition2.y - (float)top + offsetPos + rect2.height * 0.5f) / num9;
				num8 = num10;
				goto IL_029d;
			}
			return 0;
			IL_029d:
			int num11;
			if (num8 == float.PositiveInfinity)
			{
				num11 = int.MinValue;
			}
			else
			{
				float num12 = (float)global::System.Math.Floor(num7);
				num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
			}
			int num13 = num11 * num2;
			int num14 = num5;
			int num15;
			if ((float)global::System.Math.Ceiling((float)num3 / num4) == float.PositiveInfinity)
			{
				num15 = int.MinValue;
			}
			else
			{
				float num16 = (float)global::System.Math.Ceiling((float)num3 / num4);
				num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
			}
			if (num13 < -(num14 * num15))
			{
				int num17 = num5;
				int num18;
				if ((float)global::System.Math.Ceiling((float)num3 / num4) == float.PositiveInfinity)
				{
					num18 = int.MinValue;
				}
				else
				{
					float num19 = (float)global::System.Math.Ceiling((float)num3 / num4);
					num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
				}
				return -(num17 * num18);
			}
			int num20 = dataNum;
			int num21;
			if (num8 == float.PositiveInfinity)
			{
				num21 = int.MinValue;
			}
			else
			{
				float num22 = (float)global::System.Math.Floor(num7);
				num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
			}
			int result;
			if (num21 * num2 > num20)
			{
				result = num20;
			}
			else
			{
				int num23;
				if (num8 == float.PositiveInfinity)
				{
					num23 = int.MinValue;
				}
				else
				{
					float num24 = (float)global::System.Math.Floor(num7);
					num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
				}
				result = num23 * num2;
			}
			return result;
		}

		private void SetListViewData()
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			if (horizontal)
			{
				if (!vertical)
				{
					needViewItemNum = GetNeedViewItemNumHorizontal();
					setListViewItem = SetListViewItemHorizontal;
					if (rowCount <= 0)
					{
						rowCount = 1;
					}
				}
			}
			else if (vertical)
			{
				needViewItemNum = GetNeedViewItemNumVertical();
				setListViewItem = SetListViewItemVertical;
				if (columnCount <= 0)
				{
					columnCount = 1;
				}
			}
		}

		public void SetContentPosition(global::UnityEngine.Vector2 pos, bool snapSkip = false)
		{
			scrollRect.content.anchoredPosition = pos;
			ResetScrollRectVelocity();
			SetLoopListView();
			StartSnap(snapSkip);
		}

		public global::UnityEngine.Vector2 GetContentPosition()
		{
			return scrollRect.content.anchoredPosition;
		}

		public global::UnityEngine.Vector2 GetContentSizeDelta()
		{
			return scrollRect.content.sizeDelta;
		}

		public void SetClampPosition(bool snapSkip = false)
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			if (horizontal)
			{
				if (!vertical)
				{
					global::UnityEngine.RectTransform content = customScrollRect.content;
					global::UnityEngine.Vector2 anchoredPosition = content.anchoredPosition;
					float contentPosMinHorizontal = GetContentPosMinHorizontal();
					global::UnityEngine.Vector2 anchoredPosition2 = scrollRect.content.anchoredPosition;
					float num5;
					if (!(anchoredPosition.x < contentPosMinHorizontal))
					{
						float x = anchoredPosition.x;
						float num = 0f;
						float num2 = x;
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
						uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						num5 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
					}
					else
					{
						num5 = contentPosMinHorizontal;
					}
					float y = anchoredPosition2.y;
					float x2 = num5;
					content.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x2,
						y = y
					};
				}
			}
			else if (vertical)
			{
				global::UnityEngine.RectTransform content = customScrollRect.content;
				global::UnityEngine.Vector2 anchoredPosition3 = content.anchoredPosition;
				global::UnityEngine.Vector2 anchoredPosition4 = scrollRect.content.anchoredPosition;
				float contentPosMaxVertical = GetContentPosMaxVertical();
				float x3 = anchoredPosition3.x;
				float y = ((anchoredPosition4.y < 0f) ? 0f : ((!(anchoredPosition4.y > contentPosMaxVertical)) ? anchoredPosition4.y : contentPosMaxVertical));
				float x2 = x3;
				content.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x2,
					y = y
				};
			}
			ResetScrollRectVelocity();
			SetLoopListView();
			StartSnap(snapSkip);
		}

		private void SetContentSize()
		{
			CustomScrollRect customScrollRect = scrollRect;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			if (horizontal)
			{
				if (!vertical)
				{
					global::UnityEngine.RectOffset rectOffset = padding;
					int num = dataNum;
					int num2 = rowCount;
					float num3 = oneViewItemSizeX;
					int left = rectOffset.left;
					int right = padding.right;
					float x;
					if (!((float)global::System.Math.Ceiling((float)num / (float)num2) > 0f))
					{
						x = num3 * (float)global::System.Math.Ceiling((float)num / (float)num2) + (float)left + (float)right;
					}
					else
					{
						float num4 = horizontalSpacing;
						x = num3 * (float)global::System.Math.Ceiling((float)num / (float)num2) + (float)left + (float)right - num4;
					}
					global::UnityEngine.RectTransform content = scrollRect.content;
					float y = 0f;
					content.sizeDelta = new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
			}
			else if (vertical)
			{
				global::UnityEngine.RectOffset rectOffset2 = padding;
				int num5 = dataNum;
				int num6 = columnCount;
				float num7 = oneViewItemSizeY;
				int top = rectOffset2.top;
				int bottom = padding.bottom;
				float y;
				if (!((float)global::System.Math.Ceiling((float)num5 / (float)num6) > 0f))
				{
					y = num7 * (float)global::System.Math.Ceiling((float)num5 / (float)num6) + (float)top + (float)bottom;
				}
				else
				{
					float num8 = verticalSpacing;
					y = num7 * (float)global::System.Math.Ceiling((float)num5 / (float)num6) + (float)top + (float)bottom - num8;
				}
				global::UnityEngine.RectTransform content = scrollRect.content;
				float x = 0f;
				content.sizeDelta = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
			UpdateEnabledScroll();
		}

		protected void UpdateEnabledScroll()
		{
			global::Sekai.UIUtility.UpdateEnalbeScroll(scrollRect);
		}

		public bool EnableScroll()
		{
			return scrollRect.enabled;
		}

		protected void ResetScrollRectVelocity()
		{
			scrollRect.velocity = global::UnityEngine.Vector2.zero;
		}

		public void CreateViewItem(int dataNum, bool isSnap = true, bool isFastMode = false, bool isSetFirstIndex = true)
		{
			ListViewItem listViewItem = listViewItemPrefab;
			_isFastMode = isFastMode;
			this.dataNum = dataNum;
			float num = horizontalSpacing;
			float num2 = verticalSpacing;
			float sizeX = listViewItem.SizeX;
			float sizeY = listViewItem.SizeY;
			oneViewItemSizeX = num + sizeX;
			oneViewItemSizeY = num2 + sizeY;
			Initialize();
			SetContentSize();
			SetListViewData();
			CheckData();
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			int count = list.Count;
			int num3 = needViewItemNum;
			if (count != 0)
			{
				if (count == num3)
				{
					if (count >= 1)
					{
						int num4 = 1;
						while (true)
						{
							if (!list[num4 + -1].gameObject.activeSelf)
							{
								listViewItems[num4 + -1].gameObject.SetActive(value: true);
							}
							if (num4 >= needViewItemNum)
							{
								break;
							}
							list = listViewItems;
							num4++;
						}
					}
				}
				else if (count < num3)
				{
					if (num3 >= 1)
					{
						int num5 = 0;
						while (true)
						{
							if (num5 < count)
							{
								if (!list[num5].gameObject.activeSelf)
								{
									listViewItems[num5].gameObject.SetActive(value: true);
								}
							}
							else
							{
								list.Add(global::CP.GameObjectUtility.Instantiate(listViewItemPrefab.gameObject, scrollRect.content).GetComponent<ListViewItem>());
								OnInstantiateCallback(listViewItems[num5]);
							}
							if (num5 + 1 >= needViewItemNum)
							{
								break;
							}
							list = listViewItems;
							num5++;
						}
					}
				}
				else
				{
					if (num3 >= 1)
					{
						int num6 = 1;
						while (true)
						{
							if (!list[num6 + -1].gameObject.activeSelf)
							{
								listViewItems[num6 + -1].gameObject.SetActive(value: true);
							}
							num3 = needViewItemNum;
							if (num6 >= num3)
							{
								break;
							}
							list = listViewItems;
							num6++;
						}
					}
					if (num3 < count)
					{
						while (true)
						{
							if (listViewItems[num3].gameObject.activeSelf)
							{
								listViewItems[num3].gameObject.SetActive(value: false);
							}
							if (count == num3 + 1)
							{
								break;
							}
							num3++;
						}
					}
				}
			}
			else if (num3 >= 1)
			{
				ListViewItem listViewItem2 = listViewItemPrefab;
				int num7 = 1;
				while (true)
				{
					list.Add(global::CP.GameObjectUtility.Instantiate(listViewItem2.gameObject, scrollRect.content).GetComponent<ListViewItem>());
					OnInstantiateCallback(listViewItems[num7 + -1]);
					if (num7 >= needViewItemNum)
					{
						break;
					}
					listViewItem2 = listViewItemPrefab;
					list = listViewItems;
					num7++;
				}
			}
			RefreshListViewItemAll(isSetFirstIndex);
			if (isSnap)
			{
				StartSnap();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateViewItemAsync(int dataCount, int frameCount, global::System.Threading.CancellationToken ctx, bool isSnap = false)
		{
			ListViewItem listViewItem = listViewItemPrefab;
			dataNum = dataCount;
			float num = horizontalSpacing;
			float num2 = verticalSpacing;
			float sizeX = listViewItem.SizeX;
			float sizeY = listViewItem.SizeY;
			oneViewItemSizeX = num + sizeX;
			oneViewItemSizeY = num2 + sizeY;
			Initialize();
			SetContentSize();
			SetListViewData();
			CheckData();
			int count = listViewItems.Count;
			int oldNum = count;
			int num3 = needViewItemNum;
			int createdPerIteration = 0;
			int i = 0;
			int num4 = num3;
			int num5 = frameCount;
			int num6 = num4;
			int instancePerFrame = num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			};
			int num7 = 0;
			int num8;
			int num9;
			while (true)
			{
				num8 = needViewItemNum;
				num9 = oldNum;
				if (num7 >= num8)
				{
					break;
				}
				global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
				if (num7 < num9)
				{
					list[num7].gameObject.SetActive(value: true);
				}
				else
				{
					list.Add(global::CP.GameObjectUtility.Instantiate<ListViewItem>(listViewItemPrefab.gameObject, scrollRect.content));
					OnInstantiateCallback(listViewItems[i]);
				}
				global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list2 = listViewItems;
				setListViewItem(list2[i], i);
				int num10 = instancePerFrame;
				int num11 = createdPerIteration;
				createdPerIteration = num11 + 1;
				if (num10 <= num11 + 1)
				{
					createdPerIteration = 0;
					await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ctx);
				}
				int num12 = i;
				i = num12 + 1;
				num7 = num12 + 1;
			}
			while (num9 > num8)
			{
				listViewItems[num9 + -1].gameObject.SetActive(value: false);
				int num13 = oldNum;
				oldNum = num13 + -1;
				num8 = needViewItemNum;
				num9 = num13 + -1;
			}
			if (isSnap)
			{
				StartSnap();
			}
		}

		public void AddViewItem(int addDataNum)
		{
			dataNum += addDataNum;
			SetContentSize();
			SetListViewData();
			CheckData();
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (needViewItemNum >= 1)
			{
				int count = list.Count;
				int num = 1;
				while (true)
				{
					if (num + -1 < count)
					{
						if (!list[num + -1].gameObject.activeSelf)
						{
							listViewItems[num + -1].gameObject.SetActive(value: true);
						}
					}
					else
					{
						list.Add(global::CP.GameObjectUtility.Instantiate(listViewItemPrefab.gameObject, scrollRect.content).GetComponent<ListViewItem>());
						OnInstantiateCallback(listViewItems[num + -1]);
					}
					if (num >= needViewItemNum)
					{
						break;
					}
					list = listViewItems;
					num++;
				}
				RefreshListViewItemAll();
				StartSnap();
			}
			else
			{
				RefreshListViewItemAll();
				StartSnap();
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		protected virtual void OnInstantiateCallback(ListViewItem listViewItem)
		{
			global::CP.SystemUtility.SafeCallback(OnInstantiate, listViewItem);
		}

		protected virtual void OnCreateCellCallback(ListViewItem listViewItem, int dataIndex)
		{
			global::CP.SystemUtility.SafeCallback(OnCreateCell, listViewItem, dataIndex);
		}

		protected virtual void Initialize()
		{
		}

		protected void RefreshListViewItemAll(bool isSetFirstIndex = true)
		{
			if (isSetFirstIndex)
			{
				firstIndexNow = GetFirstIndex();
			}
			if (needViewItemNum < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				int num2 = firstIndexNow;
				int listViewIndex = GetListViewIndex(num + num2);
				global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
				setListViewItem(list[listViewIndex], num + num2);
				if (num + 1 >= needViewItemNum)
				{
					break;
				}
				num++;
			}
		}

		protected virtual void CheckData()
		{
		}

		protected virtual void SetListViewItemHorizontal(ListViewItem listViewItem, int dataIndex)
		{
			global::UnityEngine.Transform transform = listViewItem.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			global::UnityEngine.RectOffset rectOffset = padding;
			int num = rowCount;
			float num2 = oneViewItemSizeX;
			int left = rectOffset.left;
			global::UnityEngine.RectOffset rectOffset2 = padding;
			float num3 = oneViewItemSizeY;
			int num4 = rowCount;
			int top = rectOffset2.top;
			if (rectTransform is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector2 anchoredPosition = default;
			int num5 = dataIndex;
			int num6 = num;
			int num7 = num5;
			anchoredPosition.x = num2 * (float)(num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			}) + (float)left;
			float num8 = -num3;
			int num9 = dataIndex;
			int num10 = dataIndex;
			int num11 = num4;
			int num12 = num10;
			anchoredPosition.y = num8 * (float)(num9 - num11 switch
			{
				0 => 0, 
				-1 => -num12, 
				_ => num12 / num11, 
			} * num4) - (float)top;
			rectTransform.anchoredPosition = anchoredPosition;
			global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
			listViewItem.SettingAnchoredPosition = new global::UnityEngine.Vector3
			{
				x = anchoredPosition2.x,
				y = anchoredPosition2.y
			};
			listViewItem.SetData(dataIndex);
			OnCreateCellCallback(listViewItem, dataIndex);
		}

		protected virtual void SetListViewItemVertical(ListViewItem listViewItem, int dataIndex)
		{
			global::UnityEngine.Transform transform = listViewItem.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			global::UnityEngine.RectOffset rectOffset = padding;
			int num = columnCount;
			float num2 = oneViewItemSizeX;
			int left = rectOffset.left;
			global::UnityEngine.RectOffset rectOffset2 = padding;
			float num3 = oneViewItemSizeY;
			int num4 = columnCount;
			int top = rectOffset2.top;
			if (rectTransform is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector2 anchoredPosition = default;
			int num5 = dataIndex;
			int num6 = dataIndex;
			int num7 = num;
			int num8 = num6;
			anchoredPosition.x = num2 * (float)(num5 - num7 switch
			{
				0 => 0, 
				-1 => -num8, 
				_ => num8 / num7, 
			} * num) + (float)left;
			float num9 = -num3;
			int num10 = dataIndex;
			int num11 = num4;
			int num12 = num10;
			anchoredPosition.y = num9 * (float)(num11 switch
			{
				0 => 0, 
				-1 => -num12, 
				_ => num12 / num11, 
			}) - (float)top;
			rectTransform.anchoredPosition = anchoredPosition;
			global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
			listViewItem.SettingAnchoredPosition = new global::UnityEngine.Vector3
			{
				x = anchoredPosition2.x,
				y = anchoredPosition2.y
			};
			listViewItem.SetData(dataIndex);
			OnCreateCellCallback(listViewItem, dataIndex);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnValueChangedListView(global::UnityEngine.Vector2 d)
		{
			SetLoopListView();
		}

		private void SetLoopListView()
		{
			int firstIndex = GetFirstIndex();
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			if (list == null || list.Count < 1)
			{
				return;
			}
			int num = firstIndexNow;
			if (firstIndex == num)
			{
				return;
			}
			if (num < firstIndex)
			{
				while (true)
				{
					bool isFastMode = _isFastMode;
					int num2 = needViewItemNum;
					if (!isFastMode || num >= firstIndex - num2)
					{
						int listViewIndex = GetListViewIndex(num + num2);
						global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list2 = listViewItems;
						setListViewItem(list2[listViewIndex], num + num2);
					}
					if (firstIndex == num + 1)
					{
						break;
					}
					num++;
				}
				firstIndexNow = firstIndex;
				return;
			}
			if (firstIndex >= num)
			{
				firstIndexNow = firstIndex;
				return;
			}
			while (true)
			{
				if (!_isFastMode || needViewItemNum + firstIndex >= num)
				{
					int listViewIndex2 = GetListViewIndex(num + -1);
					global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list3 = listViewItems;
					setListViewItem(list3[listViewIndex2], num + -1);
				}
				if (firstIndex >= num + -1)
				{
					break;
				}
				num += -1;
			}
			firstIndexNow = firstIndex;
		}

		protected virtual int GetFirstIndex()
		{
			CustomScrollRect customScrollRect = scrollRect;
			int result = firstIndexNow;
			bool horizontal = customScrollRect.horizontal;
			bool vertical = customScrollRect.vertical;
			float num;
			int num2;
			float num3;
			if (horizontal)
			{
				if (!vertical)
				{
					global::UnityEngine.Vector2 anchoredPosition = customScrollRect.content.anchoredPosition;
					int left = padding.left;
					num = oneViewItemSizeX;
					num2 = rowCount;
					num3 = -anchoredPosition.x - (float)left;
					goto IL_014d;
				}
			}
			else if (vertical)
			{
				global::UnityEngine.Vector2 anchoredPosition2 = customScrollRect.content.anchoredPosition;
				int top = padding.top;
				num = oneViewItemSizeY;
				num2 = columnCount;
				num3 = anchoredPosition2.y - (float)top;
				goto IL_014d;
			}
			return result;
			IL_014d:
			int num4;
			if (num3 / num == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = num3 / num;
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			if ((uint)(num4 * num2) >> 31 << 31 == 0)
			{
				int num6 = needViewItemNum;
				int num7 = dataNum;
				int num8;
				if (num3 / num == float.PositiveInfinity)
				{
					num8 = int.MinValue;
				}
				else
				{
					float num9 = num3 / num;
					num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
				}
				int num10;
				if (num8 * num2 > num7 - num6)
				{
					num10 = num7 - num6;
				}
				else
				{
					int num11;
					if (num3 / num == float.PositiveInfinity)
					{
						num11 = int.MinValue;
					}
					else
					{
						float num12 = num3 / num;
						num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
					}
					num10 = num11 * num2;
				}
				result = num10;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		protected bool IsHorizontal()
		{
			CustomScrollRect customScrollRect = scrollRect;
			if (customScrollRect.horizontal)
			{
				return !customScrollRect.vertical;
			}
			return false;
		}

		protected bool IsVertical()
		{
			CustomScrollRect customScrollRect = scrollRect;
			if (customScrollRect.horizontal)
			{
				return false;
			}
			return customScrollRect.vertical;
		}

		public virtual int GetListViewIndex(int dataIndex)
		{
			int num = needViewItemNum;
			if (num >= 1)
			{
				int num2 = dataIndex;
				int num3 = dataIndex;
				int num4 = num;
				int num5 = num3;
				return num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * num;
			}
			return 0;
		}

		private float GetOneViewItemSizeX()
		{
			ListViewItem listViewItem = listViewItemPrefab;
			return horizontalSpacing + listViewItem.SizeX;
		}

		private float GetOneViewItemSizeY()
		{
			ListViewItem listViewItem = listViewItemPrefab;
			return verticalSpacing + listViewItem.SizeY;
		}

		protected virtual int GetNeedViewItemNumHorizontal()
		{
			int maxViewItemNumHorizontal = GetMaxViewItemNumHorizontal();
			int num = dataNum;
			return (num >= maxViewItemNumHorizontal) ? maxViewItemNumHorizontal : num;
		}

		protected virtual int GetNeedViewItemNumVertical()
		{
			int maxViewItemNumVertical = GetMaxViewItemNumVertical();
			int num = dataNum;
			return (num >= maxViewItemNumVertical) ? maxViewItemNumVertical : num;
		}

		protected int GetMaxViewItemNumHorizontal()
		{
			global::UnityEngine.Rect rect = (scrollRect.transform as global::UnityEngine.RectTransform).rect;
			float num = oneViewItemSizeX;
			int num2 = rowCount;
			int num3;
			if (rect.width / num + 2f == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = rect.width / num + 2f;
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			return num3 * num2;
		}

		protected int GetMaxViewItemNumVertical()
		{
			global::UnityEngine.Rect rect = (scrollRect.transform as global::UnityEngine.RectTransform).rect;
			float num = oneViewItemSizeY;
			int num2 = columnCount;
			int num3;
			if (rect.height / num + 2f == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = rect.height / num + 2f;
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			return num3 * num2;
		}

		private float GetContentPosMinHorizontal()
		{
			global::UnityEngine.RectOffset rectOffset = padding;
			int num = dataNum;
			int num2 = rowCount;
			float num3 = oneViewItemSizeX;
			float num4 = horizontalSpacing;
			int right = rectOffset.right;
			int left = padding.left;
			global::UnityEngine.Rect rect = scrollRect.viewport.rect;
			return global::CP.MathUtility.ClampMax(-(num3 * (float)global::System.Math.Ceiling((float)num / (float)num2) - num4 + (float)right + (float)left - rect.width), 0f);
		}

		private float GetContentPosMaxVertical()
		{
			global::UnityEngine.RectOffset rectOffset = padding;
			int num = dataNum;
			int num2 = columnCount;
			float num3 = oneViewItemSizeY;
			float num4 = verticalSpacing;
			int top = rectOffset.top;
			int bottom = padding.bottom;
			global::UnityEngine.Rect rect = scrollRect.viewport.rect;
			return global::CP.MathUtility.ClampMin(num3 * (float)global::System.Math.Ceiling((float)num / (float)num2) - num4 + (float)top + (float)bottom - rect.height, 0f);
		}

		public void StartSnap(bool skip = false)
		{
			if (snap)
			{
				global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, snapCoroutine);
				if (gameObject.activeInHierarchy)
				{
					snapCoroutine = SnapListView(global::UnityEngine.Vector2.zero, skip);
					CoroutineExecutor.StartCoroutine(snapCoroutine);
				}
			}
		}

		public void StopSnap()
		{
			global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, snapCoroutine);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableControledTouchCount())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.RegisterTouchControl(this, eventData);
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.FinishControlSelectable();
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CancelLongPressCheck();
				if (snap)
				{
					beginDragPos = eventData.position;
					global::CP.SystemUtility.StopCoroutine(CoroutineExecutor, snapCoroutine);
				}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.EnableTouchControl(this, eventData))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.ReleaseTouchControl(this);
				if (snap)
				{
					global::UnityEngine.Vector2 vector = beginDragPos;
					global::UnityEngine.Vector2 position = eventData.position;
					snapCoroutine = SnapListView(new global::UnityEngine.Vector2
					{
						x = vector.x - position.x,
						y = vector.y - position.y
					});
					CoroutineExecutor.StartCoroutine(snapCoroutine);
				}
			}
		}

		private global::System.Collections.IEnumerator SnapListView(global::UnityEngine.Vector2 dragDelta, bool skip = false)
		{
			int num2;
			int num4;
			if (scrollRect.enabled)
			{
				CustomScrollRect customScrollRect = scrollRect;
				bool horizontal = customScrollRect.horizontal;
				bool vertical = customScrollRect.vertical;
				if (horizontal)
				{
					if (!vertical)
					{
						float x = customScrollRect.velocity.x;
						if (!(snapSpeed < global::System.Math.Abs(x)))
						{
							float x2 = dragDelta.x;
							float num = oneViewItemSizeX;
							if (!(num + num < global::System.Math.Abs(x2)))
							{
								num2 = 2;
								goto IL_0414;
							}
						}
						num2 = ((!(x < 0f)) ? 1 : 0);
						goto IL_0414;
					}
				}
				else if (vertical)
				{
					float y = customScrollRect.velocity.y;
					if (!(snapSpeed < global::System.Math.Abs(y)))
					{
						float y2 = dragDelta.y;
						float num3 = oneViewItemSizeY;
						if (!(num3 + num3 < global::System.Math.Abs(y2)))
						{
							num4 = 2;
							goto IL_0c13;
						}
					}
					num4 = ((!(y < 0f)) ? 1 : 0);
					goto IL_0c13;
				}
			}
			IL_134a:
			snapCoroutine = null;
			yield break;
			IL_0c13:
			int snapVelocityType = num4;
			if (offSnapTypeCalc)
			{
				snapVelocityType = 2;
			}
			if (!skip)
			{
				while (true)
				{
					CustomScrollRect customScrollRect2 = scrollRect;
					float y3 = customScrollRect2.velocity.y;
					if (!(snapSpeed < global::System.Math.Abs(y3)))
					{
						if (customScrollRect2.movementType != UnityEngine.UI.ScrollRect.MovementType.Elastic)
						{
							break;
						}
						float epsilon = global::UnityEngine.Mathf.Epsilon;
						if (!(y3 < -epsilon) && !(epsilon < y3))
						{
							break;
						}
						if (!(customScrollRect2.content.anchoredPosition.y < 0f))
						{
							global::UnityEngine.Rect rect = scrollRect.content.rect;
							global::UnityEngine.Rect rect2 = scrollRect.viewport.rect;
							global::UnityEngine.Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
							if (!(rect.height - rect2.height < anchoredPosition.y))
							{
								break;
							}
						}
					}
					yield return null;
				}
			}
			int num5 = snapVelocityType;
			float num6;
			if (num5 == 0)
			{
				num6 = 0f;
			}
			else
			{
				float num7 = oneViewItemSizeY;
				num6 = ((num5 != 1) ? (num7 * 0.5f) : num7);
			}
			currectSnapPosOffset = num6 + oneViewItemSizeY * -0.5f;
			ExecuteSnapStartAction();
			global::CP.SystemUtility.SafeCallback(OnExecuteSnapStart);
			ResetScrollRectVelocity();
			global::UnityEngine.Vector2 anchoredPosition2 = scrollRect.content.anchoredPosition;
			int top = padding.top;
			global::UnityEngine.RectOffset rectOffset = padding;
			float num8 = snapTargetPosOffset;
			float num9 = oneViewItemSizeY;
			int num10 = columnCount;
			int top2 = rectOffset.top;
			float num11 = snapTargetPosOffset;
			ListView listView = this;
			int num12;
			if ((float)global::System.Math.Floor((num8 + (num6 + (anchoredPosition2.y - (float)top))) / num9) == float.PositiveInfinity)
			{
				num12 = int.MinValue;
			}
			else
			{
				float num13 = (float)global::System.Math.Floor((num8 + (num6 + (anchoredPosition2.y - (float)top))) / num9);
				num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			int num14 = num12 * num10;
			int num15 = num10;
			int num16 = num14;
			float targetPosX = listView.GetSnapTargetPosY(num9 * (float)(num15 switch
			{
				0 => 0, 
				-1 => -num16, 
				_ => num16 / num15, 
			}) + (float)top2 - num11);
			global::UnityEngine.Vector2 anchoredPosition3 = scrollRect.content.anchoredPosition;
			bool flag = skip;
			float num17 = targetPosX;
			global::UnityEngine.Vector2 pos = anchoredPosition3;
			if (!flag)
			{
				float deltaDir = ((!(num17 - anchoredPosition3.y > 0f)) ? (-1f) : 1f);
				int value = ((!(num17 - anchoredPosition3.y > 0f)) ? (-1082130432) : 1065353216);
				while (true)
				{
					if (global::System.BitConverter.Int32BitsToSingle(value) > global::System.BitConverter.Int32BitsToSingle(0))
					{
						float y4 = pos.y;
						num17 = targetPosX;
						if (!(y4 < num17))
						{
							break;
						}
					}
					else
					{
						num17 = targetPosX;
						if (!(num17 < pos.y))
						{
							break;
						}
					}
					yield return null;
					float y5 = pos.y;
					float num18 = deltaDir;
					float num19 = snapSpeed;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					pos.y = y5 + num18 * num19 * deltaTime;
					global::UnityEngine.RectTransform content = scrollRect.content;
					float x3 = pos.x;
					content.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x3,
						y = y5 + num18 * num19 * deltaTime
					};
					value = global::System.BitConverter.SingleToInt32Bits(deltaDir);
				}
			}
			pos.y = num17;
			global::UnityEngine.RectTransform content2 = scrollRect.content;
			float num20 = pos.x;
			IL_12e8:
			content2.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = num20,
				y = num17
			};
			ExecuteSnapEndAction();
			global::CP.SystemUtility.SafeCallback(OnExecuteSnapEnd);
			goto IL_134a;
			IL_0414:
			snapVelocityType = num2;
			if (offSnapTypeCalc)
			{
				snapVelocityType = 2;
			}
			if (!skip)
			{
				while (true)
				{
					CustomScrollRect customScrollRect3 = scrollRect;
					float x4 = customScrollRect3.velocity.x;
					if (snapSpeed < global::System.Math.Abs(x4))
					{
						yield return null;
						continue;
					}
					if (customScrollRect3.movementType != UnityEngine.UI.ScrollRect.MovementType.Elastic)
					{
						break;
					}
					float epsilon2 = global::UnityEngine.Mathf.Epsilon;
					if (!(x4 < -epsilon2) && !(epsilon2 < x4))
					{
						break;
					}
					if (customScrollRect3.content.anchoredPosition.x > 0f)
					{
						yield return null;
						continue;
					}
					global::UnityEngine.Rect rect3 = scrollRect.content.rect;
					global::UnityEngine.Rect rect4 = scrollRect.viewport.rect;
					if (!(scrollRect.content.anchoredPosition.x < -(rect3.width - rect4.width)))
					{
						break;
					}
					yield return null;
				}
			}
			float num21 = snapVelocityType switch
			{
				1 => 0f, 
				0 => oneViewItemSizeX, 
				_ => oneViewItemSizeX * 0.5f, 
			};
			currectSnapPosOffset = num21 + oneViewItemSizeX * -0.5f;
			ExecuteSnapStartAction();
			global::CP.SystemUtility.SafeCallback(OnExecuteSnapStart);
			ResetScrollRectVelocity();
			global::UnityEngine.Vector2 anchoredPosition4 = scrollRect.content.anchoredPosition;
			int left = padding.left;
			global::UnityEngine.RectOffset rectOffset2 = padding;
			float num22 = snapTargetPosOffset;
			float num23 = oneViewItemSizeX;
			int num24 = rowCount;
			int left2 = rectOffset2.left;
			float num25 = snapTargetPosOffset;
			ListView listView2 = this;
			int num26;
			if ((float)global::System.Math.Floor((num22 + (num21 + (-anchoredPosition4.x - (float)left))) / num23) == float.PositiveInfinity)
			{
				num26 = int.MinValue;
			}
			else
			{
				float num27 = (float)global::System.Math.Floor((num22 + (num21 + (-anchoredPosition4.x - (float)left))) / num23);
				num26 = ((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0);
			}
			int num28 = num26 * num24;
			int num29 = num24;
			int num30 = num28;
			targetPosX = listView2.GetSnapTargetPosX(-(num23 * (float)(num29 switch
			{
				0 => 0, 
				-1 => -num30, 
				_ => num30 / num29, 
			}) + (float)left2 - num25));
			global::UnityEngine.Vector2 anchoredPosition5 = scrollRect.content.anchoredPosition;
			bool flag2 = skip;
			num20 = targetPosX;
			pos = anchoredPosition5;
			if (!flag2)
			{
				float deltaDir = ((!(num20 - anchoredPosition5.x > 0f)) ? (-1f) : 1f);
				int value2 = ((!(num20 - anchoredPosition5.x > 0f)) ? (-1082130432) : 1065353216);
				while (true)
				{
					if (global::System.BitConverter.Int32BitsToSingle(value2) > global::System.BitConverter.Int32BitsToSingle(0))
					{
						num20 = targetPosX;
						if (!(pos.x < num20))
						{
							break;
						}
					}
					else
					{
						num20 = targetPosX;
						if (!(num20 < pos.x))
						{
							break;
						}
					}
					yield return null;
					float num31 = deltaDir;
					float x5 = pos.x;
					float num32 = snapSpeed;
					float deltaTime2 = global::UnityEngine.Time.deltaTime;
					pos.x = x5 + num31 * num32 * deltaTime2;
					global::UnityEngine.RectTransform content3 = scrollRect.content;
					float y6 = pos.y;
					content3.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = x5 + num31 * num32 * deltaTime2,
						y = y6
					};
					value2 = global::System.BitConverter.SingleToInt32Bits(deltaDir);
				}
			}
			pos.x = num20;
			content2 = scrollRect.content;
			num17 = pos.y;
			goto IL_12e8;
		}

		public virtual float GetSnapTargetPosX(float checkPosX)
		{
			float contentPosMinHorizontal = GetContentPosMinHorizontal();
			float result;
			if (!(contentPosMinHorizontal > checkPosX))
			{
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(checkPosX);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				result = ((checkPosX == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(checkPosX < num)) ? num : checkPosX))))));
			}
			else
			{
				result = contentPosMinHorizontal;
			}
			return result;
		}

		public virtual float GetSnapTargetPosY(float checkPosY)
		{
			float contentPosMaxVertical = GetContentPosMaxVertical();
			return (checkPosY < 0f) ? 0f : ((!(contentPosMaxVertical < checkPosY)) ? checkPosY : contentPosMaxVertical);
		}

		protected virtual void ExecuteSnapStartAction()
		{
		}

		protected virtual void ExecuteSnapEndAction()
		{
		}

		public void OnExcuteAllCell(global::System.Action<global::Sekai.UI.ListViewItem, int> onExcuteAllCell, bool isSetFirstIndex = true)
		{
			if (isSetFirstIndex)
			{
				firstIndexNow = GetFirstIndex();
			}
			if (needViewItemNum < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				int listViewIndex = GetListViewIndex(num + firstIndexNow);
				global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
				if (listViewIndex < list.Count)
				{
					global::CP.SystemUtility.SafeCallback(onExcuteAllCell, list[listViewIndex], listViewIndex);
				}
				if (num + 1 >= needViewItemNum)
				{
					break;
				}
				num++;
			}
		}

		public void OnExcutePickCell(int index, global::System.Action<global::Sekai.UI.ListViewItem, int> onExcutePickCell)
		{
			int listViewIndex = GetListViewIndex(index);
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			if (listViewIndex < list.Count)
			{
				global::CP.SystemUtility.SafeCallback(onExcutePickCell, list[listViewIndex], listViewIndex);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			foreach (ListViewItem listViewItem in listViewItems)
			{
				UnityEngine.Object.Destroy(listViewItem.gameObject);
			}
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			int count = list.Count;
			list.Clear();
		}

		public ListViewItem GetFirstItem()
		{
			return listViewItems?.FirstOrDefault();
		}
	}
}
