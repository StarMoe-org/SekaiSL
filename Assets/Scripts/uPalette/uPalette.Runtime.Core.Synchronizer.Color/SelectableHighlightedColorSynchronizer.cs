using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[ColorSynchronizer(typeof(global::UnityEngine.UI.Selectable), "Transition Highlighted Color")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Selectable))]
	public sealed class SelectableHighlightedColorSynchronizer : ColorSynchronizer<global::UnityEngine.UI.Selectable>
	{
		protected internal override UnityEngine.Color GetValue()
		{
			UnityEngine.Color highlightedColor = Component.colors.highlightedColor;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
			return highlightedColor;
		}

		protected internal override void SetValue(UnityEngine.Color value)
		{
			global::UnityEngine.UI.ColorBlock colors = Component.colors;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
			global::UnityEngine.UI.Selectable component = Component;
			if (component is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.UI.ColorBlock colors2 = colors;
			colors2.highlightedColor = value;
			component.colors = colors2;
		}

		protected override bool EqualsToCurrentValue(UnityEngine.Color value)
		{
			global::UnityEngine.UI.Selectable component = Component;
			float r = component.colors.highlightedColor.r;
			float g = component.colors.highlightedColor.g;
			float b = component.colors.highlightedColor.b;
			float a = component.colors.highlightedColor.a;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
			return (a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f;
		}
	}
}
