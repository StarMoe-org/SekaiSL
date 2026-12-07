using System;
using System.Linq;
using ReSekai.Decompiler;
using UnityEngine;

namespace CP
{
	public static class MathUtility
	{
		public static int Wrap(int value, int inclusiveMin, int exclusiveMax)
		{
			if (exclusiveMax != 0)
			{
				int num = value - inclusiveMin;
				int num2 = value - inclusiveMin;
				int num3 = exclusiveMax - inclusiveMin;
				int num4 = num2;
				if ((uint)(num - num3 switch
				{
					0 => 0, 
					-1 => -num4, 
					_ => num4 / num3, 
				} * (exclusiveMax - inclusiveMin)) >> 31 << 31 == 0)
				{
					int num5 = value - inclusiveMin;
					int num6 = value - inclusiveMin;
					int num7 = exclusiveMax - inclusiveMin;
					int num8 = num6;
					return num5 - num7 switch
					{
						0 => 0, 
						-1 => -num8, 
						_ => num8 / num7, 
					} * (exclusiveMax - inclusiveMin) + inclusiveMin;
				}
				int num9 = value - inclusiveMin;
				int num10 = value - inclusiveMin;
				int num11 = exclusiveMax - inclusiveMin;
				int num12 = num10;
				return num9 - num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				} * (exclusiveMax - inclusiveMin) + exclusiveMax;
			}
			return inclusiveMin + value;
		}

		public static float Wrap(float value, float inclusiveMin, float exclusiveMax)
		{
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(value - inclusiveMin, exclusiveMax - inclusiveMin);
			return num + ((num >= 0f) ? inclusiveMin : exclusiveMax);
		}

		public static float ClampMin(float value, float min)
		{
			return (!(value <= min)) ? value : min;
		}

		public static int Lerp(int a, int b, float t)
		{
			double num = b - a;
			float num5;
			if (!(t < 0f))
			{
				float num2 = 1f;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num5 = ((t == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(t < num2)) ? num2 : t))))));
			}
			else
			{
				num5 = 0f;
			}
			int result;
			if (num * (double)num5 + (double)a == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num6 = b - a;
				float num10;
				if (!(t < 0f))
				{
					float num7 = 1f;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					num10 = ((t == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(t < num7)) ? num7 : t))))));
				}
				else
				{
					num10 = 0f;
				}
				double num11 = num6 * (double)num10 + (double)a;
				result = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
			}
			return result;
		}

		public static int ClampMin(int value, int min)
		{
			return (value <= min) ? min : value;
		}

		public static float ClampMax(float value, float max)
		{
			return (!(value >= max)) ? value : max;
		}

		public static int ClampMax(int value, int max)
		{
			return (value >= max) ? max : value;
		}

		public static int GetRandomIndex(params int[] weights)
		{
			int num = weights.Sum();
			int num4;
			if (num != 0)
			{
				int num2 = UnityEngine.Random.Range(1, num + 1);
				int num3 = weights.Length;
				if (num3 < 1)
				{
					num4 = -1;
				}
				else
				{
					num4 = 0;
					long num5 = 0L;
					while (true)
					{
						if (num3 == num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num6 = weights[(nint)num5];
						if (num2 <= num6)
						{
							break;
						}
						if (num3 != num4 + 1)
						{
							num5 = (uint)(num4 + 1);
							num4++;
							num2 -= num6;
							continue;
						}
						num4 = -1;
						break;
					}
				}
			}
			else
			{
				num4 = -1;
			}
			return num4;
		}
	}
}
