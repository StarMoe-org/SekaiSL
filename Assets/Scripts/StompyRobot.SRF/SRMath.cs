using System;
using ReSekai.Decompiler;
using UnityEngine;

public static class SRMath
{
	public enum EaseType
	{
		Linear,
		QuadEaseOut,
		QuadEaseIn,
		QuadEaseInOut,
		QuadEaseOutIn,
		ExpoEaseOut,
		ExpoEaseIn,
		ExpoEaseInOut,
		ExpoEaseOutIn,
		CubicEaseOut,
		CubicEaseIn,
		CubicEaseInOut,
		CubicEaseOutIn,
		QuartEaseOut,
		QuartEaseIn,
		QuartEaseInOut,
		QuartEaseOutIn,
		QuintEaseOut,
		QuintEaseIn,
		QuintEaseInOut,
		QuintEaseOutIn,
		CircEaseOut,
		CircEaseIn,
		CircEaseInOut,
		CircEaseOutIn,
		SineEaseOut,
		SineEaseIn,
		SineEaseInOut,
		SineEaseOutIn,
		ElasticEaseOut,
		ElasticEaseIn,
		ElasticEaseInOut,
		ElasticEaseOutIn,
		BounceEaseOut,
		BounceEaseIn,
		BounceEaseInOut,
		BounceEaseOutIn,
		BackEaseOut,
		BackEaseIn,
		BackEaseInOut,
		BackEaseOutIn
	}

	private static class TweenFunctions
	{
		public static float Linear(float t, float b, float c, float d)
		{
			return t * c / d + b;
		}

		public static float ExpoEaseOut(float t, float b, float c, float d)
		{
			if (t == d)
			{
				return b + c;
			}
			return (1f - global::ReSekai.Decompiler.NativeImports.exp2f(t * -10f / d)) * c + b;
		}

		public static float ExpoEaseIn(float t, float b, float c, float d)
		{
			if (t == 0f)
			{
				return b;
			}
			return global::ReSekai.Decompiler.NativeImports.exp2f((t / d + -1f) * 10f) * c + b;
		}

		public static float ExpoEaseInOut(float t, float b, float c, float d)
		{
			if (t == 0f)
			{
				return b;
			}
			if (t == d)
			{
				return b + c;
			}
			return c * 0.5f * ((!(t / (d * 0.5f) < 1f)) ? (2f - global::ReSekai.Decompiler.NativeImports.exp2f((t / (d * 0.5f) + -1f) * -10f)) : global::ReSekai.Decompiler.NativeImports.exp2f((t / (d * 0.5f) + -1f) * 10f)) + b;
		}

		public static float ExpoEaseOutIn(float t, float b, float c, float d)
		{
			if (d * 0.5f > t)
			{
				if (t + t == d)
				{
					return c * 0.5f + b;
				}
				return c * 0.5f * (1f - global::ReSekai.Decompiler.NativeImports.exp2f((t + t) * -10f / d)) + b;
			}
			if (t + t - d == 0f)
			{
				return c * 0.5f + b;
			}
			return c * 0.5f + b + c * 0.5f * global::ReSekai.Decompiler.NativeImports.exp2f(((t + t - d) / d + -1f) * 10f);
		}

		public static float CircEaseOut(float t, float b, float c, float d)
		{
			return (float)global::System.Math.Sqrt(1f - (t / d + -1f) * (t / d + -1f)) * c + b;
		}

		public static float CircEaseIn(float t, float b, float c, float d)
		{
			return b - ((float)global::System.Math.Sqrt(1f - t / d * (t / d)) + -1f) * c;
		}

		public static float CircEaseInOut(float t, float b, float c, float d)
		{
			return ((!(t / (d * 0.5f) < 1f)) ? 0.5f : (-0.5f)) * c * ((float)global::System.Math.Sqrt(1f - ((!(t / (d * 0.5f) < 1f)) ? ((t / (d * 0.5f) + -2f) * (t / (d * 0.5f) + -2f)) : (t / (d * 0.5f) * (t / (d * 0.5f))))) + ((!(t / (d * 0.5f) < 1f)) ? 1f : (-1f))) + b;
		}

		public static float CircEaseOutIn(float t, float b, float c, float d)
		{
			if (d * 0.5f > t)
			{
				return c * 0.5f * (float)global::System.Math.Sqrt(1f - ((t + t) / d + -1f) * ((t + t) / d + -1f)) + b;
			}
			return c * 0.5f + b - c * 0.5f * ((float)global::System.Math.Sqrt(1f - (t + t - d) / d * ((t + t - d) / d)) + -1f);
		}

		public static float QuadEaseOut(float t, float b, float c, float d)
		{
			return b - t / d * c * (t / d + -2f);
		}

		public static float QuadEaseIn(float t, float b, float c, float d)
		{
			return t / d * (t / d * c) + b;
		}

		public static float QuadEaseInOut(float t, float b, float c, float d)
		{
			return ((!(t / (d * 0.5f) < 1f)) ? (c * -0.5f * ((t / (d * 0.5f) + -1f) * (t / (d * 0.5f) + -1f + -2f) + -1f)) : (t / (d * 0.5f) * (c * 0.5f * (t / (d * 0.5f))))) + b;
		}

		public static float QuadEaseOutIn(float t, float b, float c, float d)
		{
			float num;
			float num2;
			if (d * 0.5f > t)
			{
				num = b;
				num2 = c * -0.5f * ((t + t) / d) * ((t + t) / d + -2f);
			}
			else
			{
				num = c * 0.5f + b;
				num2 = (t + t - d) / d * (c * 0.5f * ((t + t - d) / d));
			}
			return num + num2;
		}

		public static float SineEaseOut(float t, float b, float c, float d)
		{
			return global::ReSekai.Decompiler.NativeImports.sinf(t / d * ((float)3.141592653589793 / 2f)) * c + b;
		}

		public static float SineEaseIn(float t, float b, float c, float d)
		{
			return c - global::ReSekai.Decompiler.NativeImports.cosf(t / d * ((float)3.141592653589793 / 2f)) * c + b;
		}

		public static float SineEaseInOut(float t, float b, float c, float d)
		{
			float num;
			float num2;
			if (t / (d * 0.5f) < 1f)
			{
				num = global::ReSekai.Decompiler.NativeImports.sinf(t / (d * 0.5f) * (float)3.141592653589793 * 0.5f);
				num2 = c * 0.5f;
			}
			else
			{
				float num3 = global::ReSekai.Decompiler.NativeImports.cosf((t / (d * 0.5f) + -1f) * (float)3.141592653589793 * 0.5f);
				num2 = c * -0.5f;
				num = num3 + -2f;
			}
			return num2 * num + b;
		}

		public static float SineEaseOutIn(float t, float b, float c, float d)
		{
			if (d * 0.5f > t)
			{
				return c * 0.5f * global::ReSekai.Decompiler.NativeImports.sinf((t + t) / d * ((float)3.141592653589793 / 2f)) + b;
			}
			return c * 0.5f + b + (c * 0.5f - c * 0.5f * global::ReSekai.Decompiler.NativeImports.cosf((t + t - d) / d * ((float)3.141592653589793 / 2f)));
		}

		public static float CubicEaseOut(float t, float b, float c, float d)
		{
			return ((t / d + -1f) * ((t / d + -1f) * (t / d + -1f)) + 1f) * c + b;
		}

		public static float CubicEaseIn(float t, float b, float c, float d)
		{
			return t / d * (t / d * (t / d * c)) + b;
		}

		public static float CubicEaseInOut(float t, float b, float c, float d)
		{
			return ((!(t / (d * 0.5f) < 1f)) ? (c * 0.5f * ((t / (d * 0.5f) + -2f) * ((t / (d * 0.5f) + -2f) * (t / (d * 0.5f) + -2f)) + 2f)) : (t / (d * 0.5f) * (t / (d * 0.5f) * (c * 0.5f * (t / (d * 0.5f)))))) + b;
		}

		public static float CubicEaseOutIn(float t, float b, float c, float d)
		{
			float num;
			float num2;
			if (d * 0.5f > t)
			{
				num = c * 0.5f * (((t + t) / d + -1f) * (((t + t) / d + -1f) * ((t + t) / d + -1f)) + 1f);
				num2 = b;
			}
			else
			{
				num = c * 0.5f + b;
				num2 = (t + t - d) / d * ((t + t - d) / d * (c * 0.5f * ((t + t - d) / d)));
			}
			return num + num2;
		}

		public static float QuartEaseOut(float t, float b, float c, float d)
		{
			return b - ((t / d + -1f) * ((t / d + -1f) * ((t / d + -1f) * (t / d + -1f))) + -1f) * c;
		}

		public static float QuartEaseIn(float t, float b, float c, float d)
		{
			return t / d * (t / d * (t / d * (t / d * c))) + b;
		}

		public static float QuartEaseInOut(float t, float b, float c, float d)
		{
			return ((!(t / (d * 0.5f) < 1f)) ? (c * -0.5f * ((t / (d * 0.5f) + -2f) * ((t / (d * 0.5f) + -2f) * ((t / (d * 0.5f) + -2f) * (t / (d * 0.5f) + -2f))) + -2f)) : (t / (d * 0.5f) * (t / (d * 0.5f) * (t / (d * 0.5f) * (c * 0.5f * (t / (d * 0.5f))))))) + b;
		}

		public static float QuartEaseOutIn(float t, float b, float c, float d)
		{
			float num;
			float num2;
			if (d * 0.5f > t)
			{
				num = b;
				num2 = c * -0.5f * (((t + t) / d + -1f) * (((t + t) / d + -1f) * (((t + t) / d + -1f) * ((t + t) / d + -1f))) + -1f);
			}
			else
			{
				num = c * 0.5f + b;
				num2 = (t + t - d) / d * ((t + t - d) / d * ((t + t - d) / d * (c * 0.5f * ((t + t - d) / d))));
			}
			return num + num2;
		}

		public static float QuintEaseOut(float t, float b, float c, float d)
		{
			return ((t / d + -1f) * ((t / d + -1f) * ((t / d + -1f) * ((t / d + -1f) * (t / d + -1f)))) + 1f) * c + b;
		}

		public static float QuintEaseIn(float t, float b, float c, float d)
		{
			return t / d * (t / d * (t / d * (t / d * (t / d * c)))) + b;
		}

		public static float QuintEaseInOut(float t, float b, float c, float d)
		{
			return ((!(t / (d * 0.5f) < 1f)) ? (c * 0.5f * ((t / (d * 0.5f) + -2f) * ((t / (d * 0.5f) + -2f) * ((t / (d * 0.5f) + -2f) * ((t / (d * 0.5f) + -2f) * (t / (d * 0.5f) + -2f)))) + 2f)) : (t / (d * 0.5f) * (t / (d * 0.5f) * (t / (d * 0.5f) * (t / (d * 0.5f) * (c * 0.5f * (t / (d * 0.5f)))))))) + b;
		}

		public static float QuintEaseOutIn(float t, float b, float c, float d)
		{
			float num;
			float num2;
			if (d * 0.5f > t)
			{
				num = c * 0.5f * (((t + t) / d + -1f) * (((t + t) / d + -1f) * (((t + t) / d + -1f) * (((t + t) / d + -1f) * ((t + t) / d + -1f)))) + 1f);
				num2 = b;
			}
			else
			{
				num = c * 0.5f + b;
				num2 = (t + t - d) / d * ((t + t - d) / d * ((t + t - d) / d * ((t + t - d) / d * (c * 0.5f * ((t + t - d) / d)))));
			}
			return num + num2;
		}

		public static float ElasticEaseOut(float t, float b, float c, float d)
		{
			if (t / d == 1f)
			{
				return b + c;
			}
			return global::ReSekai.Decompiler.NativeImports.exp2f(t / d * -10f) * c * global::ReSekai.Decompiler.NativeImports.sinf((t / d * d + d * 0.3f * -0.25f) * ((float)3.141592653589793 * 2f) / (d * 0.3f)) + c + b;
		}

		public static float ElasticEaseIn(float t, float b, float c, float d)
		{
			if (t / d == 1f)
			{
				return b + c;
			}
			return b + global::ReSekai.Decompiler.NativeImports.exp2f((t / d + -1f) * 10f) * c * global::ReSekai.Decompiler.NativeImports.sinf(((t / d + -1f) * d + d * 0.3f * -0.25f) * ((float)3.141592653589793 * -2f) / (d * 0.3f));
		}

		public static float ElasticEaseInOut(float t, float b, float c, float d)
		{
			if (t / (d * 0.5f) == 2f)
			{
				return b + c;
			}
			if (t / (d * 0.5f) < 1f)
			{
				return b + global::ReSekai.Decompiler.NativeImports.exp2f((t / (d * 0.5f) + -1f) * 10f) * c * global::ReSekai.Decompiler.NativeImports.sinf(((t / (d * 0.5f) + -1f) * d - d * 0.45000002f * 0.25f) * ((float)3.141592653589793 * -2f) / (d * 0.45000002f)) * 0.5f;
			}
			return global::ReSekai.Decompiler.NativeImports.exp2f((t / (d * 0.5f) + -1f) * -10f) * c * global::ReSekai.Decompiler.NativeImports.sinf(((t / (d * 0.5f) + -1f) * d - d * 0.45000002f * 0.25f) * ((float)3.141592653589793 * 2f) / (d * 0.45000002f)) * 0.5f + c + b;
		}

		public static float ElasticEaseOutIn(float t, float b, float c, float d)
		{
			if (d * 0.5f > t)
			{
				if ((t + t) / d == 1f)
				{
					return c * 0.5f + b;
				}
				return c * 0.5f + c * 0.5f * global::ReSekai.Decompiler.NativeImports.exp2f((t + t) / d * -10f) * global::ReSekai.Decompiler.NativeImports.sinf(((t + t) / d * d + d * 0.3f * -0.25f) * ((float)3.141592653589793 * 2f) / (d * 0.3f)) + b;
			}
			if ((t + t - d) / d == 1f)
			{
				return c * 0.5f + (c * 0.5f + b);
			}
			return c * 0.5f + b + c * 0.5f * global::ReSekai.Decompiler.NativeImports.exp2f(((t + t - d) / d + -1f) * 10f) * global::ReSekai.Decompiler.NativeImports.sinf((((t + t - d) / d + -1f) * d + d * 0.3f * -0.25f) * ((float)3.141592653589793 * -2f) / (d * 0.3f));
		}

		public static float BounceEaseOut(float t, float b, float c, float d)
		{
			float num;
			if (t / d < 372f / 1023f)
			{
				num = t / d * (t / d * 7.5625f);
			}
			else
			{
				float num2;
				float num3;
				if ((double)(t / d) < 744.0 / 1023.0)
				{
					num2 = (t / d + -558f / 1023f) * ((t / d + -558f / 1023f) * 7.5625f);
					num3 = 0.75f;
				}
				else if ((double)(t / d) < 930.0 / 1023.0)
				{
					num2 = (t / d + -837f / 1023f) * ((t / d + -837f / 1023f) * 7.5625f);
					num3 = 0.9375f;
				}
				else
				{
					num2 = (t / d + -21f / 22f) * ((t / d + -21f / 22f) * 7.5625f);
					num3 = 63f / 64f;
				}
				num = num2 + num3;
			}
			return num * c + b;
		}

		public static float BounceEaseIn(float t, float b, float c, float d)
		{
			return c - BounceEaseOut(d - t, 0f, c, d) + b;
		}

		public static float BounceEaseInOut(float t, float b, float c, float d)
		{
			return ((!(d * 0.5f > t)) ? (c * 0.5f + BounceEaseOut(t + t - d, 0f, c, d) * 0.5f) : ((c - BounceEaseOut(d - (t + t), 0f, c, d) + 0f) * 0.5f)) + b;
		}

		public static float BounceEaseOutIn(float t, float b, float c, float d)
		{
			if (d * 0.5f > t)
			{
				return BounceEaseOut(t + t, b, c * 0.5f, d);
			}
			return c * 0.5f + b + (c * 0.5f - BounceEaseOut(d - (t + t - d), 0f, c * 0.5f, d));
		}

		public static float BackEaseOut(float t, float b, float c, float d)
		{
			return ((t / d + -1f) * (t / d + -1f) * ((t / d + -1f) * 2.70158f + 1.70158f) + 1f) * c + b;
		}

		public static float BackEaseIn(float t, float b, float c, float d)
		{
			return t / d * (t / d * c) * (t / d * 2.70158f + -1.70158f) + b;
		}

		public static float BackEaseInOut(float t, float b, float c, float d)
		{
			return c * 0.5f * ((!(t / (d * 0.5f) < 1f)) ? ((t / (d * 0.5f) + -2f) * (t / (d * 0.5f) + -2f) * ((t / (d * 0.5f) + -2f) * 3.5949094f + 2.5949094f) + 2f) : (t / (d * 0.5f) * (t / (d * 0.5f)) * (t / (d * 0.5f) * 3.5949094f + -2.5949094f))) + b;
		}

		public static float BackEaseOutIn(float t, float b, float c, float d)
		{
			float num;
			float num2;
			if (d * 0.5f > t)
			{
				num = c * 0.5f * (((t + t) / d + -1f) * ((t + t) / d + -1f) * (((t + t) / d + -1f) * 2.70158f + 1.70158f) + 1f);
				num2 = b;
			}
			else
			{
				num = c * 0.5f + b;
				num2 = (t + t - d) / d * (c * 0.5f * ((t + t - d) / d)) * ((t + t - d) / d * 2.70158f + -1.70158f);
			}
			return num + num2;
		}
	}

	public static float LerpUnclamped(float from, float to, float t)
	{
		return to * t + (1f - t) * from;
	}

	public static global::UnityEngine.Vector3 LerpUnclamped(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to, float t)
	{
		return new global::UnityEngine.Vector3
		{
			x = to.x * t + from.x * (1f - t),
			y = to.y * t + from.y * (1f - t),
			z = to.z * t + from.z * (1f - t)
		};
	}

	public static float FacingNormalized(global::UnityEngine.Vector3 dir1, global::UnityEngine.Vector3 dir2)
	{
		float num3;
		float num4;
		float num5;
		if ((float)global::System.Math.Sqrt(dir1.z * dir1.z + (dir1.x * dir1.x + dir1.y * dir1.y)) > 1E-05f)
		{
			float num = dir1.z / (float)global::System.Math.Sqrt(dir1.z * dir1.z + (dir1.x * dir1.x + dir1.y * dir1.y));
			float num2 = dir1.x / (float)global::System.Math.Sqrt(dir1.z * dir1.z + (dir1.x * dir1.x + dir1.y * dir1.y));
			num3 = dir1.y / (float)global::System.Math.Sqrt(dir1.z * dir1.z + (dir1.x * dir1.x + dir1.y * dir1.y));
			num4 = num2;
			num5 = num;
		}
		else
		{
			num4 = global::UnityEngine.Vector3.zero.x;
			num3 = global::UnityEngine.Vector3.zero.y;
			num5 = global::UnityEngine.Vector3.zero.z;
		}
		float num8;
		float num9;
		float num10;
		if ((float)global::System.Math.Sqrt(dir2.z * dir2.z + (dir2.x * dir2.x + dir2.y * dir2.y)) > 1E-05f)
		{
			float num6 = dir2.z / (float)global::System.Math.Sqrt(dir2.z * dir2.z + (dir2.x * dir2.x + dir2.y * dir2.y));
			float num7 = dir2.x / (float)global::System.Math.Sqrt(dir2.z * dir2.z + (dir2.x * dir2.x + dir2.y * dir2.y));
			num8 = dir2.y / (float)global::System.Math.Sqrt(dir2.z * dir2.z + (dir2.x * dir2.x + dir2.y * dir2.y));
			num9 = num7;
			num10 = num6;
		}
		else
		{
			num9 = global::UnityEngine.Vector3.zero.x;
			num8 = global::UnityEngine.Vector3.zero.y;
			num10 = global::UnityEngine.Vector3.zero.z;
		}
		float result;
		if (!((num5 * num10 + (num4 * num9 + num3 * num8) + 1f) * 0.5f < 0f))
		{
			float num11 = (num5 * num10 + (num4 * num9 + num3 * num8) + 1f) * 0.5f;
			float num12 = 1f;
			float num13 = num11;
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			result = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
		}
		else
		{
			result = 0f;
		}
		return result;
	}

	public static float WrapAngle(float angle)
	{
		if (!(angle <= -180f))
		{
			if (!(angle > 180f))
			{
				return angle;
			}
			return angle + -360f;
		}
		return angle + 360f;
	}

	public static float NearestAngle(float to, float angle1, float angle2)
	{
		float num6;
		if (!(angle1 - to + (float)global::System.Math.Floor((angle1 - to) / 360f) * -360f < 0f))
		{
			float num = angle1 - to + (float)global::System.Math.Floor((angle1 - to) / 360f) * -360f;
			float num2 = 360f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
		}
		else
		{
			num6 = 0f;
		}
		float value;
		if (num6 > 180f)
		{
			float num12;
			if (!(angle1 - to + (float)global::System.Math.Floor((angle1 - to) / 360f) * -360f < 0f))
			{
				float num7 = angle1 - to + (float)global::System.Math.Floor((angle1 - to) / 360f) * -360f;
				float num8 = 360f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
			}
			else
			{
				num12 = 0f;
			}
			value = num12 + -360f;
		}
		else if (!(angle1 - to + (float)global::System.Math.Floor((angle1 - to) / 360f) * -360f < 0f))
		{
			float num13 = angle1 - to + (float)global::System.Math.Floor((angle1 - to) / 360f) * -360f;
			float num14 = 360f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			value = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
		}
		else
		{
			value = 0f;
		}
		float num18 = global::System.Math.Abs(value);
		float num24;
		if (!(angle2 - to + (float)global::System.Math.Floor((angle2 - to) / 360f) * -360f < 0f))
		{
			float num19 = angle2 - to + (float)global::System.Math.Floor((angle2 - to) / 360f) * -360f;
			float num20 = 360f;
			float num21 = num19;
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
			uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
		}
		else
		{
			num24 = 0f;
		}
		float value2;
		if (num24 > 180f)
		{
			float num30;
			if (!(angle2 - to + (float)global::System.Math.Floor((angle2 - to) / 360f) * -360f < 0f))
			{
				float num25 = angle2 - to + (float)global::System.Math.Floor((angle2 - to) / 360f) * -360f;
				float num26 = 360f;
				float num27 = num25;
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
			}
			else
			{
				num30 = 0f;
			}
			value2 = num30 + -360f;
		}
		else if (!(angle2 - to + (float)global::System.Math.Floor((angle2 - to) / 360f) * -360f < 0f))
		{
			float num31 = angle2 - to + (float)global::System.Math.Floor((angle2 - to) / 360f) * -360f;
			float num32 = 360f;
			float num33 = num31;
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
			uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			value2 = ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 < num32)) ? num32 : num33))))));
		}
		else
		{
			value2 = 0f;
		}
		return (!(num18 > global::System.Math.Abs(value2))) ? angle1 : angle2;
	}

	public static int Wrap(int max, int value)
	{
		if ((uint)max >> 31 << 31 == 0)
		{
			int num = value;
			while (0 - max + (num + max) < 0)
			{
				num += max;
			}
			int num2 = num + max;
			while (num2 - max >= max)
			{
				num2 -= max;
			}
			return num2 - max;
		}
		throw new global::System.ArgumentOutOfRangeException("max", "max must be greater than 0");
	}

	public static float Wrap(float max, float value)
	{
		while (true)
		{
		}
	}

	public static float Average(float v1, float v2)
	{
		return (v1 + v2) * 0.5f;
	}

	public static float Angle(global::UnityEngine.Vector2 direction)
	{
		float x = global::UnityEngine.Vector3.up.x;
		float y = global::UnityEngine.Vector3.up.y;
		float z = global::UnityEngine.Vector3.up.z;
		float num;
		if ((float)global::System.Math.Sqrt((direction.x * direction.x + direction.y * direction.y + 0f) * (z * z + (x * x + y * y))) < 1E-15f)
		{
			num = 0f;
		}
		else
		{
			float num7;
			if (!((z * 0f + (direction.x * x + direction.y * y)) / (float)global::System.Math.Sqrt((direction.x * direction.x + direction.y * direction.y + 0f) * (z * z + (x * x + y * y))) < -1f))
			{
				float num2 = (z * 0f + (direction.x * x + direction.y * y)) / (float)global::System.Math.Sqrt((direction.x * direction.x + direction.y * direction.y + 0f) * (z * z + (x * x + y * y)));
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				num7 = -1f;
			}
			num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
		}
		float x2 = global::UnityEngine.Vector3.up.x;
		float y2 = global::UnityEngine.Vector3.up.y;
		return (!(direction.x * y2 - direction.y * x2 > 0f)) ? num : (-num);
	}

	public static float Ease(float from, float to, float t, EaseType type)
	{
		if ((uint)type <= 40u)
		{
			float num4;
			float num3;
			float num;
			float num10;
			float num6;
			float num7;
			float num14;
			float num13;
			switch (type)
			{
			case EaseType.BackEaseOutIn:
				return TweenFunctions.BackEaseOutIn(t, from, to, 1f);
			case EaseType.BackEaseInOut:
				if (t + t < 1f)
				{
					num4 = to * 0.5f;
					num3 = (t + t) * (t + t) * ((t + t) * 3.5949094f + -2.5949094f);
					goto IL_1136;
				}
				num = to * 0.5f * ((t + t + -2f) * (t + t + -2f) * ((t + t + -2f) * 3.5949094f + 2.5949094f) + 2f);
				break;
			case EaseType.BackEaseIn:
				num = to * t * t * (t * 2.70158f + -1.70158f);
				break;
			case EaseType.BackEaseOut:
				num10 = (t + -1f) * (t + -1f) * ((t + -1f) * 2.70158f + 1.70158f);
				goto IL_100d;
			case EaseType.BounceEaseOutIn:
				return TweenFunctions.BounceEaseOutIn(t, from, to, 1f);
			case EaseType.BounceEaseInOut:
				return TweenFunctions.BounceEaseInOut(t, from, to, 1f);
			case EaseType.BounceEaseIn:
				num = to - TweenFunctions.BounceEaseOut(1f - t, 0f, to, 1f);
				break;
			case EaseType.BounceEaseOut:
				return TweenFunctions.BounceEaseOut(t, from, to, 1f);
			case EaseType.ElasticEaseOutIn:
				return TweenFunctions.ElasticEaseOutIn(t, from, to, 1f);
			case EaseType.ElasticEaseInOut:
				return TweenFunctions.ElasticEaseInOut(t, from, to, 1f);
			case EaseType.ElasticEaseIn:
			{
				if (t == 1f)
				{
					goto IL_1210;
				}
				float num5 = global::ReSekai.Decompiler.NativeImports.exp2f((t + -1f) * 10f);
				num6 = global::ReSekai.Decompiler.NativeImports.sinf((t + -1f + -0.075f) * ((float)3.141592653589793 * -2f) / 0.3f);
				num7 = num5 * to;
				goto IL_12d3;
			}
			case EaseType.ElasticEaseOut:
				if (t == 1f)
				{
					goto IL_1210;
				}
				num = global::ReSekai.Decompiler.NativeImports.exp2f(t * -10f) * to * global::ReSekai.Decompiler.NativeImports.sinf((t + -0.075f) * ((float)3.141592653589793 * 2f) / 0.3f) + to;
				break;
			case EaseType.SineEaseOutIn:
				if (t < 0.5f)
				{
					num = to * 0.5f * global::ReSekai.Decompiler.NativeImports.sinf((t + t) * ((float)3.141592653589793 / 2f));
					break;
				}
				return to * 0.5f + from + (to * 0.5f - to * 0.5f * global::ReSekai.Decompiler.NativeImports.cosf((t + t + -1f) * ((float)3.141592653589793 / 2f)));
			case EaseType.SineEaseInOut:
				if (t + t < 1f)
				{
					num3 = global::ReSekai.Decompiler.NativeImports.sinf((t + t) * (float)3.141592653589793 * 0.5f);
					num4 = to * 0.5f;
				}
				else
				{
					float num12 = global::ReSekai.Decompiler.NativeImports.cosf((t + t + -1f) * (float)3.141592653589793 * 0.5f);
					num4 = to * -0.5f;
					num3 = num12 + -2f;
				}
				goto IL_1136;
			case EaseType.SineEaseIn:
				num = to - global::ReSekai.Decompiler.NativeImports.cosf(t * ((float)3.141592653589793 / 2f)) * to;
				break;
			case EaseType.SineEaseOut:
				num = global::ReSekai.Decompiler.NativeImports.sinf(t * ((float)3.141592653589793 / 2f)) * to;
				break;
			case EaseType.CircEaseOutIn:
				if (t < 0.5f)
				{
					float num9 = to * 0.5f;
					num3 = (float)global::System.Math.Sqrt(1f - (t + t + -1f) * (t + t + -1f));
					num4 = num9;
					goto IL_1136;
				}
				return to * 0.5f + from - to * 0.5f * ((float)global::System.Math.Sqrt(1f - (t + t + -1f) * (t + t + -1f)) + -1f);
			case EaseType.CircEaseInOut:
			{
				float num2 = ((!(t + t < 1f)) ? 0.5f : (-0.5f)) * to;
				num3 = (float)global::System.Math.Sqrt(1f - ((!(t + t < 1f)) ? ((t + t + -2f) * (t + t + -2f)) : ((t + t) * (t + t)))) + ((!(t + t < 1f)) ? 1f : (-1f));
				num4 = num2;
				goto IL_1136;
			}
			case EaseType.CircEaseIn:
				return from - ((float)global::System.Math.Sqrt(1f - t * t) + -1f) * to;
			case EaseType.CircEaseOut:
				num = (float)global::System.Math.Sqrt(1f - (t + -1f) * (t + -1f)) * to;
				break;
			case EaseType.QuintEaseOutIn:
				return TweenFunctions.QuintEaseOutIn(t, from, to, 1f);
			case EaseType.QuintEaseInOut:
			{
				if (t + t < 1f)
				{
					num14 = (t + t) * ((t + t) * (to * 0.5f * (t + t)));
					goto IL_0b12;
				}
				float num11 = (t + t + -2f) * ((t + t + -2f) * ((t + t + -2f) * (t + t + -2f)));
				num4 = to * 0.5f;
				num3 = (t + t + -2f) * num11 + 2f;
				goto IL_1136;
			}
			case EaseType.QuintEaseIn:
				num13 = to * t * t * t;
				goto IL_0bc7;
			case EaseType.QuintEaseOut:
				num = ((t + -1f) * ((t + -1f) * ((t + -1f) * ((t + -1f) * (t + -1f)))) + 1f) * to;
				break;
			case EaseType.QuartEaseOutIn:
				if (!(t < 0.5f))
				{
					return to * 0.5f + from + (t + t + -1f) * ((t + t + -1f) * ((t + t + -1f) * (to * 0.5f * (t + t + -1f))));
				}
				return from + to * -0.5f * ((t + t + -1f) * ((t + t + -1f) * ((t + t + -1f) * (t + t + -1f))) + -1f);
			case EaseType.QuartEaseInOut:
				if (t + t < 1f)
				{
					num14 = (t + t) * (to * 0.5f * (t + t));
					goto IL_0b12;
				}
				num = to * -0.5f * ((t + t + -2f) * ((t + t + -2f) * ((t + t + -2f) * (t + t + -2f))) + -2f);
				break;
			case EaseType.QuartEaseIn:
				num13 = to * t * t;
				goto IL_0bc7;
			case EaseType.QuartEaseOut:
				return from - ((t + -1f) * ((t + -1f) * ((t + -1f) * (t + -1f))) + -1f) * to;
			case EaseType.CubicEaseOutIn:
				if (t < 0.5f)
				{
					num4 = to * 0.5f;
					num3 = (t + t + -1f) * ((t + t + -1f) * (t + t + -1f)) + 1f;
					goto IL_1136;
				}
				return to * 0.5f + from + (t + t + -1f) * ((t + t + -1f) * (to * 0.5f * (t + t + -1f)));
			case EaseType.CubicEaseInOut:
			{
				if (t + t < 1f)
				{
					num = (t + t) * ((t + t) * (to * 0.5f * (t + t)));
					break;
				}
				float num11 = (t + t + -2f) * (t + t + -2f);
				num4 = to * 0.5f;
				num3 = (t + t + -2f) * num11 + 2f;
				goto IL_1136;
			}
			case EaseType.CubicEaseIn:
				num = to * t * t * t;
				break;
			case EaseType.CubicEaseOut:
				num10 = (t + -1f) * ((t + -1f) * (t + -1f));
				goto IL_100d;
			case EaseType.ExpoEaseOutIn:
				return TweenFunctions.ExpoEaseOutIn(t, from, to, 1f);
			case EaseType.ExpoEaseInOut:
				if (t == 0f)
				{
					return from;
				}
				if (t == 1f)
				{
					goto IL_1210;
				}
				if (t + t < 1f)
				{
					num3 = global::ReSekai.Decompiler.NativeImports.exp2f((t + t + -1f) * 10f);
					num4 = to * 0.5f;
				}
				else
				{
					float num8 = global::ReSekai.Decompiler.NativeImports.exp2f((t + t + -1f) * -10f);
					num4 = to * 0.5f;
					num3 = 2f - num8;
				}
				goto IL_1136;
			case EaseType.ExpoEaseIn:
				if (t == 0f)
				{
					return from;
				}
				num = global::ReSekai.Decompiler.NativeImports.exp2f((t + -1f) * 10f) * to;
				break;
			case EaseType.ExpoEaseOut:
				if (t == 1f)
				{
					goto IL_1210;
				}
				num = (1f - global::ReSekai.Decompiler.NativeImports.exp2f(t * -10f)) * to;
				break;
			case EaseType.QuadEaseOutIn:
				if (t < 0.5f)
				{
					num7 = to * -0.5f * (t + t);
					num6 = t + t + -2f;
					goto IL_12d3;
				}
				return to * 0.5f + from + (t + t + -1f) * (to * 0.5f * (t + t + -1f));
			case EaseType.QuadEaseInOut:
				num = ((!(t + t < 1f)) ? (to * -0.5f * ((t + t + -1f) * (t + t + -1f + -2f) + -1f)) : ((t + t) * (to * 0.5f * (t + t))));
				break;
			case EaseType.QuadEaseIn:
				num = to * t * t;
				break;
			case EaseType.QuadEaseOut:
				return from - to * t * (t + -2f);
			default:
				{
					num = to * t;
					break;
				}
				IL_1210:
				return from + to;
				IL_12d3:
				return from + num7 * num6;
				IL_1136:
				num = num4 * num3;
				break;
				IL_100d:
				num = (num10 + 1f) * to;
				break;
				IL_0bc7:
				num = num13 * t * t;
				break;
				IL_0b12:
				num = (t + t) * ((t + t) * num14);
				break;
			}
			return num + from;
		}
		throw new global::System.ArgumentOutOfRangeException("type");
	}

	public static float SpringLerp(float strength, float deltaTime)
	{
		double num3;
		if (!(deltaTime * 1000f >= 0f))
		{
			if ((((double)(deltaTime * 1000f) != global::System.Math.Truncate(deltaTime * 1000f)) ? ((double)(deltaTime * 1000f) - global::System.Math.Truncate(deltaTime * 1000f)) : (((double)(deltaTime * 1000f) == 0.0) ? ((double)(deltaTime * 1000f)) : ((!((double)(deltaTime * 1000f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
			{
				double num = -1.0;
				double num2 = global::System.Math.Truncate(deltaTime * 1000f);
				num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(deltaTime * 1000f) + num) : global::System.Math.Truncate(deltaTime * 1000f));
			}
			else
			{
				num3 = global::System.Math.Ceiling((double)(deltaTime * 1000f) + -0.5);
			}
		}
		else if ((((double)(deltaTime * 1000f) != global::System.Math.Truncate(deltaTime * 1000f)) ? ((double)(deltaTime * 1000f) - global::System.Math.Truncate(deltaTime * 1000f)) : (((double)(deltaTime * 1000f) == 0.0) ? ((double)(deltaTime * 1000f)) : ((!((double)(deltaTime * 1000f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
		{
			double num = 1.0;
			double num4 = global::System.Math.Truncate(deltaTime * 1000f);
			num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(deltaTime * 1000f) + num) : global::System.Math.Truncate(deltaTime * 1000f));
		}
		else
		{
			num3 = global::System.Math.Floor((double)(deltaTime * 1000f) + 0.5);
		}
		int num5;
		if (num3 == double.PositiveInfinity)
		{
			num5 = int.MinValue;
		}
		else
		{
			double num6 = num3;
			num5 = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
		}
		if (num5 >= 1)
		{
			int num7;
			if (num3 == double.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				double num8 = num3;
				num7 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
			}
			float num9 = 0f;
			int num10 = num7;
			while (num10 != 1)
			{
				int num11 = num10 + -1;
				float num12 = num9;
				float num18;
				if (!(strength * 0.001f < 0f))
				{
					float num13 = strength * 0.001f;
					float num14 = 1f;
					float num15 = num13;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					num18 = 0f;
				}
				num9 = num12 + num18 * (1f - num9);
				num10 = num11;
			}
			float num19 = num9;
			float num25;
			if (!(strength * 0.001f < 0f))
			{
				float num20 = strength * 0.001f;
				float num21 = 1f;
				float num22 = num20;
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
			}
			else
			{
				num25 = 0f;
			}
			return num19 + num25 * (1f - num9);
		}
		return 0f;
	}

	public static float SpringLerp(float from, float to, float strength, float deltaTime)
	{
		float num = SpringLerp(strength, deltaTime);
		float num2 = to - from;
		float num7;
		if (!(num < 0f))
		{
			float num3 = 1f;
			float num4 = num;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
		}
		else
		{
			num7 = 0f;
		}
		return num2 * num7 + from;
	}

	public static global::UnityEngine.Vector3 SpringLerp(global::UnityEngine.Vector3 from, global::UnityEngine.Vector3 to, float strength, float deltaTime)
	{
		float num = SpringLerp(strength, deltaTime);
		global::UnityEngine.Vector3 result = default;
		float x = from.x;
		float num2 = to.x - from.x;
		float num7;
		if (!(num < 0f))
		{
			float num3 = 1f;
			float num4 = num;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
		}
		else
		{
			num7 = 0f;
		}
		result.x = x + num2 * num7;
		float y = from.y;
		float num8 = to.y - from.y;
		float num13;
		if (!(num < 0f))
		{
			float num9 = 1f;
			float num10 = num;
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
		}
		else
		{
			num13 = 0f;
		}
		result.y = y + num8 * num13;
		float z = from.z;
		float num14 = to.z - from.z;
		float num19;
		if (!(num < 0f))
		{
			float num15 = 1f;
			float num16 = num;
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
		}
		else
		{
			num19 = 0f;
		}
		result.z = z + num14 * num19;
		return result;
	}

	public static global::UnityEngine.Quaternion SpringLerp(global::UnityEngine.Quaternion from, global::UnityEngine.Quaternion to, float strength, float deltaTime)
	{
		return global::UnityEngine.Quaternion.Slerp(from, to, SpringLerp(strength, deltaTime));
	}

	public static float SmoothClamp(float value, float min, float max, float scrollMax, EaseType easeType = EaseType.ExpoEaseOut)
	{
		if (value < min)
		{
			return value;
		}
		float num6;
		if (!((value - min) / (scrollMax - min) < 0f))
		{
			float num = (value - min) / (scrollMax - min);
			float num2 = 1f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
		}
		else
		{
			num6 = 0f;
		}
		global::UnityEngine.Debug.Log(num6);
		float t;
		if (!((value - min) / (scrollMax - min) < 0f))
		{
			float num7 = (value - min) / (scrollMax - min);
			float num8 = 1f;
			float num9 = num7;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			t = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
		}
		else
		{
			t = 0f;
		}
		float num12 = Ease(0f, 1f, t, easeType);
		float num13 = value - min;
		float num14 = max - (value - min);
		float num19;
		if (!(num12 < 0f))
		{
			float num15 = 1f;
			float num16 = num12;
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
		}
		else
		{
			num19 = 0f;
		}
		float result;
		if (!(num13 + num14 * num19 + min < 0f))
		{
			float num20 = value - min;
			float num21 = max - (value - min);
			float num26;
			if (!(num12 < 0f))
			{
				float num22 = 1f;
				float num23 = num12;
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
			}
			else
			{
				num26 = 0f;
			}
			if (num20 + num21 * num26 + min > max)
			{
				result = max;
			}
			else
			{
				float num27 = value - min;
				float num28 = max - (value - min);
				float num33;
				if (!(num12 < 0f))
				{
					float num29 = 1f;
					float num30 = num12;
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					num33 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 < num29)) ? num29 : num30))))));
				}
				else
				{
					num33 = 0f;
				}
				result = num27 + num28 * num33 + min;
			}
		}
		else
		{
			result = 0f;
		}
		return result;
	}
}
