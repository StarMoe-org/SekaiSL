using UnityEngine;
using UnityEngine.UI;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[ColorSynchronizer(typeof(global::UnityEngine.UI.Outline), "Color")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Outline))]
	public sealed class OutlineColorSynchronizer : ColorSynchronizer<global::UnityEngine.UI.Outline>
	{
		protected internal override UnityEngine.Color GetValue()
		{
			return Component.effectColor;
		}

		protected internal override void SetValue(UnityEngine.Color value)
		{
			Component.effectColor = value;
		}

		protected override bool EqualsToCurrentValue(UnityEngine.Color value)
		{
			global::UnityEngine.UI.Outline component = Component;
			float r = component.effectColor.r;
			float g = component.effectColor.g;
			float b = component.effectColor.b;
			float a = component.effectColor.a;
			return (a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f;
		}
	}
}
