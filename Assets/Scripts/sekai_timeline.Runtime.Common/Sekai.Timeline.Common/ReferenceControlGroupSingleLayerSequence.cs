using System;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ReferenceControlGroupSingleLayerSequence<TRange, TProcess, TValue> : IControlGroupSingleLayerSequence<TValue>, IControlGroupDuration, IDeepCopy<ReferenceControlGroupSingleLayerSequence<TRange, TProcess, TValue>>, IReferenceParam<ReferenceControlGroupSingleLayerSequence<TRange, TProcess, TValue>> where TRange : IControlGroupRange, IReferenceParam<TRange>, new() where TProcess : IControlGroupProcess<TValue>, IReferenceParam<TProcess>, new()
	{
		[global::UnityEngine.TooltipAttribute("掛かる時間")]
		[global::UnityEngine.SerializeField]
		protected float duration = 1f;

		[global::UnityEngine.TooltipAttribute("このシーケンスで扱うプロセッサ")]
		[global::UnityEngine.SerializeField]
		protected ReferenceControlGroupProcessor<TRange, TProcess, TValue> processor = new ReferenceControlGroupProcessor<TRange, TProcess, TValue>();

		public float Duration => duration;

		public IControlGroupProcessor<TValue> Processor => processor;

		public ReferenceControlGroupSingleLayerSequence<TRange, TProcess, TValue> DeepCopy()
		{
			ReferenceControlGroupSingleLayerSequence<TRange, TProcess, TValue> referenceControlGroupSingleLayerSequence = new ReferenceControlGroupSingleLayerSequence<TRange, TProcess, TValue>();
			referenceControlGroupSingleLayerSequence.duration = duration;
			referenceControlGroupSingleLayerSequence.processor = processor.DeepCopy();
			return referenceControlGroupSingleLayerSequence;
		}
	}
}
