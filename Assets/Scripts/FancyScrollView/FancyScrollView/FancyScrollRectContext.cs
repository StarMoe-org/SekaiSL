using System;

namespace FancyScrollView
{
	public class FancyScrollRectContext : IFancyScrollRectContext
	{
		ScrollDirection IFancyScrollRectContext.ScrollDirection { get; set; }

		global::System.Func<(float ScrollSize, float ReuseMargin)> IFancyScrollRectContext.CalculateScrollSize { get; set; }
	}
}
