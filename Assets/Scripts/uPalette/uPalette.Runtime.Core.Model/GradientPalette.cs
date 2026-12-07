using System;
using UnityEngine;

namespace uPalette.Runtime.Core.Model
{
	[global::System.SerializableAttribute]
	public sealed class GradientPalette : Palette<global::UnityEngine.Gradient>
	{
		protected override global::UnityEngine.Gradient GetDefaultValue()
		{
			global::UnityEngine.Gradient gradient = new global::UnityEngine.Gradient();
			global::UnityEngine.GradientColorKey[] array = new global::UnityEngine.GradientColorKey[2];
			int num = array.Length;
			array[0] = new global::UnityEngine.GradientColorKey
			{
				color = 
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				}
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.GradientColorKey
			{
				color = 
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				},
				time = 1f
			};
			global::UnityEngine.GradientAlphaKey[] array2 = new global::UnityEngine.GradientAlphaKey[2];
			int num2 = array2.Length;
			array2[0] = new global::UnityEngine.GradientAlphaKey
			{
				alpha = 1f
			};
			if (num2 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[1] = new global::UnityEngine.GradientAlphaKey
			{
				alpha = 1f,
				time = 1f
			};
			gradient.SetKeys(array, array2);
			return gradient;
		}
	}
}
