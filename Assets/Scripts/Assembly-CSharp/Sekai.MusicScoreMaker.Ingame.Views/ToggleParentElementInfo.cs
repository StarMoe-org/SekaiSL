using System;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	[global::System.SerializableAttribute]
	public class ToggleParentElementInfo : IUIElementInfo
	{
		public UIElementType ElementType => UIElementType.ToggleParent;

		public string DisplayName { get; private set; }

		public string ToggleGroupId { get; private set; }

		public ToggleParentElementInfo(string displayName, string toggleGroupId)
		{
			DisplayName = displayName;
			ToggleGroupId = toggleGroupId;
		}
	}
}
