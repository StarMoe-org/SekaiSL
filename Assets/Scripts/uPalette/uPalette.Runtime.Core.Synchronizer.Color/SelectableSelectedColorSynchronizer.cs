using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[ColorSynchronizer(typeof(global::UnityEngine.UI.Selectable), "Transition Selected Color")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Selectable))]
	public sealed class SelectableSelectedColorSynchronizer : ColorSynchronizer<global::UnityEngine.UI.Selectable>
	{
		protected internal override UnityEngine.Color GetValue()
		{
			UnityEngine.Color selectedColor = Component.colors.selectedColor;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
			return selectedColor;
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
			colors2.selectedColor = value;
			component.colors = colors2;
		}

		protected override bool EqualsToCurrentValue(UnityEngine.Color value)
		{
			global::UnityEngine.UI.Selectable component = Component;
			float r = component.colors.selectedColor.r;
			float g = component.colors.selectedColor.g;
			float b = component.colors.selectedColor.b;
			float a = component.colors.selectedColor.a;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
			return (a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f;
		}
	}
}
