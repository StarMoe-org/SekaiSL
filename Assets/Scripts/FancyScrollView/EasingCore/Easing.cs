using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace EasingCore
{
	public static class Easing
	{
		public static EasingFunction Get(Ease type)
		{
			if ((uint)(type + -1) <= 29u)
			{
				return (type + -1) switch
				{
					Ease.InOutQuint => (EasingFunction)inOutSine, 
					Ease.InOutQuart => inOutQuint, 
					Ease.InOutQuad => inOutQuart, 
					Ease.InOutExpo => inOutQuad, 
					Ease.InOutElastic => inOutExpo, 
					Ease.InOutCubic => inOutElastic, 
					Ease.InOutCirc => inOutCubic, 
					Ease.InOutBounce => inOutCirc, 
					Ease.InOutBack => inOutBounce, 
					Ease.OutSine => inOutBack, 
					Ease.OutQuint => outSine, 
					Ease.OutQuart => outQuint, 
					Ease.OutQuad => outQuart, 
					Ease.OutExpo => outQuad, 
					Ease.OutElastic => outExpo, 
					Ease.OutCubic => outElastic, 
					Ease.OutCirc => outCubic, 
					Ease.OutBounce => outCirc, 
					Ease.OutBack => outBounce, 
					Ease.InSine => outBack, 
					Ease.InQuint => inSine, 
					Ease.InQuart => inQuint, 
					Ease.InQuad => inQuart, 
					Ease.InExpo => inQuad, 
					Ease.InElastic => inExpo, 
					Ease.InCubic => inElastic, 
					Ease.InCirc => inCubic, 
					Ease.InBounce => inCirc, 
					Ease.InBack => inBounce, 
					_ => inBack, 
				};
			}
			return linear;
			static float inBack(float t)
			{
				return t * t * t + global::ReSekai.Decompiler.NativeImports.sinf(t * -(float)3.141592653589793) * t;
			}
			static float inBounce(float t)
			{
				return 1f - outBounce(1f - t);
			}
			static float inCirc(float t)
			{
				return 1f - (float)global::System.Math.Sqrt(1f - t * t);
			}
			static float inCubic(float t)
			{
				return t * t * t;
			}
			static float inElastic(float t)
			{
				return global::ReSekai.Decompiler.NativeImports.sinf(t * 20.420353f) * global::ReSekai.Decompiler.NativeImports.exp2f((t + -1f) * 10f);
			}
			static float inExpo(float t)
			{
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(t) < ((!(global::System.Math.Abs(t) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (global::System.Math.Abs(t) * 1E-06f)))
				{
					return t;
				}
				return global::ReSekai.Decompiler.NativeImports.exp2f((t + -1f) * 10f);
			}
			static float inOutBack(float t)
			{
				if (t < 0.5f)
				{
					return ((t + t) * ((t + t) * (t + t)) + (t + t) * global::ReSekai.Decompiler.NativeImports.sinf((t + t) * -(float)3.141592653589793)) * 0.5f;
				}
				return ((1f - (t + t + -1f)) * global::ReSekai.Decompiler.NativeImports.sinf((1f - (t + t + -1f)) * (float)3.141592653589793) - (1f - (t + t + -1f)) * ((1f - (t + t + -1f)) * (1f - (t + t + -1f))) + 1f) * 0.5f + 0.5f;
			}
			static float inOutBounce(float t)
			{
				if (t < 0.5f)
				{
					return (1f - outBounce(1f - (t + t))) * 0.5f;
				}
				return outBounce(t + t + -1f) * 0.5f + 0.5f;
			}
			static float inOutCirc(float t)
			{
				return ((!(t < 0.5f)) ? ((float)global::System.Math.Sqrt((t + t + -1f) * -(t + t + -3f)) + 1f) : (1f - (float)global::System.Math.Sqrt(t * t * -4f + 1f))) * 0.5f;
			}
			static float inOutCubic(float t)
			{
				if (t < 0.5f)
				{
					return t * 4f * t * t;
				}
				return (t + t + -2f) * ((t + t + -2f) * (t + t + -2f)) * 0.5f + 1f;
			}
			static float inOutElastic(float t)
			{
				if (t < 0.5f)
				{
					return global::ReSekai.Decompiler.NativeImports.sinf((t + t) * 20.420353f) * 0.5f * global::ReSekai.Decompiler.NativeImports.exp2f((t + t + -1f) * 10f);
				}
				float num = global::ReSekai.Decompiler.NativeImports.sinf((t + t + -1f + 1f) * -20.420353f);
				return (global::ReSekai.Decompiler.NativeImports.exp2f((t + t + -1f) * -10f) * num + 2f) * 0.5f;
			}
			static float inOutExpo(float v)
			{
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(v) < ((!(global::System.Math.Abs(v) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (global::System.Math.Abs(v) * 1E-06f)))
				{
					return v;
				}
				float num = global::System.Math.Abs(v + -1f);
				float num2 = global::System.Math.Abs(v);
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float num12;
				if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
				{
					float num7 = global::System.Math.Abs(v);
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
				}
				else
				{
					num12 = epsilon * 8f;
				}
				if (num < num12)
				{
					return v;
				}
				if (v < 0.5f)
				{
					return global::ReSekai.Decompiler.NativeImports.exp2f(v * 20f + -10f) * 0.5f;
				}
				return global::ReSekai.Decompiler.NativeImports.exp2f(10f - v * 20f) * -0.5f + 1f;
			}
			static float inOutQuad(float t)
			{
				return (!(t < 0.5f)) ? (t * 4f - (t + t) * t + -1f) : ((t + t) * t);
			}
			static float inOutQuart(float t)
			{
				if (t < 0.5f)
				{
					return t * t * t * t * 8f;
				}
				return (t + -1f) * ((t + -1f) * ((t + -1f) * (t + -1f))) * -8f + 1f;
			}
			static float inOutQuint(float t)
			{
				if (t < 0.5f)
				{
					return t * t * t * t * t * 16f;
				}
				return (t + t + -2f) * ((t + t + -2f) * ((t + t + -2f) * ((t + t + -2f) * (t + t + -2f)))) * 0.5f + 1f;
			}
			static float inOutSine(float t)
			{
				return (1f - global::ReSekai.Decompiler.NativeImports.cosf(t * (float)3.141592653589793)) * 0.5f;
			}
			static float inQuad(float t)
			{
				return t * t;
			}
			static float inQuart(float t)
			{
				return t * t * t * t;
			}
			static float inQuint(float t)
			{
				return t * t * t * t * t;
			}
			static float inSine(float t)
			{
				return global::ReSekai.Decompiler.NativeImports.sinf((t + -1f) * ((float)3.141592653589793 / 2f)) + 1f;
			}
			static float linear(float t)
			{
				return t;
			}
			static float outBack(float t)
			{
				return (1f - t) * global::ReSekai.Decompiler.NativeImports.sinf((1f - t) * (float)3.141592653589793) - (1f - t) * ((1f - t) * (1f - t)) + 1f;
			}
			static float outBounce(float t)
			{
				if (t < 372f / 1023f)
				{
					return t * 121f * t * 0.0625f;
				}
				float num;
				float num2;
				float num3;
				if (t < 744f / 1023f)
				{
					num = 9.075f;
					num2 = -9.9f;
					num3 = 3.4f;
				}
				else if (t < 0.9f)
				{
					num = 12.066482f;
					num2 = -19.635458f;
					num3 = 8.898061f;
				}
				else
				{
					num = 10.8f;
					num2 = -20.52f;
					num3 = 10.72f;
				}
				return t * num * t + t * num2 + num3;
			}
			static float outCirc(float t)
			{
				return (float)global::System.Math.Sqrt((2f - t) * t);
			}
			static float outCubic(float t)
			{
				return (t + -1f) * ((t + -1f) * (t + -1f)) + 1f;
			}
			static float outElastic(float t)
			{
				float num = global::ReSekai.Decompiler.NativeImports.sinf((t + 1f) * -20.420353f);
				return global::ReSekai.Decompiler.NativeImports.exp2f(t * -10f) * num + 1f;
			}
			static float outExpo(float t)
			{
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				float num = global::System.Math.Abs(t + -1f);
				float num2 = global::System.Math.Abs(t);
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float num12;
				if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
				{
					float num7 = global::System.Math.Abs(t);
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
				}
				else
				{
					num12 = epsilon * 8f;
				}
				if (num < num12)
				{
					return t;
				}
				return 1f - global::ReSekai.Decompiler.NativeImports.exp2f(t * -10f);
			}
			static float outQuad(float t)
			{
				return (t + -2f) * -t;
			}
			static float outQuart(float t)
			{
				return (1f - t) * ((t + -1f) * ((t + -1f) * (t + -1f))) + 1f;
			}
			static float outQuint(float t)
			{
				return (t + -1f) * ((t + -1f) * ((t + -1f) * ((t + -1f) * (t + -1f)))) + 1f;
			}
			static float outSine(float t)
			{
				return global::ReSekai.Decompiler.NativeImports.sinf(t * ((float)3.141592653589793 / 2f));
			}
		}
	}
}
