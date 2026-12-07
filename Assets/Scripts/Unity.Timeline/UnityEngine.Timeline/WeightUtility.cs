using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal static class WeightUtility
	{
		public static float NormalizeMixer(global::UnityEngine.Playables.Playable mixer)
		{
			if (!mixer.IsValid())
			{
				return 0f;
			}
			int inputCount = mixer.GetInputCount();
			float num3;
			if (inputCount >= 1)
			{
				int num = 0;
				float num2 = 0f;
				float inputWeight;
				while (true)
				{
					inputWeight = mixer.GetInputWeight(num);
					if (inputCount == num + 1)
					{
						break;
					}
					num++;
					num2 += inputWeight;
				}
				num3 = num2 + inputWeight;
			}
			else
			{
				num3 = 0f;
			}
			if (num3 < 1f && num3 > global::UnityEngine.Mathf.Epsilon && inputCount >= 1)
			{
				int num4 = 0;
				while (true)
				{
					mixer.SetInputWeight(num4, mixer.GetInputWeight(num4) / num3);
					if (inputCount == num4 + 1)
					{
						break;
					}
					num4++;
				}
			}
			if (num3 < 0f)
			{
				return 0f;
			}
			float num5 = num3;
			float num6 = 1f;
			float num7 = num5;
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			return (num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7)))));
		}
	}
}
