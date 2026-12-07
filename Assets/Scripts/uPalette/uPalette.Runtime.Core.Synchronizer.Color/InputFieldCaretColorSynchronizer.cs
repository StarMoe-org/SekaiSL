using UnityEngine;
using UnityEngine.UI;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.InputField))]
	[ColorSynchronizer(typeof(global::UnityEngine.UI.InputField), "Caret Color")]
	public sealed class InputFieldCaretColorSynchronizer : ColorSynchronizer<global::UnityEngine.UI.InputField>
	{
		protected internal override UnityEngine.Color GetValue()
		{
			return Component.caretColor;
		}

		protected internal override void SetValue(UnityEngine.Color value)
		{
			Component.customCaretColor = true;
			Component.caretColor = value;
		}

		protected override bool EqualsToCurrentValue(UnityEngine.Color value)
		{
			UnityEngine.Color caretColor = Component.caretColor;
			return (caretColor.a - value.a) * (caretColor.a - value.a) + ((caretColor.b - value.b) * (caretColor.b - value.b) + ((caretColor.r - value.r) * (caretColor.r - value.r) + (caretColor.g - value.g) * (caretColor.g - value.g))) < 9.9999994E-11f;
		}
	}
}
