using System;
using UnityEngine;

namespace FancyScrollView
{
	public class FancyGridViewContext : IFancyGridViewContext, IFancyScrollRectContext, IFancyCellGroupContext
	{
		ScrollDirection IFancyScrollRectContext.ScrollDirection { get; set; }

		global::System.Func<(float ScrollSize, float ReuseMargin)> IFancyScrollRectContext.CalculateScrollSize { get; set; }

		global::UnityEngine.GameObject IFancyCellGroupContext.CellTemplate { get; set; }

		global::System.Func<int> IFancyCellGroupContext.GetGroupCount { get; set; }

		global::System.Func<float> IFancyGridViewContext.GetStartAxisSpacing { get; set; }

		global::System.Func<float> IFancyGridViewContext.GetCellSize { get; set; }
	}
}
