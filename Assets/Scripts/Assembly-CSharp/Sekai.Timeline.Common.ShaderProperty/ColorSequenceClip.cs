using System;
using System.Collections.Generic;
using Sekai.Timeline.Common.ControlGroupColorProcess;
using Sekai.Timeline.Common.ControlGroupDefaultRange;
using UnityEngine;

namespace Sekai.Timeline.Common.ShaderProperty
{
	[global::System.SerializableAttribute]
	public class ColorSequenceClip : ShaderPropertyControlGroupClipBase<global::UnityEngine.Color>, global::Sekai.Timeline.Common.IControlGroupSingleLayerSequenceClip<global::UnityEngine.Color>, global::Sekai.Timeline.Common.IControlGroupClip<global::UnityEngine.Color>
	{
		[global::UnityEngine.TooltipAttribute("このクリップで扱うシーケンスリスト")]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Timeline.Common.ControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange, global::Sekai.Timeline.Common.ControlGroupColorProcess.ColorProcess, global::UnityEngine.Color>> sequences = new global::System.Collections.Generic.List<global::Sekai.Timeline.Common.ControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange, global::Sekai.Timeline.Common.ControlGroupColorProcess.ColorProcess, global::UnityEngine.Color>>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Timeline.Common.IControlGroupSingleLayerSequence<global::UnityEngine.Color>> Sequences => sequences;

		public double GetLoopedTime(double timeFromClipStart)
		{
			return global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetLoopedTime(sequences, timeFromClipStart);
		}

		public void GetSequenceAndLoopedTimeFromSequenceStart(double loopedTime, out global::Sekai.Timeline.Common.IControlGroupProcessor<global::UnityEngine.Color> processor, out double loopedTimeFromSequenceStart)
		{
			global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetSequenceIndexAndTime(sequences, loopedTime, out var sequenceIndex, out var loopedTimeFromSequenceStart2);
			loopedTimeFromSequenceStart = loopedTimeFromSequenceStart2;
			if ((uint)sequenceIndex >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::Sekai.Timeline.Common.ControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange, global::Sekai.Timeline.Common.ControlGroupColorProcess.ColorProcess, global::UnityEngine.Color>> list = sequences;
				int count = list.Count;
				if (sequenceIndex >= count)
				{
					processor = null;
				}
				else
				{
					processor = (global::Sekai.Timeline.Common.ControlGroupProcessor<global::Sekai.Timeline.Common.ControlGroupDefaultRange.DefaultRange, global::Sekai.Timeline.Common.ControlGroupColorProcess.ColorProcess, global::UnityEngine.Color>)list[sequenceIndex].Processor;
				}
			}
			else
			{
				processor = null;
			}
		}
	}
}
