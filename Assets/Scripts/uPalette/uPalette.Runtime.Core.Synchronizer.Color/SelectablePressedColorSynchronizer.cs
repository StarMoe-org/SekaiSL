using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Selectable))]
	[ColorSynchronizer(typeof(global::UnityEngine.UI.Selectable), "Transition Pressed Color")]
	public sealed class SelectablePressedColorSynchronizer : ColorSynchronizer<global::UnityEngine.UI.Selectable>
	{
		protected internal override UnityEngine.Color GetValue()
		{
			UnityEngine.Color pressedColor = Component.colors.pressedColor;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
			return pressedColor;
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
			colors2.pressedColor = value;
			component.colors = colors2;
		}

		protected override bool EqualsToCurrentValue(UnityEngine.Color value)
		{
			global::UnityEngine.UI.Selectable component = Component;
			float r = component.colors.pressedColor.r;
			float g = component.colors.pressedColor.g;
			float b = component.colors.pressedColor.b;
			float a = component.colors.pressedColor.a;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.ColorBlock).TypeHandle);
			return (a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f;
		}
	}
}
