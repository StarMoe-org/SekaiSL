using System;
using UnityEngine;

namespace FancyScrollView
{
	public abstract class FancyScrollRectCell<TItemData, TContext> : FancyCell<TItemData, TContext> where TContext : class, IFancyScrollRectContext, new()
	{
		public override void UpdatePosition(float position)
		{
			TContext context = Context;
			(float, float) tuple = context.CalculateScrollSize();
			float num4;
			if (!(position < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(position);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num4 = ((position == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(position < num)) ? num : position))))));
			}
			else
			{
				num4 = 0f;
			}
			float normalizedPosition = (num4 * tuple.Item1 + 0f - tuple.Item2) / (tuple.Item1 - (tuple.Item2 + tuple.Item2));
			float num5 = tuple.Item1 * 0.5f;
			float num9;
			if (!(position < 0f))
			{
				float num6 = 1f;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(position);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				num9 = ((position == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(position < num6)) ? num6 : position))))));
			}
			else
			{
				num9 = 0f;
			}
			UpdatePosition(normalizedPosition, num5 + num9 * (-(tuple.Item1 * 0.5f) - tuple.Item1 * 0.5f));
		}

		public virtual void UpdatePosition(float normalizedPosition, float localPosition)
		{
			global::UnityEngine.Transform transform = this.transform;
			TContext context = Context;
			ScrollDirection scrollDirection = context.ScrollDirection;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = ((scrollDirection != ScrollDirection.Horizontal) ? 0f : (-localPosition)),
				y = ((scrollDirection != ScrollDirection.Horizontal) ? localPosition : 0f)
			};
		}
	}
	public abstract class FancyScrollRectCell<TItemData> : FancyScrollRectCell<TItemData, FancyScrollRectContext>
	{
		public sealed override void SetContext(FancyScrollRectContext context)
		{
			base.SetContext(context);
		}
	}
}
