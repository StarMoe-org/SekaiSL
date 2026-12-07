using System;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	[global::System.SerializableAttribute]
	public class CheckBoxElementInfo : IUIElementInfo
	{
		public UIElementType ElementType => UIElementType.CheckBox;

		public string DisplayName { get; private set; }

		public global::System.Func<bool> GetBoolValue { get; private set; }

		public global::System.Action<bool> SetBoolValue { get; private set; }

		public CheckBoxElementInfo(string displayName, global::System.Func<bool> getBoolValue, global::System.Action<bool> setBoolValue)
		{
			DisplayName = displayName;
			GetBoolValue = getBoolValue;
			SetBoolValue = setBoolValue;
		}
	}
}
