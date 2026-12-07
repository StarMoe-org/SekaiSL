using System;
using System.Collections.Generic;
using Sekai.Timeline.Common.ControlGroupDefaultRange;
using Sekai.Timeline.Common.ControlGroupFloatProcess;
using UnityEngine;

namespace Sekai.Timeline.Common.ShaderProperty
{
	[global::System.SerializableAttribute]
	public class IntensitySequenceClip : ShaderPropertyControlGroupClipBase<float>, global::Sekai.Timeline.Common.IControlGroupSingleLayerSequenceClip<float>, global::Sekai.Timeline.Common.IControlGroupClip<float>
	{
		[global::UnityEngine.TooltipAttribute("このクリップで扱うシーケンス")]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Timeline.Common.ControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange, global::Sekai.Timeline.Common.ControlGroupFloatProcess.FloatProcess, float>> sequences = new global::System.Collections.Generic.List<global::Sekai.Timeline.Common.ControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange, global::Sekai.Timeline.Common.ControlGroupFloatProcess.FloatProcess, float>>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Timeline.Common.IControlGroupSingleLayerSequence<float>> Sequences => sequences;

		public double GetLoopedTime(double timeFromClipStart)
		{
			return global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetLoopedTime(sequences, timeFromClipStart);
		}

		public void GetSequenceAndLoopedTimeFromSequenceStart(double loopedTime, out global::Sekai.Timeline.Common.IControlGroupProcessor<float> processor, out double loopedTimeFromSequenceStart)
		{
			global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetSequenceIndexAndTime(sequences, loopedTime, out var sequenceIndex, out var loopedTimeFromSequenceStart2);
			loopedTimeFromSequenceStart = loopedTimeFromSequenceStart2;
			if ((uint)sequenceIndex >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::Sekai.Timeline.Common.ControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange, global::Sekai.Timeline.Common.ControlGroupFloatProcess.FloatProcess, float>> list = sequences;
				int count = list.Count;
				if (sequenceIndex >= count)
				{
					processor = null;
				}
				else
				{
					processor = (global::Sekai.Timeline.Common.ControlGroupProcessor<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange, global::Sekai.Timeline.Common.ControlGroupFloatProcess.FloatProcess, float>)list[sequenceIndex].Processor;
				}
			}
			else
			{
				processor = null;
			}
		}
	}
}
