using System;
using Sekai.Timeline.Common.ControlGroupDefaultRange;
using Sekai.Timeline.Common.ControlGroupFloatProcess;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common.ShaderProperty
{
	[global::System.SerializableAttribute]
	public class IntensityClip : ShaderPropertyControlGroupClipBase<float>, global::Sekai.Timeline.Common.IControlGroupSingleLayerClip<float>, global::Sekai.Timeline.Common.IControlGroupClip<float>
	{
		[global::UnityEngine.TooltipAttribute("このクリップで扱うシーケンス")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.ReferenceDefaultRange, global::Sekai.Timeline.Common.ControlGroupFloatProcess.ReferenceFloatProcess, float> sequence = new global::Sekai.Timeline.Common.ReferenceControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.ReferenceDefaultRange, global::Sekai.Timeline.Common.ControlGroupFloatProcess.ReferenceFloatProcess, float>();

		public global::Sekai.Timeline.Common.IControlGroupSingleLayerSequence<float> Sequence => sequence;

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public double GetLoopedTime(double timeFromClipStart)
		{
			return global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetLoopedTime(sequence, timeFromClipStart);
		}

		public void GetSequenceAndLoopedTimeFromSequenceStart(double loopedTime, out global::Sekai.Timeline.Common.IControlGroupProcessor<float> processor, out double loopedTimeFromSequenceStart)
		{
			processor = (global::Sekai.Timeline.Common.ReferenceControlGroupProcessor<global::Sekai.Timeline.Common.ControlGroupDefaultRange.ReferenceDefaultRange, global::Sekai.Timeline.Common.ControlGroupFloatProcess.ReferenceFloatProcess, float>)sequence.Processor;
			loopedTimeFromSequenceStart = loopedTime;
		}
	}
}
