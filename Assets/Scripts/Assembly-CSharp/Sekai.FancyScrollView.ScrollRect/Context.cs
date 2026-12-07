using System;
using FancyScrollView;

namespace Sekai.FancyScrollView.ScrollRect
{
	public class Context : global::FancyScrollView.FancyScrollRectContext
	{
		public int SelectedIndex = -1;

		public global::System.Action<int> OnCellClicked;
	}
}
