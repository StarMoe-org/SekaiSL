using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Timeline.Common.TimeSpan;
using UnityEngine;

namespace Sekai.Timeline.Common.ControlGroupDefaultRange
{
	[global::System.SerializableAttribute]
	public class DefaultRange : global::Sekai.Timeline.Common.IControlGroupRange, IDefaultRangeMoveOffset, global::Sekai.Timeline.Common.IDeepCopy<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange>
	{
		[global::UnityEngine.TooltipAttribute("扱う対象範囲のタイプ")]
		[global::UnityEngine.SerializeField]
		protected DefaultRangeType rangeType;

		[global::UnityEngine.TooltipAttribute("対象範囲の連番になる数")]
		[global::UnityEngine.SerializeField]
		protected int serial;

		[global::UnityEngine.TooltipAttribute("対象範囲の連番間の間隔の数")]
		[global::UnityEngine.SerializeField]
		protected int interval;

		[global::UnityEngine.TooltipAttribute("カスタム指定するインデックスリスト")]
		[global::UnityEngine.SerializeField]
		protected global::System.Collections.Generic.List<int> customIndexes;

		[global::UnityEngine.TooltipAttribute("対象範囲の純粋なオフセットインデックス")]
		[global::UnityEngine.SerializeField]
		protected int offsetIndex;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("オフセットインデックスが実際のインデックスの範囲外に出た時に範囲内でループするように再計算するかどうか")]
		protected bool isLoop;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("扱う対象範囲にオフセットをつける時間のタイプ")]
		protected DefaultRangeMoveOffsetType rangeOffsetType;

		[global::UnityEngine.TooltipAttribute("オフセットの開始点のインデックス")]
		[global::UnityEngine.SerializeField]
		protected int beginIndex;

		[global::UnityEngine.TooltipAttribute("オフセットの終了点のインデックス")]
		[global::UnityEngine.SerializeField]
		protected int endIndex;

		[global::UnityEngine.TooltipAttribute("1オフセット進む速さ")]
		[global::UnityEngine.SerializeField]
		protected Sekai.Timeline.Common.TimeSpan.TimeSpan offsetTimeSpan = new Sekai.Timeline.Common.TimeSpan.TimeSpan();

		public DefaultRangeType RangeType => rangeType;

		public int SerialRange => serial;

		public int IntervalRange => interval;

		public global::System.Collections.Generic.IReadOnlyList<int> CustomIndexes => customIndexes;

		public int OffsetIndex => offsetIndex;

		public bool IsLoopRange => isLoop;

		public DefaultRangeMoveOffsetType RangeOffsetType => rangeOffsetType;

		public int BeginOffsetIndex => beginIndex;

		public int EndOffsetIndex => endIndex;

		public Sekai.Timeline.Common.TimeSpan.TimeSpan OffsetTimeSpan => offsetTimeSpan;

		public DefaultRange DeepCopy()
		{
			DefaultRange defaultRange = new DefaultRange();
			DefaultRangeType defaultRangeType = rangeType;
			int num = serial;
			defaultRange.rangeType = defaultRangeType;
			defaultRange.serial = num;
			defaultRange.interval = interval;
			global::System.Collections.Generic.List<int> list = customIndexes;
			defaultRange.customIndexes = ((list == null) ? null : new global::System.Collections.Generic.List<int>(list));
			defaultRange.offsetIndex = offsetIndex;
			defaultRange.isLoop = isLoop;
			DefaultRangeMoveOffsetType defaultRangeMoveOffsetType = rangeOffsetType;
			int num2 = beginIndex;
			defaultRange.rangeOffsetType = defaultRangeMoveOffsetType;
			defaultRange.beginIndex = num2;
			defaultRange.endIndex = endIndex;
			Sekai.Timeline.Common.TimeSpan.TimeSpan timeSpan = offsetTimeSpan;
			defaultRange.offsetTimeSpan = ((timeSpan == null) ? new Sekai.Timeline.Common.TimeSpan.TimeSpan() : timeSpan.DeepCopy());
			return defaultRange;
		}

		public void GetRangeIndexes(int groupCount, double loopedTime, global::System.Collections.Generic.List<int> rangeIndexes)
		{
			if (rangeIndexes == null)
			{
				return;
			}
			rangeIndexes.Clear();
			if (groupCount < 1 || loopedTime < 0.0)
			{
				return;
			}
			DefaultRangeType defaultRangeType = rangeType;
			if ((uint)defaultRangeType <= 3u)
			{
				bool isRepeat;
				switch (defaultRangeType)
				{
				case DefaultRangeType.CustomGroup:
					GetTargetIndexesCustomGroup(groupCount, (float)loopedTime, rangeIndexes);
					break;
				case DefaultRangeType.SerialIntervalRepeat:
					isRepeat = true;
					goto IL_00f5;
				case DefaultRangeType.SerialIntervalSingle:
					isRepeat = false;
					goto IL_00f5;
				default:
					{
						GetTargetIndexesAll(groupCount, (float)loopedTime, rangeIndexes);
						break;
					}
					IL_00f5:
					GetTargetIndexesSerialOffset(groupCount, (float)loopedTime, isRepeat, rangeIndexes);
					break;
				}
			}
		}

		private int CalcLoopIndex(int groupCount, int index)
		{
			int num = index;
			int num2 = index;
			int num3 = groupCount;
			int num4 = num2;
			int num5 = num - num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			} * groupCount + groupCount;
			int num6 = index;
			int num7 = index;
			int num8 = groupCount;
			int num9 = num7;
			int num10 = num6 - num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			} * groupCount + groupCount;
			int num11 = groupCount;
			int num12 = num10;
			return num5 - num11 switch
			{
				0 => 0, 
				-1 => -num12, 
				_ => num12 / num11, 
			} * groupCount;
		}

		private void GetTargetIndexesAll(int groupCount, float loopedTime, global::System.Collections.Generic.List<int> indexes)
		{
			int num = DefaultRangeMoveOffsetImpl.CalcOffset(this, groupCount, loopedTime);
			if (groupCount < 1)
			{
				return;
			}
			int num2 = offsetIndex;
			int num3 = 0;
			while (true)
			{
				int item;
				if (num + num2 + num3 >= 0 && num + num2 + num3 < groupCount)
				{
					item = num + num2 + num3;
				}
				else
				{
					int num4 = num + num2 + num3;
					int num5 = num + num2 + num3;
					int num6 = groupCount;
					int num7 = num5;
					int num8 = num4 - num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					} * groupCount + groupCount;
					int num9 = num + num2 + num3;
					int num10 = num + num2 + num3;
					int num11 = groupCount;
					int num12 = num10;
					int num13 = num9 - num11 switch
					{
						0 => 0, 
						-1 => -num12, 
						_ => num12 / num11, 
					} * groupCount + groupCount;
					int num14 = groupCount;
					int num15 = num13;
					item = num8 - num14 switch
					{
						0 => 0, 
						-1 => -num15, 
						_ => num15 / num14, 
					} * groupCount;
				}
				indexes.Add(item);
				if (groupCount == num3 + 1)
				{
					break;
				}
				num3++;
			}
		}

		private void GetTargetIndexesSerialOffset(int groupCount, float loopedTime, bool isRepeat, global::System.Collections.Generic.List<int> indexes)
		{
			int num = serial;
			int num2 = interval;
			if (num2 + num < 1)
			{
				return;
			}
			int num3 = DefaultRangeMoveOffsetImpl.CalcOffset(this, groupCount, loopedTime);
			if (groupCount < 1)
			{
				return;
			}
			int num4 = offsetIndex;
			int num5 = 0;
			while (true)
			{
				int num6;
				if (!isRepeat)
				{
					num6 = num5;
				}
				else
				{
					int num7 = num5;
					int num8 = num5;
					int num9 = num2 + num;
					int num10 = num8;
					num6 = num7 - num9 switch
					{
						0 => 0, 
						-1 => -num10, 
						_ => num10 / num9, 
					} * (num2 + num);
				}
				if (num6 < serial)
				{
					int item;
					if (num3 + num4 + num5 >= 0 && num3 + num4 + num5 < groupCount)
					{
						item = num3 + num4 + num5;
					}
					else
					{
						if (!isLoop)
						{
							goto IL_034f;
						}
						int num11 = num3 + num4 + num5;
						int num12 = num3 + num4 + num5;
						int num13 = groupCount;
						int num14 = num12;
						int num15 = num11 - num13 switch
						{
							0 => 0, 
							-1 => -num14, 
							_ => num14 / num13, 
						} * groupCount + groupCount;
						int num16 = num3 + num4 + num5;
						int num17 = num3 + num4 + num5;
						int num18 = groupCount;
						int num19 = num17;
						int num20 = num16 - num18 switch
						{
							0 => 0, 
							-1 => -num19, 
							_ => num19 / num18, 
						} * groupCount + groupCount;
						int num21 = groupCount;
						int num22 = num20;
						item = num15 - num21 switch
						{
							0 => 0, 
							-1 => -num22, 
							_ => num22 / num21, 
						} * groupCount;
					}
					indexes.Add(item);
				}
				IL_034f:
				if (groupCount == num5 + 1)
				{
					break;
				}
				num5++;
			}
		}

		private void GetTargetIndexesCustomGroup(int groupCount, float loopedTime, global::System.Collections.Generic.List<int> indexes)
		{
			global::System.Collections.Generic.List<int> list = customIndexes;
			if (list == null || ((global::System.Collections.Generic.IReadOnlyCollection<int>)list).Count < 1)
			{
				return;
			}
			int num = DefaultRangeMoveOffsetImpl.CalcOffset(this, groupCount, loopedTime);
			if (groupCount < 1)
			{
				return;
			}
			int num2 = offsetIndex;
			int num3 = 0;
			while (true)
			{
				if (global::System.Linq.Enumerable.Contains(customIndexes, num3))
				{
					int item;
					if (num + num2 + num3 >= 0 && num + num2 + num3 < groupCount)
					{
						item = num + num2 + num3;
					}
					else
					{
						if (!isLoop)
						{
							goto IL_02d9;
						}
						int num4 = num + num2 + num3;
						int num5 = num + num2 + num3;
						int num6 = groupCount;
						int num7 = num5;
						int num8 = num4 - num6 switch
						{
							0 => 0, 
							-1 => -num7, 
							_ => num7 / num6, 
						} * groupCount + groupCount;
						int num9 = num + num2 + num3;
						int num10 = num + num2 + num3;
						int num11 = groupCount;
						int num12 = num10;
						int num13 = num9 - num11 switch
						{
							0 => 0, 
							-1 => -num12, 
							_ => num12 / num11, 
						} * groupCount + groupCount;
						int num14 = groupCount;
						int num15 = num13;
						item = num8 - num14 switch
						{
							0 => 0, 
							-1 => -num15, 
							_ => num15 / num14, 
						} * groupCount;
					}
					indexes.Add(item);
				}
				IL_02d9:
				if (groupCount == num3 + 1)
				{
					break;
				}
				num3++;
			}
		}
	}
}
