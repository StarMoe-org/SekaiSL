using System;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	[global::System.SerializableAttribute]
	public class ButtonElementInfo : IUIElementInfo
	{
		public UIElementType ElementType => UIElementType.Button;

		public string DisplayName { get; private set; }

		public global::System.Action ButtonAction { get; private set; }

		public ButtonElementInfo(string displayName, global::System.Action buttonAction)
		{
			DisplayName = displayName;
			ButtonAction = buttonAction;
		}
	}
}
