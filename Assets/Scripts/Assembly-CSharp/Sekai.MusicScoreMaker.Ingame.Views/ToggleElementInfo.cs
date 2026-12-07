using System;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	[global::System.SerializableAttribute]
	public class ToggleElementInfo : IUIElementInfo
	{
		public UIElementType ElementType => UIElementType.Toggle;

		public string DisplayName { get; private set; }

		public string ToggleGroupId { get; private set; }

		public int LayoutPatternIndex { get; private set; }

		public ToggleElementInfo(string displayName, string toggleGroupId, int layoutPatternIndex)
		{
			DisplayName = displayName;
			ToggleGroupId = toggleGroupId;
			LayoutPatternIndex = layoutPatternIndex;
		}
	}
}
