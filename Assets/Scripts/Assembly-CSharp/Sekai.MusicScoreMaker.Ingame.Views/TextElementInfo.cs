using System;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	[global::System.SerializableAttribute]
	public class TextElementInfo : IUIElementInfo
	{
		public UIElementType ElementType => UIElementType.Text;

		public string DisplayName { get; private set; }

		public TextElementInfo(string displayName)
		{
			DisplayName = displayName;
		}
	}
}
