using UnityEngine;
using UnityEngine.UI;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[ColorSynchronizer(typeof(global::UnityEngine.UI.Graphic), "Color")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Graphic))]
	public sealed class GraphicColorSynchronizer : ColorSynchronizer<global::UnityEngine.UI.Graphic>
	{
		protected internal override UnityEngine.Color GetValue()
		{
			return Component.color;
		}

		protected internal override void SetValue(UnityEngine.Color value)
		{
			Component.color = value;
		}

		protected override bool EqualsToCurrentValue(UnityEngine.Color value)
		{
			UnityEngine.Color color = Component.color;
			return (color.a - value.a) * (color.a - value.a) + ((color.b - value.b) * (color.b - value.b) + ((color.r - value.r) * (color.r - value.r) + (color.g - value.g) * (color.g - value.g))) < 9.9999994E-11f;
		}
	}
}
