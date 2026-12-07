using System;

namespace FancyScrollView
{
	public interface IFancyGridViewContext : IFancyScrollRectContext, IFancyCellGroupContext
	{
		global::System.Func<float> GetStartAxisSpacing { get; set; }

		global::System.Func<float> GetCellSize { get; set; }
	}
}
