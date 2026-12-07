using UnityEngine;

namespace DG.Tweening
{
	public struct Color2
	{
		public global::UnityEngine.Color ca;

		public global::UnityEngine.Color cb;

		public Color2(global::UnityEngine.Color ca, global::UnityEngine.Color cb)
		{
			this.ca = ca;
			this.cb = cb;
		}

		public static Color2 operator +(Color2 c1, Color2 c2)
		{
			return new Color2
			{
				ca = 
				{
					r = c1.ca.r + c2.ca.r,
					g = c1.ca.g + c2.ca.g,
					b = c1.ca.b + c2.ca.b,
					a = c1.ca.a + c2.ca.a
				},
				cb = 
				{
					r = c1.cb.r + c2.cb.r,
					g = c1.cb.g + c2.cb.g,
					b = c1.cb.b + c2.cb.b,
					a = c1.cb.a + c2.cb.a
				}
			};
		}

		public static Color2 operator -(Color2 c1, Color2 c2)
		{
			return new Color2
			{
				ca = 
				{
					r = c1.ca.r - c2.ca.r,
					g = c1.ca.g - c2.ca.g,
					b = c1.ca.b - c2.ca.b,
					a = c1.ca.a - c2.ca.a
				},
				cb = 
				{
					r = c1.cb.r - c2.cb.r,
					g = c1.cb.g - c2.cb.g,
					b = c1.cb.b - c2.cb.b,
					a = c1.cb.a - c2.cb.a
				}
			};
		}

		public static Color2 operator *(Color2 c1, float f)
		{
			return new Color2
			{
				ca = 
				{
					r = c1.ca.r * f,
					g = c1.ca.g * f,
					b = c1.ca.b * f,
					a = c1.ca.a * f
				},
				cb = 
				{
					r = c1.cb.r * f,
					g = c1.cb.g * f,
					b = c1.cb.b * f,
					a = c1.cb.a * f
				}
			};
		}
	}
}
