using System;
using System.Collections;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class NumberViewBase : global::UnityEngine.MonoBehaviour
	{
		public abstract void Setup();

		public abstract void UpdateNumber(int number);

		public global::System.Collections.IEnumerator Countup(int start, int end, float sec, global::System.Action onFinished = null)
		{
			float cnt = 0f;
			float num = 0f;
			while (num < sec)
			{
				NumberViewBase numberViewBase = this;
				float num7;
				if (!(num / sec < 0f))
				{
					float num2 = num / sec;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				int number;
				if (num7 * ((float)end - (float)start) + (float)start == float.PositiveInfinity)
				{
					number = int.MinValue;
				}
				else
				{
					float num13;
					if (!(num / sec < 0f))
					{
						float num8 = num / sec;
						float num9 = 1f;
						float num10 = num8;
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
					}
					else
					{
						num13 = 0f;
					}
					float num14 = num13 * ((float)end - (float)start) + (float)start;
					number = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
				}
				numberViewBase.UpdateNumber(number);
				yield return null;
				float num15 = cnt;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				cnt = num15 + deltaTime;
				num = num15 + deltaTime;
			}
			UpdateNumber(end);
			global::CP.SystemUtility.SafeCallback(onFinished);
		}
	}
}
