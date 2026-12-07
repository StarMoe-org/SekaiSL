using System;
using System.Collections.Generic;
using EasingCore;
using UnityEngine;
using UnityEngine.UI;

namespace FancyScrollView
{
	[global::UnityEngine.RequireComponent(typeof(Scroller))]
	public abstract class FancyScrollRect<TItemData, TContext> : FancyScrollView<TItemData, TContext> where TContext : class, IFancyScrollRectContext, new()
	{
		[global::UnityEngine.SerializeField]
		protected float reuseCellMarginCount;

		[global::UnityEngine.SerializeField]
		protected float paddingHead;

		[global::UnityEngine.SerializeField]
		protected float paddingTail;

		[global::UnityEngine.SerializeField]
		protected float spacing;

		private Scroller cachedScroller;

		protected abstract float CellSize { get; }

		protected virtual bool Scrollable => MaxScrollPosition > 0f;

		protected Scroller Scroller
		{
			get
			{
				Scroller scroller = cachedScroller;
				if (scroller is null)
				{
					scroller = (cachedScroller = GetComponent<Scroller>());
				}
				return scroller;
			}
		}

		private float ScrollLength
		{
			get
			{
				float num = cellInterval;
				float num2 = 0.01f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				return 1f / ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) + -1f;
			}
		}

		private float ViewportLength
		{
			get
			{
				float num = cellInterval;
				float num2 = reuseCellMarginCount;
				float num3 = 0.01f;
				float num4 = num;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				return 1f / ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) + -1f - (num2 + num2);
			}
		}

		private float PaddingHeadLength => (paddingHead + spacing * -0.5f) / (CellSize + spacing);

		private float MaxScrollPosition
		{
			get
			{
				int count = ItemsSource.Count;
				float num = cellInterval;
				float num2 = reuseCellMarginCount;
				float num3 = paddingHead;
				float num4 = paddingTail;
				float num5 = spacing;
				float cellSize = CellSize;
				float num6 = spacing;
				float num7 = num2 + num2;
				float num8 = count;
				float num9 = 0.01f;
				float num10 = num;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				return num7 + (num8 - (1f / ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) + -1f)) + (num3 + num4 - num5) / (cellSize + num6);
			}
		}

		protected override void Initialize()
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Initialize();
			TContext context = Context;
			ScrollDirection scrollDirection = Scroller.ScrollDirection;
			context.ScrollDirection = scrollDirection;
			TContext context2 = Context;
			global::System.Func<(float, float)> calculateScrollSize = () =>
			{
				float cellSize = CellSize;
				float num = spacing;
				float num2 = reuseCellMarginCount;
				float viewportSize = Scroller.ViewportSize;
				(float, float) tuple = default;
				return (ScrollSize: (cellSize + num) * num2 + (cellSize + num) * num2 + (cellSize + num + viewportSize), ReuseMargin: (cellSize + num) * num2);
			};
			context2.CalculateScrollSize = calculateScrollSize;
			AdjustCellIntervalAndScrollOffset();
			Scroller.OnValueChanged(OnScrollerValueChanged);
		}

		private void OnScrollerValueChanged(float p)
		{
			base.UpdatePosition(ToFancyScrollViewPosition((!Scrollable) ? 0f : p));
			if (!Scroller.Scrollbar)
			{
				return;
			}
			float offset;
			if ((float)(ItemsSource.Count + -1) < p)
			{
				offset = p - (float)(ItemsSource.Count + -1);
			}
			else
			{
				if (!(p < 0f))
				{
					return;
				}
				offset = -p;
			}
			ShrinkScrollbar(offset);
		}

		private void ShrinkScrollbar(float offset)
		{
			float num = ToFancyScrollViewPosition(offset);
			float num2 = cellInterval;
			float num3 = reuseCellMarginCount;
			float num4 = paddingHead;
			float num5 = spacing;
			float cellSize = CellSize;
			float num6 = cellInterval;
			float num7 = spacing;
			float num8 = reuseCellMarginCount;
			float num9 = paddingHead;
			float cellSize2 = CellSize;
			float num10 = spacing;
			float num11 = 0.01f;
			float num12 = num2;
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			float num15 = 1f - num / (1f / ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : ((!(num12 > num11)) ? num11 : num12)))))) + -1f - (num3 + num3) - (num4 - num5 * 0.5f) / (cellSize + num7));
			float num16 = 0.01f;
			float num17 = num6;
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			UpdateScrollbarSize(num15 * (1f / ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17)))))) + -1f - (num8 + num8) - (num9 - num7 * 0.5f) / (cellSize2 + num10)));
		}

		protected override void Refresh()
		{
			AdjustCellIntervalAndScrollOffset();
			RefreshScroller();
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Refresh();
		}

		protected override void Relayout()
		{
			AdjustCellIntervalAndScrollOffset();
			RefreshScroller();
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Relayout();
		}

		protected void RefreshScroller()
		{
			Scroller.Draggable = Scrollable;
			Scroller scroller = Scroller;
			float num = cellInterval;
			float num2 = reuseCellMarginCount;
			float num3 = paddingHead;
			float num4 = spacing;
			float cellSize = CellSize;
			float num5 = spacing;
			float num6 = 0.01f;
			float num7 = num;
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			scroller.ScrollSensitivity = ToScrollerPosition(1f / ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 > num6)) ? num6 : num7)))))) + -1f - (num2 + num2) - (num3 + num4 * -0.5f) / (cellSize + num5));
			Scroller.Position = ToScrollerPosition(currentPosition);
			if ((bool)Scroller.Scrollbar)
			{
				Scroller.Scrollbar.gameObject.SetActive(Scrollable);
				float num10 = cellInterval;
				float num11 = reuseCellMarginCount;
				float num12 = 0.01f;
				float num13 = num10;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				UpdateScrollbarSize(1f / ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : ((!(num13 > num12)) ? num12 : num13)))))) + -1f - (num11 + num11));
			}
		}

		protected override void UpdateContents(global::System.Collections.Generic.IList<TItemData> items)
		{
			AdjustCellIntervalAndScrollOffset();
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.UpdateContents(items);
			Scroller.SetTotalCount(items.Count);
			RefreshScroller();
		}

		protected new void UpdatePosition(float position)
		{
			Scroller.Position = ToScrollerPosition(position, 0.5f);
		}

		public virtual void JumpTo(int itemIndex, float alignment = 0.5f)
		{
			Scroller.Position = ToScrollerPosition(itemIndex, alignment);
		}

		public virtual void ScrollTo(int index, float duration, float alignment = 0.5f, global::System.Action onComplete = null)
		{
			Scroller.ScrollTo(ToScrollerPosition(index, alignment), duration, onComplete);
		}

		public virtual void ScrollTo(int index, float duration, global::EasingCore.Ease easing, float alignment = 0.5f, global::System.Action onComplete = null)
		{
			Scroller.ScrollTo(ToScrollerPosition(index, alignment), duration, easing, onComplete);
		}

		protected internal void UpdateScrollbarSize(float viewportLength)
		{
			int count = ItemsSource.Count;
			float num = paddingHead;
			float num2 = paddingTail;
			float num3 = spacing;
			float cellSize = CellSize;
			float num4 = spacing;
			global::UnityEngine.UI.Scrollbar scrollbar = Scroller.Scrollbar;
			float size;
			if (!Scrollable)
			{
				size = 1f;
			}
			else
			{
				float num5 = (num + num2 - num3) / (cellSize + num4) + (float)count;
				float num6 = 1f;
				float num7 = num5;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				if (viewportLength / ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 > num6)) ? num6 : num7)))))) < 0f)
				{
					size = 0f;
				}
				else
				{
					float num10 = (num + num2 - num3) / (cellSize + num4) + (float)count;
					float num11 = 1f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					float num15 = viewportLength / ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : ((!(num12 > num11)) ? num11 : num12))))));
					float num16 = 1f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					size = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
			}
			scrollbar.size = size;
		}

		protected internal float ToFancyScrollViewPosition(float position)
		{
			int count = ItemsSource.Count;
			float maxScrollPosition = MaxScrollPosition;
			float num = paddingHead;
			float num2 = spacing;
			float cellSize = CellSize;
			float num3 = spacing;
			return maxScrollPosition * (position / (float)((count + -1 <= 1) ? 1 : (count + -1))) - (num + num2 * -0.5f) / (cellSize + num3);
		}

		protected internal float ToScrollerPosition(float position)
		{
			float num = paddingHead;
			float num2 = spacing;
			float cellSize = CellSize;
			float num3 = spacing;
			float maxScrollPosition = MaxScrollPosition;
			int count = ItemsSource.Count;
			return ((num + num2 * -0.5f) / (cellSize + num3) + position) / maxScrollPosition * (float)((count + -1 <= 1) ? 1 : (count + -1));
		}

		protected float ToScrollerPosition(float position, float alignment = 0.5f)
		{
			float num = cellInterval;
			float num2 = reuseCellMarginCount;
			float num3 = spacing;
			float cellSize = CellSize;
			float num4 = spacing;
			float maxScrollPosition = MaxScrollPosition;
			float num5 = 0.01f;
			float num6 = num;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			float position2;
			if (!(position - ((1f / ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6)))))) + -1f - (num2 + num2 + 1f)) * alignment + (1f - alignment + -0.5f) * num3 / (cellSize + num4)) < 0f))
			{
				float num9 = 0.01f;
				float num10 = num;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				if (position - ((1f / ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) + -1f - (num2 + num2 + 1f)) * alignment + (1f - alignment + -0.5f) * num3 / (cellSize + num4)) > maxScrollPosition)
				{
					position2 = maxScrollPosition;
				}
				else
				{
					float num13 = 0.01f;
					float num14 = num;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					position2 = position - ((1f / ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : ((!(num14 > num13)) ? num13 : num14)))))) + -1f - (num2 + num2 + 1f)) * alignment + (1f - alignment + -0.5f) * num3 / (cellSize + num4));
				}
			}
			else
			{
				position2 = 0f;
			}
			return ToScrollerPosition(position2);
		}

		protected void AdjustCellIntervalAndScrollOffset()
		{
			float viewportSize = Scroller.ViewportSize;
			float cellSize = CellSize;
			float num = spacing;
			float num2 = reuseCellMarginCount;
			float cellSize2 = CellSize;
			float num3 = spacing;
			float num4 = reuseCellMarginCount;
			cellInterval = (cellSize2 + num3) / (viewportSize + (cellSize + num) * (num2 + num2 + 1f));
			scrollOffset = (cellSize2 + num3) / (viewportSize + (cellSize + num) * (num2 + num2 + 1f)) * (num4 + 1f);
		}

		protected virtual void OnValidate()
		{
			AdjustCellIntervalAndScrollOffset();
			if (loop)
			{
				loop = false;
				global::UnityEngine.Debug.LogError("Loop is currently not supported in FancyScrollRect.");
			}
			if (Scroller.SnapEnabled)
			{
				Scroller.SnapEnabled = false;
				global::UnityEngine.Debug.LogError("Snap is currently not supported in FancyScrollRect.");
			}
			if (Scroller.MovementType == MovementType.Unrestricted)
			{
				Scroller.MovementType = MovementType.Elastic;
				global::UnityEngine.Debug.LogError("MovementType.Unrestricted is currently not supported in FancyScrollRect.");
			}
		}
	}
	public abstract class FancyScrollRect<TItemData> : FancyScrollRect<TItemData, FancyScrollRectContext>
	{
	}
}
