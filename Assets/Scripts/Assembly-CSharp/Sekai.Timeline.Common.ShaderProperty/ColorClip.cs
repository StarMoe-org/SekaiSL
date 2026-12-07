using System;
using Sekai.Timeline.Common.ControlGroupColorProcess;
using Sekai.Timeline.Common.ControlGroupDefaultRange;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common.ShaderProperty
{
	[global::System.SerializableAttribute]
	public class ColorClip : ShaderPropertyControlGroupClipBase<global::UnityEngine.Color>, global::Sekai.Timeline.Common.IControlGroupSingleLayerClip<global::UnityEngine.Color>, global::Sekai.Timeline.Common.IControlGroupClip<global::UnityEngine.Color>
	{
		[global::UnityEngine.TooltipAttribute("このクリップで扱うシーケンス")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.ReferenceDefaultRange, global::Sekai.Timeline.Common.ControlGroupColorProcess.ReferenceColorProcess, global::UnityEngine.Color> sequence = new global::Sekai.Timeline.Common.ReferenceControlGroupSingleLayerSequence<global::Sekai.Timeline.Common.ControlGroupDefaultRange.ReferenceDefaultRange, global::Sekai.Timeline.Common.ControlGroupColorProcess.ReferenceColorProcess, global::UnityEngine.Color>();

		public global::Sekai.Timeline.Common.IControlGroupSingleLayerSequence<global::UnityEngine.Color> Sequence => sequence;

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public double GetLoopedTime(double timeFromClipStart)
		{
			return global::Sekai.Timeline.Common.ControlGroupProcessorImpl.GetLoopedTime(sequence, timeFromClipStart);
		}

		public void GetSequenceAndLoopedTimeFromSequenceStart(double loopedTime, out global::Sekai.Timeline.Common.IControlGroupProcessor<global::UnityEngine.Color> processor, out double loopedTimeFromSequenceStart)
		{
			processor = (global::Sekai.Timeline.Common.ReferenceControlGroupProcessor<global::Sekai.Timeline.Common.ControlGroupDefaultRange.ReferenceDefaultRange, global::Sekai.Timeline.Common.ControlGroupColorProcess.ReferenceColorProcess, global::UnityEngine.Color>)sequence.Processor;
			loopedTimeFromSequenceStart = loopedTime;
		}
	}
}
