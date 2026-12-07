using System;

namespace FancyScrollView
{
	public interface IFancyScrollRectContext
	{
		ScrollDirection ScrollDirection { get; set; }

		global::System.Func<(float ScrollSize, float ReuseMargin)> CalculateScrollSize { get; set; }
	}
}
