using System;
using UnityEngine;

namespace FancyScrollView
{
	public abstract class FancyGridViewCell<TItemData, TContext> : FancyScrollRectCell<TItemData, TContext> where TContext : class, IFancyGridViewContext, new()
	{
		public override void UpdatePosition(float normalizedPosition, float localPosition)
		{
			TContext context = Context;
			float num = context.GetCellSize();
			TContext context2 = Context;
			float num2 = context2.GetStartAxisSpacing();
			TContext context3 = Context;
			int num3 = context3.GetGroupCount();
			int index = Index;
			global::UnityEngine.Transform transform = base.transform;
			TContext context4 = Context;
			ScrollDirection scrollDirection = context4.ScrollDirection;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Vector3 localPosition2 = default;
			float x;
			if (scrollDirection == ScrollDirection.Horizontal)
			{
				x = -localPosition;
			}
			else
			{
				float num4 = num + num2;
				int num5 = index;
				int num6 = index;
				int num7 = num3;
				int num8 = num6;
				x = num4 * ((float)(num5 - num7 switch
				{
					0 => 0, 
					-1 => -num8, 
					_ => num8 / num7, 
				} * num3) + (float)(num3 + -1) * -0.5f);
			}
			localPosition2.x = x;
			float y;
			if (scrollDirection == ScrollDirection.Horizontal)
			{
				float num9 = num + num2;
				int num10 = index;
				int num11 = index;
				int num12 = num3;
				int num13 = num11;
				y = -(num9 * ((float)(num10 - num12 switch
				{
					0 => 0, 
					-1 => -num13, 
					_ => num13 / num12, 
				} * num3) + (float)(num3 + -1) * -0.5f));
			}
			else
			{
				y = localPosition;
			}
			localPosition2.y = y;
			transform.localPosition = localPosition2;
		}
	}
	public abstract class FancyGridViewCell<TItemData> : FancyGridViewCell<TItemData, FancyGridViewContext>
	{
		public sealed override void SetContext(FancyGridViewContext context)
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.SetContext(context);
		}
	}
}
