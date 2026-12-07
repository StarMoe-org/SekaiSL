using TMPro;
using UnityEngine;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[global::UnityEngine.RequireComponent(typeof(global::TMPro.TMP_InputField))]
	[ColorSynchronizer(typeof(global::TMPro.TMP_InputField), "Caret Color")]
	public sealed class TMPInputFieldCaretColorSynchronizer : ColorSynchronizer<global::TMPro.TMP_InputField>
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
