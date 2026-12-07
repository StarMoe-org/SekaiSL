using System;
using UnityEngine;

namespace uPalette.Runtime.Core.Model
{
	[global::System.SerializableAttribute]
	public sealed class ColorPalette : Palette<global::UnityEngine.Color>
	{
		protected override global::UnityEngine.Color GetDefaultValue()
		{
			return new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
		}
	}
}
