using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Timeline.Common.MoveOffset
{
	public static class MoveOffsetImpl
	{
		public static float CalcOffset(IMoveOffset moveOffset, float loopedTime)
		{
			if (moveOffset != null)
			{
				MoveOffsetType moveOffsetType = moveOffset.MoveOffsetType;
				float value = moveOffset.OffsetCycleTimeSpan?.CalcDuration() ?? 0f;
				if (loopedTime < 0f)
				{
					return 0f;
				}
				if (moveOffsetType == MoveOffsetType.None)
				{
					return 0f;
				}
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(value) <= epsilon)
				{
					return 0f;
				}
				return moveOffset.MoveOffsetType switch
				{
					MoveOffsetType.Loop => CalcLoopOffset(moveOffset, loopedTime), 
					MoveOffsetType.BeginToEnd => CalcBeginToEndOffset(moveOffset, loopedTime), 
					MoveOffsetType.Graph => CalcGraphOffset(moveOffset, loopedTime), 
					_ => 0f, 
				};
			}
			return 0f;
		}

		private static float CalcLoopedTimeOffsetParam(float offsetCycleDuration, float loopedTime)
		{
			return global::ReSekai.Decompiler.NativeImports.fmodf(global::ReSekai.Decompiler.NativeImports.fmodf(loopedTime, offsetCycleDuration) / offsetCycleDuration + 1f, 1f);
		}

		private static float CalcLoopOffset(IMoveOffset moveOffset, float loopedTime)
		{
			float num = moveOffset.OffsetCycleTimeSpan?.CalcDuration() ?? 0f;
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(global::ReSekai.Decompiler.NativeImports.fmodf(loopedTime, num) / num + 1f, 1f);
			int loopApplyPositionDivideAmount = moveOffset.LoopApplyPositionDivideAmount;
			if (loopApplyPositionDivideAmount >= 2)
			{
				num2 = (float)global::System.Math.Floor(num2 * (float)loopApplyPositionDivideAmount) / (float)loopApplyPositionDivideAmount;
			}
			return num2;
		}

		private static float CalcBeginToEndOffset(IMoveOffset moveOffset, float loopedTime)
		{
			float num = moveOffset.OffsetCycleTimeSpan?.CalcDuration() ?? 0f;
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(global::ReSekai.Decompiler.NativeImports.fmodf(loopedTime, num) / num + 1f, 1f);
			float beginOffset = moveOffset.BeginOffset;
			float endOffset = moveOffset.EndOffset;
			float num7;
			if (!(num2 < 0f))
			{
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
			return beginOffset + num7 * (endOffset - beginOffset);
		}

		private static float CalcGraphOffset(IMoveOffset moveOffset, float loopedTime)
		{
			if (moveOffset.GraphOffset != null)
			{
				float num = moveOffset.OffsetCycleTimeSpan?.CalcDuration() ?? 0f;
				float time = global::ReSekai.Decompiler.NativeImports.fmodf(global::ReSekai.Decompiler.NativeImports.fmodf(loopedTime, num) / num + 1f, 1f);
				return moveOffset.GraphOffset.Evaluate(time);
			}
			return 0f;
		}
	}
}
