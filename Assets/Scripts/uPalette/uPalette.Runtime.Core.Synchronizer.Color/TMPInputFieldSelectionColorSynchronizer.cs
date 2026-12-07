using TMPro;
using UnityEngine;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[ColorSynchronizer(typeof(global::TMPro.TMP_InputField), "Selection Color")]
	[global::UnityEngine.RequireComponent(typeof(global::TMPro.TMP_InputField))]
	public sealed class TMPInputFieldSelectionColorSynchronizer : ColorSynchronizer<global::TMPro.TMP_InputField>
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
			global::TMPro.TMP_InputField component = Component;
			float r = component.selectionColor.r;
			float g = component.selectionColor.g;
			float b = component.selectionColor.b;
			float a = component.selectionColor.a;
			return (a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f;
		}
	}
}
