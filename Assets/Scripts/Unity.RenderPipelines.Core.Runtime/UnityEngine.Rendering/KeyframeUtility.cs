using System;
using System.Diagnostics.CodeAnalysis;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering
{
	public class KeyframeUtility
	{
		public static void ResetAnimationCurve(global::UnityEngine.AnimationCurve curve)
		{
			curve.ClearKeys();
		}

		private static global::UnityEngine.Keyframe LerpSingleKeyframe(global::UnityEngine.Keyframe lhs, global::UnityEngine.Keyframe rhs, float t)
		{
			global::UnityEngine.Keyframe keyframe = lhs;
			float time = keyframe.time;
			global::UnityEngine.Keyframe keyframe2 = rhs;
			float time2 = keyframe2.time;
			global::UnityEngine.Keyframe result = default;
			float num4;
			if (!(t < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num4 = ((t == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(t < num)) ? num : t))))));
			}
			else
			{
				num4 = 0f;
			}
			result.time = time + num4 * (time2 - time);
			float value = keyframe.value;
			float value2 = keyframe2.value;
			float num8;
			if (!(t < 0f))
			{
				float num5 = 1f;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				num8 = ((t == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(t < num5)) ? num5 : t))))));
			}
			else
			{
				num8 = 0f;
			}
			result.value = value + num8 * (value2 - value);
			float inTangent = keyframe.inTangent;
			float inTangent2 = keyframe2.inTangent;
			float num12;
			if (!(t < 0f))
			{
				float num9 = 1f;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num12 = ((t == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(t < num9)) ? num9 : t))))));
			}
			else
			{
				num12 = 0f;
			}
			result.inTangent = inTangent + num12 * (inTangent2 - inTangent);
			float outTangent = keyframe.outTangent;
			float outTangent2 = keyframe2.outTangent;
			float num16;
			if (!(t < 0f))
			{
				float num13 = 1f;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				num16 = ((t == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(t < num13)) ? num13 : t))))));
			}
			else
			{
				num16 = 0f;
			}
			result.outTangent = outTangent + num16 * (outTangent2 - outTangent);
			float inWeight = keyframe.inWeight;
			float inWeight2 = keyframe2.inWeight;
			float num20;
			if (!(t < 0f))
			{
				float num17 = 1f;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				num20 = ((t == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(t < num17)) ? num17 : t))))));
			}
			else
			{
				num20 = 0f;
			}
			result.inWeight = inWeight + num20 * (inWeight2 - inWeight);
			float outWeight = keyframe.outWeight;
			float outWeight2 = keyframe2.outWeight;
			float num24;
			if (!(t < 0f))
			{
				float num21 = 1f;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num24 = ((t == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(t < num21)) ? num21 : t))))));
			}
			else
			{
				num24 = 0f;
			}
			result.outWeight = outWeight + num24 * (outWeight2 - outWeight);
			result.weightedMode = keyframe.weightedMode;
			return result;
		}

		private unsafe static global::UnityEngine.Keyframe GetKeyframeAndClampEdge([global::System.Diagnostics.CodeAnalysis.DisallowNullAttribute] global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe> keys, int index)
		{
			global::UnityEngine.Keyframe result;
			if ((uint)index >> 31 << 31 == 0 && keys.Length + -1 >= index)
			{
				result = *(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(keys) + (long)(uint)index * (long)(uint)sizeof(global::UnityEngine.Keyframe));
				if (index == 0)
				{
					result.inTangent = 0f;
				}
				if (keys.Length + -1 == index)
				{
					result.outTangent = 0f;
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("Invalid index in GetKeyframeAndClampEdge. This is likely a bug.");
				result = default;
			}
			return result;
		}

		private unsafe static global::UnityEngine.Keyframe FetchKeyFromIndexClampEdge([global::System.Diagnostics.CodeAnalysis.DisallowNullAttribute] global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe> keys, int index, float segmentStartTime, float segmentEndTime)
		{
			float time = ((global::UnityEngine.Keyframe)(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(keys) + 0L * (long)(uint)sizeof(global::UnityEngine.Keyframe)))).time;
			float time2 = ((global::UnityEngine.Keyframe)(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(keys) + (keys.Length + -1) * (uint)sizeof(global::UnityEngine.Keyframe)))).time;
			float value = ((global::UnityEngine.Keyframe)(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(keys) + 0L * (long)(uint)sizeof(global::UnityEngine.Keyframe)))).value;
			float value2 = ((global::UnityEngine.Keyframe)(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(keys) + (keys.Length + -1) * (uint)sizeof(global::UnityEngine.Keyframe)))).value;
			global::UnityEngine.Keyframe result;
			if ((uint)index >> 31 << 31 == 0)
			{
				if (keys.Length > index)
				{
					result = GetKeyframeAndClampEdge(keys, index);
				}
				else
				{
					float time3 = ((!(time2 < segmentEndTime)) ? time2 : segmentEndTime);
					result = default;
					result = new global::UnityEngine.Keyframe(time3, value2, 0f, 0f);
				}
			}
			else
			{
				float num = ((!(time > segmentStartTime)) ? time : segmentStartTime);
				value2 = value;
				float time3 = num;
				result = default;
				result = new global::UnityEngine.Keyframe(time3, value2, 0f, 0f);
			}
			return result;
		}

		private static void EvalCurveSegmentAndDeriv(out float dstValue, out float dstDeriv, global::UnityEngine.Keyframe lhsKey, global::UnityEngine.Keyframe rhsKey, float desiredTime)
		{
			global::UnityEngine.Keyframe keyframe = lhsKey;
			float time = keyframe.time;
			global::UnityEngine.Keyframe keyframe2 = rhsKey;
			float time2 = keyframe2.time;
			float time3 = keyframe2.time;
			float time4 = keyframe.time;
			float value = keyframe2.value;
			float value2 = keyframe.value;
			float outTangent = keyframe.outTangent;
			float inTangent = keyframe2.inTangent;
			float value3 = keyframe.value;
			float time5 = keyframe.time;
			float num12;
			if (!(((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5 < 0f))
			{
				float num = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				float num2 = time3 - time4;
				float num3 = 0.0001f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				if (num > ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))))
				{
					float num7 = time3 - time4;
					float num8 = 0.0001f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				}
			}
			else
			{
				num12 = 0f;
			}
			float num24;
			if (!(((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5 < 0f))
			{
				float num13 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				float num14 = time3 - time4;
				float num15 = 0.0001f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				if (num13 > ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 > num15)) ? num15 : num16)))))))
				{
					float num19 = time3 - time4;
					float num20 = 0.0001f;
					float num21 = num19;
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
					num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 & num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num22)) : ((!(num21 > num20)) ? num20 : num21))))));
				}
				else
				{
					num24 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				}
			}
			else
			{
				num24 = 0f;
			}
			float num25 = time3 - time4;
			float num26 = 0.0001f;
			float num27 = num25;
			uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
			uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
			float num30 = 1f / ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 & num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num29)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num28)) : ((!(num27 > num26)) ? num26 : num27))))));
			float num31 = time3 - time4;
			float num32 = 0.0001f;
			float num33 = num31;
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
			uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			float num36 = num30 * (1f / ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 & num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num35)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num34)) : ((!(num33 > num32)) ? num32 : num33)))))));
			float num37 = value - value2 + (value - value2 + (value - value2));
			float num38 = time3 - time4;
			float num39 = 0.0001f;
			float num40 = num38;
			uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
			uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
			float num43 = num37 - outTangent * ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num42)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num41)) : ((!(num40 > num39)) ? num39 : num40))))));
			float num44 = time3 - time4;
			float num45 = 0.0001f;
			float num46 = num44;
			uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
			uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
			float num49 = num43 - outTangent * ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 & num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num48)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num47)) : ((!(num46 > num45)) ? num45 : num46))))));
			float num50 = time3 - time4;
			float num51 = 0.0001f;
			float num52 = num50;
			uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
			uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
			float num55 = num36 * (num49 - ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 & num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num54)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num53)) : ((!(num52 > num51)) ? num51 : num52)))))) * inTangent);
			float num67;
			if (!(((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5 < 0f))
			{
				float num56 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				float num57 = time3 - time4;
				float num58 = 0.0001f;
				float num59 = num57;
				uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
				uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
				if (num56 > ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 & num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num61)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num60)) : ((!(num59 > num58)) ? num58 : num59)))))))
				{
					float num62 = time3 - time4;
					float num63 = 0.0001f;
					float num64 = num62;
					uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
					uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
					num67 = ((num64 == num63) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 & num66)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num66)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num65)) : ((!(num64 > num63)) ? num63 : num64))))));
				}
				else
				{
					num67 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				}
			}
			else
			{
				num67 = 0f;
			}
			float num68 = time3 - time4;
			float num69 = 0.0001f;
			float num70 = num68;
			uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
			uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
			float num73 = 1f / ((num70 == num69) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 & num72)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num72)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num71)) : ((!(num70 > num69)) ? num69 : num70))))));
			float num74 = time3 - time4;
			float num75 = 0.0001f;
			float num76 = num74;
			uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
			uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
			float num79 = 1f / ((num76 == num75) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 & num78)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num78)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num77)) : ((!(num76 > num75)) ? num75 : num76))))));
			float num80 = time3 - time4;
			float num81 = 0.0001f;
			float num82 = num80;
			uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
			uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
			float num85 = num79 * (1f / ((num82 == num81) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 & num84)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num84)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num83)) : ((!(num82 > num81)) ? num81 : num82)))))));
			float num86 = time3 - time4;
			float num87 = 0.0001f;
			float num88 = num86;
			uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
			uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
			float num91 = outTangent * ((num88 == num87) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 & num90)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num90)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num89)) : ((!(num88 > num87)) ? num87 : num88))))));
			float num92 = time3 - time4;
			float num93 = 0.0001f;
			float num94 = num92;
			uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
			uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
			dstValue = value3 + num12 * (outTangent + num24 * (num55 + num67 * (num73 * (num85 * (num91 + ((num94 == num93) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 & num96)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num96)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num95)) : ((!(num94 > num93)) ? num93 : num94)))))) * inTangent - (value - value2) - (value - value2))))));
			float num108;
			if (!(((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5 < 0f))
			{
				float num97 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				float num98 = time3 - time4;
				float num99 = 0.0001f;
				float num100 = num98;
				uint num101 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
				uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num99);
				if (num97 > ((num100 == num99) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 & num102)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num102)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? (((num101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num101)) : ((!(num100 > num99)) ? num99 : num100)))))))
				{
					float num103 = time3 - time4;
					float num104 = 0.0001f;
					float num105 = num103;
					uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num105);
					uint num107 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
					num108 = ((num105 == num104) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 & num107)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040 && (num107 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? (((num107 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num107)) : (((num107 & 0x7FFFFFFF) > 2139095040) ? (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num106)) : ((!(num105 > num104)) ? num104 : num105))))));
				}
				else
				{
					num108 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				}
			}
			else
			{
				num108 = 0f;
			}
			float num109 = time3 - time4;
			float num110 = 0.0001f;
			float num111 = num109;
			uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
			uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
			float num114 = 1f / ((num111 == num110) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 & num113)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num113)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num112)) : ((!(num111 > num110)) ? num110 : num111))))));
			float num115 = time3 - time4;
			float num116 = 0.0001f;
			float num117 = num115;
			uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
			uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
			float num120 = num114 * (1f / ((num117 == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 & num119)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num119)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num118)) : ((!(num117 > num116)) ? num116 : num117)))))));
			float num121 = value - value2 + (value - value2 + (value - value2));
			float num122 = time3 - time4;
			float num123 = 0.0001f;
			float num124 = num122;
			uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
			uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
			float num127 = num121 - outTangent * ((num124 == num123) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 & num126)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num126)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num125)) : ((!(num124 > num123)) ? num123 : num124))))));
			float num128 = time3 - time4;
			float num129 = 0.0001f;
			float num130 = num128;
			uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
			uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
			float num133 = num127 - outTangent * ((num130 == num129) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 & num132)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num132)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num131)) : ((!(num130 > num129)) ? num129 : num130))))));
			float num134 = time3 - time4;
			float num135 = 0.0001f;
			float num136 = num134;
			uint num137 = (uint)global::System.BitConverter.SingleToInt32Bits(num136);
			uint num138 = (uint)global::System.BitConverter.SingleToInt32Bits(num135);
			float num139 = num120 * (num133 - ((num136 == num135) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 & num138)) : (((num137 & 0x7FFFFFFF) > 2139095040 && (num137 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040 && (num138 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040) ? (((num138 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num138)) : (((num138 & 0x7FFFFFFF) > 2139095040) ? (((num137 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num137)) : ((!(num136 > num135)) ? num135 : num136)))))) * inTangent);
			float num140 = time3 - time4;
			float num141 = 0.0001f;
			float num142 = num140;
			uint num143 = (uint)global::System.BitConverter.SingleToInt32Bits(num142);
			uint num144 = (uint)global::System.BitConverter.SingleToInt32Bits(num141);
			float num145 = 1f / ((num142 == num141) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 & num144)) : (((num143 & 0x7FFFFFFF) > 2139095040 && (num143 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | 0x400000)) : (((num144 & 0x7FFFFFFF) > 2139095040 && (num144 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num143 & 0x7FFFFFFF) > 2139095040) ? (((num144 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num144)) : (((num144 & 0x7FFFFFFF) > 2139095040) ? (((num143 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num143)) : ((!(num142 > num141)) ? num141 : num142))))));
			float num146 = time3 - time4;
			float num147 = 0.0001f;
			float num148 = num146;
			uint num149 = (uint)global::System.BitConverter.SingleToInt32Bits(num148);
			uint num150 = (uint)global::System.BitConverter.SingleToInt32Bits(num147);
			float num151 = num145 * (1f / ((num148 == num147) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 & num150)) : (((num149 & 0x7FFFFFFF) > 2139095040 && (num149 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : (((num150 & 0x7FFFFFFF) > 2139095040 && (num150 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 | 0x400000)) : (((num149 & 0x7FFFFFFF) > 2139095040) ? (((num150 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num150)) : (((num150 & 0x7FFFFFFF) > 2139095040) ? (((num149 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num149)) : ((!(num148 > num147)) ? num147 : num148)))))));
			float num152 = value - value2 + (value - value2 + (value - value2));
			float num153 = time3 - time4;
			float num154 = 0.0001f;
			float num155 = num153;
			uint num156 = (uint)global::System.BitConverter.SingleToInt32Bits(num155);
			uint num157 = (uint)global::System.BitConverter.SingleToInt32Bits(num154);
			float num158 = num152 - outTangent * ((num155 == num154) ? global::System.BitConverter.Int32BitsToSingle((int)(num156 & num157)) : (((num156 & 0x7FFFFFFF) > 2139095040 && (num156 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num156 | 0x400000)) : (((num157 & 0x7FFFFFFF) > 2139095040 && (num157 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : (((num156 & 0x7FFFFFFF) > 2139095040) ? (((num157 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num156 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num157)) : (((num157 & 0x7FFFFFFF) > 2139095040) ? (((num156 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num156)) : ((!(num155 > num154)) ? num154 : num155))))));
			float num159 = time3 - time4;
			float num160 = 0.0001f;
			float num161 = num159;
			uint num162 = (uint)global::System.BitConverter.SingleToInt32Bits(num161);
			uint num163 = (uint)global::System.BitConverter.SingleToInt32Bits(num160);
			float num164 = num158 - outTangent * ((num161 == num160) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 & num163)) : (((num162 & 0x7FFFFFFF) > 2139095040 && (num162 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num163 & 0x7FFFFFFF) > 2139095040 && (num163 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040) ? (((num163 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num163)) : (((num163 & 0x7FFFFFFF) > 2139095040) ? (((num162 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num162)) : ((!(num161 > num160)) ? num160 : num161))))));
			float num165 = time3 - time4;
			float num166 = 0.0001f;
			float num167 = num165;
			uint num168 = (uint)global::System.BitConverter.SingleToInt32Bits(num167);
			uint num169 = (uint)global::System.BitConverter.SingleToInt32Bits(num166);
			float num170 = num139 + num151 * (num164 - ((num167 == num166) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 & num169)) : (((num168 & 0x7FFFFFFF) > 2139095040 && (num168 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040 && (num169 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040) ? (((num169 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num169)) : (((num169 & 0x7FFFFFFF) > 2139095040) ? (((num168 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num168)) : ((!(num167 > num166)) ? num166 : num167)))))) * inTangent);
			float num171 = time3 - time4;
			float num172 = 0.0001f;
			float num173 = num171;
			uint num174 = (uint)global::System.BitConverter.SingleToInt32Bits(num173);
			uint num175 = (uint)global::System.BitConverter.SingleToInt32Bits(num172);
			float num176 = 1f / ((num173 == num172) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 & num175)) : (((num174 & 0x7FFFFFFF) > 2139095040 && (num174 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040 && (num175 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040) ? (((num175 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num175)) : (((num175 & 0x7FFFFFFF) > 2139095040) ? (((num174 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num174)) : ((!(num173 > num172)) ? num172 : num173))))));
			float num177 = time3 - time4;
			float num178 = 0.0001f;
			float num179 = num177;
			uint num180 = (uint)global::System.BitConverter.SingleToInt32Bits(num179);
			uint num181 = (uint)global::System.BitConverter.SingleToInt32Bits(num178);
			float num182 = 1f / ((num179 == num178) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 & num181)) : (((num180 & 0x7FFFFFFF) > 2139095040 && (num180 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : (((num181 & 0x7FFFFFFF) > 2139095040 && (num181 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num181 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040) ? (((num181 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num181)) : (((num181 & 0x7FFFFFFF) > 2139095040) ? (((num180 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num181 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num180)) : ((!(num179 > num178)) ? num178 : num179))))));
			float num183 = time3 - time4;
			float num184 = 0.0001f;
			float num185 = num183;
			uint num186 = (uint)global::System.BitConverter.SingleToInt32Bits(num185);
			uint num187 = (uint)global::System.BitConverter.SingleToInt32Bits(num184);
			float num188 = num182 * (1f / ((num185 == num184) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 & num187)) : (((num186 & 0x7FFFFFFF) > 2139095040 && (num186 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : (((num187 & 0x7FFFFFFF) > 2139095040 && (num187 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num187 | 0x400000)) : (((num186 & 0x7FFFFFFF) > 2139095040) ? (((num187 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num187)) : (((num187 & 0x7FFFFFFF) > 2139095040) ? (((num186 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num187 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num186)) : ((!(num185 > num184)) ? num184 : num185)))))));
			float num189 = time3 - time4;
			float num190 = 0.0001f;
			float num191 = num189;
			uint num192 = (uint)global::System.BitConverter.SingleToInt32Bits(num191);
			uint num193 = (uint)global::System.BitConverter.SingleToInt32Bits(num190);
			float num194 = outTangent * ((num191 == num190) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 & num193)) : (((num192 & 0x7FFFFFFF) > 2139095040 && (num192 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : (((num193 & 0x7FFFFFFF) > 2139095040 && (num193 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num193 | 0x400000)) : (((num192 & 0x7FFFFFFF) > 2139095040) ? (((num193 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num193)) : (((num193 & 0x7FFFFFFF) > 2139095040) ? (((num192 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num193 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num192)) : ((!(num191 > num190)) ? num190 : num191))))));
			float num195 = time3 - time4;
			float num196 = 0.0001f;
			float num197 = num195;
			uint num198 = (uint)global::System.BitConverter.SingleToInt32Bits(num197);
			uint num199 = (uint)global::System.BitConverter.SingleToInt32Bits(num196);
			float num200 = num176 * (num188 * (num194 + ((num197 == num196) ? global::System.BitConverter.Int32BitsToSingle((int)(num198 & num199)) : (((num198 & 0x7FFFFFFF) > 2139095040 && (num198 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num198 | 0x400000)) : (((num199 & 0x7FFFFFFF) > 2139095040 && (num199 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | 0x400000)) : (((num198 & 0x7FFFFFFF) > 2139095040) ? (((num199 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num198 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num199)) : (((num199 & 0x7FFFFFFF) > 2139095040) ? (((num198 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num198)) : ((!(num197 > num196)) ? num196 : num197)))))) * inTangent - (value - value2) - (value - value2)));
			float num212;
			if (!(((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5 < 0f))
			{
				float num201 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				float num202 = time3 - time4;
				float num203 = 0.0001f;
				float num204 = num202;
				uint num205 = (uint)global::System.BitConverter.SingleToInt32Bits(num204);
				uint num206 = (uint)global::System.BitConverter.SingleToInt32Bits(num203);
				if (num201 > ((num204 == num203) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 & num206)) : (((num205 & 0x7FFFFFFF) > 2139095040 && (num205 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : (((num206 & 0x7FFFFFFF) > 2139095040 && (num206 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num206 | 0x400000)) : (((num205 & 0x7FFFFFFF) > 2139095040) ? (((num206 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num206)) : (((num206 & 0x7FFFFFFF) > 2139095040) ? (((num205 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num206 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num205)) : ((!(num204 > num203)) ? num203 : num204)))))))
				{
					float num207 = time3 - time4;
					float num208 = 0.0001f;
					float num209 = num207;
					uint num210 = (uint)global::System.BitConverter.SingleToInt32Bits(num209);
					uint num211 = (uint)global::System.BitConverter.SingleToInt32Bits(num208);
					num212 = ((num209 == num208) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 & num211)) : (((num210 & 0x7FFFFFFF) > 2139095040 && (num210 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : (((num211 & 0x7FFFFFFF) > 2139095040 && (num211 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num211 | 0x400000)) : (((num210 & 0x7FFFFFFF) > 2139095040) ? (((num211 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num211)) : (((num211 & 0x7FFFFFFF) > 2139095040) ? (((num210 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num211 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num210)) : ((!(num209 > num208)) ? num208 : num209))))));
				}
				else
				{
					num212 = ((time > desiredTime) ? time : ((!(time2 < desiredTime)) ? desiredTime : time2)) - time5;
				}
			}
			else
			{
				num212 = 0f;
			}
			dstDeriv = outTangent + num108 * (num170 + num200 * (num212 * 3f));
		}

		private static global::UnityEngine.Keyframe EvalKeyAtTime([global::System.Diagnostics.CodeAnalysis.DisallowNullAttribute] global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe> keys, int lhsIndex, int rhsIndex, float startTime, float endTime, float currTime)
		{
			EvalCurveSegmentAndDeriv(out var dstValue, out var dstDeriv, FetchKeyFromIndexClampEdge(keys, lhsIndex, startTime, endTime), FetchKeyFromIndexClampEdge(keys, rhsIndex, startTime, endTime), currTime);
			global::UnityEngine.Keyframe keyframe = default;
			return new global::UnityEngine.Keyframe(currTime, dstValue, dstDeriv, dstDeriv);
		}

		public unsafe static void InterpAnimationCurve(ref global::UnityEngine.AnimationCurve lhsAndResultCurve, [global::System.Diagnostics.CodeAnalysis.DisallowNullAttribute] global::UnityEngine.AnimationCurve rhsCurve, float t)
		{
			if (t <= 0f || rhsCurve.length == 0)
			{
				return;
			}
			if (!(t >= 1f))
			{
				if (lhsAndResultCurve.length == 0)
				{
					lhsAndResultCurve.CopyFrom(rhsCurve);
					return;
				}
				int length = lhsAndResultCurve.length;
				global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe> nativeArray = default;
				nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe>(length, global::Unity.Collections.Allocator.Temp);
				int length2 = rhsCurve.length;
				global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe> nativeArray2 = default;
				nativeArray2 = new global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe>(length2, global::Unity.Collections.Allocator.Temp);
				global::UnityEngine.AnimationCurve animationCurve = lhsAndResultCurve;
				long num = 0L;
				int num2 = 0;
				while (num < animationCurve.length)
				{
					global::UnityEngine.Keyframe keyframe = lhsAndResultCurve[num2];
					*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(global::UnityEngine.Keyframe)) = keyframe;
					animationCurve = lhsAndResultCurve;
					num++;
					num2++;
				}
				if (rhsCurve.length >= 1)
				{
					int num3 = 0;
					long num4 = 0L;
					while (true)
					{
						global::UnityEngine.Keyframe keyframe2 = rhsCurve[num3];
						*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + num4 * (uint)sizeof(global::UnityEngine.Keyframe)) = keyframe2;
						if (num4 + 1L >= rhsCurve.length)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				float time = ((global::UnityEngine.Keyframe)(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + 0L * (long)(uint)sizeof(global::UnityEngine.Keyframe)))).time;
				float time2 = ((global::UnityEngine.Keyframe)(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + 0L * (long)(uint)sizeof(global::UnityEngine.Keyframe)))).time;
				int length3 = lhsAndResultCurve.length;
				float time3 = ((global::UnityEngine.Keyframe)(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (length3 + -1) * (uint)sizeof(global::UnityEngine.Keyframe)))).time;
				int length4 = rhsCurve.length;
				float time4 = ((global::UnityEngine.Keyframe)(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) + (length4 + -1) * (uint)sizeof(global::UnityEngine.Keyframe)))).time;
				int length5 = lhsAndResultCurve.length;
				int length6 = rhsCurve.length;
				global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe> nativeArray3 = default;
				nativeArray3 = new global::Unity.Collections.NativeArray<global::UnityEngine.Keyframe>(length6 + length5, global::Unity.Collections.Allocator.Temp);
				int num5;
				if (nativeArray.Length <= 0 && nativeArray2.Length < 1)
				{
					num5 = 0;
				}
				else
				{
					bool flag = nativeArray.Length > 0;
					bool flag2 = nativeArray2.Length > 0;
					int num6 = 0;
					int num7 = 0;
					int num8 = 0;
					bool flag3 = flag2;
					bool flag4 = flag;
					while (true)
					{
						global::UnityEngine.Keyframe lhs;
						global::UnityEngine.Keyframe rhs;
						if (flag4 && flag3)
						{
							lhs = GetKeyframeAndClampEdge(nativeArray, num8);
							rhs = GetKeyframeAndClampEdge(nativeArray2, num7);
							if (lhs.time == rhs.time)
							{
								num8++;
							}
							else
							{
								if (lhs.time < rhs.time)
								{
									rhs = EvalKeyAtTime(currTime: lhs.time, keys: nativeArray2, lhsIndex: num7 + -1, rhsIndex: num7, startTime: (!(time < time2)) ? time2 : time, endTime: (!(time3 > time4)) ? time4 : time3);
									num8++;
									goto IL_0808;
								}
								lhs = EvalKeyAtTime(currTime: rhs.time, keys: nativeArray, lhsIndex: num8 + -1, rhsIndex: num8, startTime: (!(time < time2)) ? time2 : time, endTime: (!(time3 > time4)) ? time4 : time3);
							}
						}
						else
						{
							if (flag4)
							{
								lhs = GetKeyframeAndClampEdge(nativeArray, num8);
								rhs = EvalKeyAtTime(currTime: lhs.time, keys: nativeArray2, lhsIndex: num7 + -1, rhsIndex: num7, startTime: (!(time < time2)) ? time2 : time, endTime: (!(time3 > time4)) ? time4 : time3);
								num8++;
								goto IL_0808;
							}
							rhs = GetKeyframeAndClampEdge(nativeArray2, num7);
							lhs = EvalKeyAtTime(currTime: rhs.time, keys: nativeArray, lhsIndex: num8 + -1, rhsIndex: num8, startTime: (!(time < time2)) ? time2 : time, endTime: (!(time3 > time4)) ? time4 : time3);
						}
						num7++;
						IL_0808:
						global::UnityEngine.Keyframe keyframe3 = LerpSingleKeyframe(lhs, rhs, t);
						*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + num6 * (uint)sizeof(global::UnityEngine.Keyframe)) = keyframe3;
						if (num8 < nativeArray.Length)
						{
							bool flag5 = num8 < nativeArray.Length;
							bool flag6 = num7 < nativeArray2.Length;
							num6++;
							flag3 = flag6;
							flag4 = flag5;
							continue;
						}
						if (num7 >= nativeArray2.Length)
						{
							break;
						}
						bool flag7 = num8 < nativeArray.Length;
						bool flag8 = num7 < nativeArray2.Length;
						num6++;
						flag3 = flag8;
						flag4 = flag7;
					}
					num5 = num6 + 1;
				}
				lhsAndResultCurve.ClearKeys();
				if (num5 >= 1)
				{
					int num9 = 0;
					long num10 = 0L;
					while (true)
					{
						int num11 = lhsAndResultCurve.AddKey(*(global::UnityEngine.Keyframe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + num9 * (uint)sizeof(global::UnityEngine.Keyframe)));
						if ((long)(uint)num5 * 28L == num10 + 28L)
						{
							break;
						}
						num9++;
						num10 += 28L;
					}
					nativeArray3.Dispose();
				}
				else
				{
					nativeArray3.Dispose();
				}
			}
			else
			{
				lhsAndResultCurve.CopyFrom(rhsCurve);
			}
		}
	}
}
