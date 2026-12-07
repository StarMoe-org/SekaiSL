using System.Collections.Generic;
using ReSekai.Decompiler;

namespace Sekai.Timeline.Common.ArrangeOffset
{
	public static class ArrangeOffsetImpl
	{
		public static void CalcOffsets(IArrangeOffset arrangeOffset, int groupCount, global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<float> arrangeOffsets = null)
		{
			if (arrangeOffset == null || groupCount < 1 || rangeIndexes == null || arrangeOffsets == null || rangeIndexes.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				arrangeOffsets.Add(0f);
				if (num + 1 >= rangeIndexes.Count)
				{
					break;
				}
				num++;
			}
			switch (arrangeOffset.ArrangeOffsetType)
			{
			case ArrangeOffsetType.ArrangedByControlGroupIndex:
				CalcOffsetsArrangedByControlGroupIndex(arrangeOffsets, groupCount, rangeIndexes);
				break;
			case ArrangeOffsetType.ArrangedByRange:
				CalcOffsetsArrangedByRange(arrangeOffsets);
				break;
			case ArrangeOffsetType.ArrangedByDivide:
				CalcOffsetsArrangedByDivide(arrangeOffsets, arrangeOffset);
				break;
			}
		}

		private static void CalcOffsetsArrangedByControlGroupIndex(global::System.Collections.Generic.List<float> arrangeOffsets, int groupCount, global::System.Collections.Generic.List<int> rangeIndexes)
		{
			if (arrangeOffsets.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				arrangeOffsets[num] = (float)rangeIndexes[num] / (float)groupCount;
				if (num + 1 >= arrangeOffsets.Count)
				{
					break;
				}
				num++;
			}
		}

		private static void CalcOffsetsArrangedByRange(global::System.Collections.Generic.List<float> arrangeOffsets)
		{
			int count = arrangeOffsets.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				arrangeOffsets[num] = (float)num / (float)count;
				if (count == num + 1)
				{
					break;
				}
				num++;
			}
		}

		private static void CalcOffsetsArrangedByDivide(global::System.Collections.Generic.List<float> arrangeOffsets, IArrangeOffset arrangeOffset)
		{
			int divideGroupSize = arrangeOffset.DivideGroupSize;
			if (arrangeOffset.DivideGroupSize < 1 || arrangeOffsets.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				arrangeOffsets[num] = global::ReSekai.Decompiler.NativeImports.fmodf(num, divideGroupSize) / (float)divideGroupSize;
				if (num + 1 >= arrangeOffsets.Count)
				{
					break;
				}
				num++;
			}
		}
	}
}
