using UnityEngine;
using UnityEngine.UI;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[ColorSynchronizer(typeof(global::UnityEngine.UI.InputField), "Selection Color")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.InputField))]
	public sealed class InputFieldSelectionColorSynchronizer : ColorSynchronizer<global::UnityEngine.UI.InputField>
	{
		protected internal override UnityEngine.Color GetValue()
		{
			return Component.selectionColor;
		}

		protected internal override void SetValue(UnityEngine.Color value)
		{
			Component.selectionColor = value;
		}

		protected override bool EqualsToCurrentValue(UnityEngine.Color value)
		{
			global::UnityEngine.UI.InputField component = Component;
			float r = component.selectionColor.r;
			float g = component.selectionColor.g;
			float b = component.selectionColor.b;
			float a = component.selectionColor.a;
			return (a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f;
		}
	}
}
