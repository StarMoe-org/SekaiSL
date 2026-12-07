using System;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	[global::System.SerializableAttribute]
	public class SliderElementInfo : IUIElementInfo
	{
		public UIElementType ElementType => UIElementType.Slider;

		public string DisplayName { get; private set; }

		public SliderValueType ValueType { get; private set; }

		public float MinValue { get; private set; }

		public float MaxValue { get; private set; }

		public string Format { get; private set; }

		public global::System.Func<float> GetFloatValue { get; private set; }

		public global::System.Action<float> SetFloatValue { get; private set; }

		public SliderElementInfo(string displayName, float minValue, float maxValue, SliderValueType valueType, string format, global::System.Func<float> getFloatValue, global::System.Action<float> setFloatValue)
		{
			DisplayName = displayName;
			MinValue = minValue;
			MaxValue = maxValue;
			ValueType = valueType;
			Format = format;
			GetFloatValue = getFloatValue;
			SetFloatValue = setFloatValue;
		}
	}
}
