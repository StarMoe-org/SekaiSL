using System.Collections.Generic;
using System.Linq;
using ReSekai.Decompiler;

namespace Sekai.Timeline.Common
{
	public static class ControlGroupProcessorImpl
	{
		public static void ProcessSingleLayerClip<TValue>(IControlGroupSingleLayerClip<TValue> clip, double timeFromClipStart, int groupCount, global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<TValue> clipResult)
		{
			if (clip == null || timeFromClipStart < 0.0 || groupCount < 1)
			{
				return;
			}
			IControlGroupSingleLayerSequence<TValue> sequence = clip.Sequence;
			if (sequence != null)
			{
				double loopedTime = GetLoopedTime(sequence, timeFromClipStart);
				if (!(loopedTime < 0.0))
				{
					IControlGroupProcessor<TValue> processor = sequence.Processor;
					rangeIndexes.Clear();
					GetRangeIndexes(processor, loopedTime, groupCount, rangeIndexes);
					GetProcessResult(processor, loopedTime, groupCount, rangeIndexes, clipResult);
				}
			}
		}

		public static double GetLoopedTime<TValue>(IControlGroupSingleLayerSequence<TValue> sequence, double timeFromClipStart)
		{
			return global::ReSekai.Decompiler.NativeImports.fmod(timeFromClipStart, sequence.Duration);
		}

		public static void ProcessSingleLayerSequenceClip<TValue>(IControlGroupSingleLayerSequenceClip<TValue> clip, double timeFromClipStart, int groupCount, global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<TValue> clipResult)
		{
			if (clip == null || timeFromClipStart < 0.0 || groupCount < 1)
			{
				return;
			}
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Timeline.Common.IControlGroupSingleLayerSequence<TValue>> sequences = clip.Sequences;
			if (sequences == null || sequences.Count < 1)
			{
				return;
			}
			double loopedTime = GetLoopedTime(sequences, timeFromClipStart);
			if (!(loopedTime < 0.0))
			{
				GetSequenceIndexAndTime(sequences, loopedTime, out var sequenceIndex, out var loopedTimeFromSequenceStart);
				if ((uint)sequenceIndex >> 31 << 31 == 0 && sequences[sequenceIndex] != null)
				{
					IControlGroupProcessor<TValue> processor = sequences[sequenceIndex].Processor;
					rangeIndexes.Clear();
					GetRangeIndexes(processor, loopedTimeFromSequenceStart, groupCount, rangeIndexes);
					GetProcessResult(processor, loopedTimeFromSequenceStart, groupCount, rangeIndexes, clipResult);
				}
			}
		}

		public static double GetLoopedTime<TValue>(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Timeline.Common.IControlGroupSingleLayerSequence<TValue>> sequences, double timeFromClipStart)
		{
			return global::ReSekai.Decompiler.NativeImports.fmod(timeFromClipStart, sequences.Where((IControlGroupSingleLayerSequence<TValue> s) => s.Duration > 0f).Sum((IControlGroupSingleLayerSequence<TValue> s) => s.Duration));
		}

		public static void GetSequenceIndexAndTime(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Timeline.Common.IControlGroupDuration> sequences, double loopedTime, out int sequenceIndex, out double loopedTimeFromSequenceStart)
		{
			sequenceIndex = -1;
			loopedTimeFromSequenceStart = -1.0;
			if (sequences == null || sequences.Count < 1)
			{
				return;
			}
			int num = 0;
			double num2 = 0.0;
			while (true)
			{
				if (num >= sequences.Count)
				{
					return;
				}
				float duration = sequences[num].Duration;
				if (!(duration <= 0f))
				{
					if (!(num2 <= loopedTime))
					{
						num2 += (double)duration;
					}
					else
					{
						if (num2 + (double)duration > loopedTime)
						{
							break;
						}
						num2 += (double)duration;
					}
				}
				num++;
			}
			sequenceIndex = num;
			loopedTimeFromSequenceStart = loopedTime - num2;
		}

		public static void GetProcessResult<TValue>(IControlGroupProcessor<TValue> processor, double loopedTime, int groupCount, global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<TValue> clipResult)
		{
			if (!(loopedTime < 0.0) && groupCount >= 1)
			{
				processor.Process?.GetProcessResult(groupCount, loopedTime, rangeIndexes, clipResult);
			}
		}

		public static void GetRangeIndexes<TValue>(IControlGroupProcessor<TValue> processor, double loopedTime, int groupCount, global::System.Collections.Generic.List<int> rangeIndexes)
		{
			if (!(loopedTime < 0.0) && groupCount >= 1)
			{
				processor.Range?.GetRangeIndexes(groupCount, loopedTime, rangeIndexes);
			}
		}
	}
}
