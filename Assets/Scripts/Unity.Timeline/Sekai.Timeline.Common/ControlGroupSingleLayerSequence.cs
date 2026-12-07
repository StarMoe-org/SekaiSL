using System;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ControlGroupSingleLayerSequence<TRange, TProcess, TValue> : IControlGroupSingleLayerSequence<TValue>, IControlGroupDuration, IDeepCopy<ControlGroupSingleLayerSequence<TRange, TProcess, TValue>> where TRange : IControlGroupRange, new() where TProcess : IControlGroupProcess<TValue>, new()
	{
		[global::UnityEngine.TooltipAttribute("掛かる時間")]
		[global::UnityEngine.SerializeField]
		protected float duration = 1f;

		[global::UnityEngine.TooltipAttribute("このシーケンスで扱うプロセッサ")]
		[global::UnityEngine.SerializeField]
		protected ControlGroupProcessor<TRange, TProcess, TValue> processor = new ControlGroupProcessor<TRange, TProcess, TValue>();

		public float Duration => duration;

		public IControlGroupProcessor<TValue> Processor => processor;

		public ControlGroupSingleLayerSequence<TRange, TProcess, TValue> DeepCopy()
		{
			ControlGroupSingleLayerSequence<TRange, TProcess, TValue> controlGroupSingleLayerSequence = new ControlGroupSingleLayerSequence<TRange, TProcess, TValue>();
			controlGroupSingleLayerSequence.duration = duration;
			controlGroupSingleLayerSequence.processor = processor.DeepCopy();
			return controlGroupSingleLayerSequence;
		}
	}
}
