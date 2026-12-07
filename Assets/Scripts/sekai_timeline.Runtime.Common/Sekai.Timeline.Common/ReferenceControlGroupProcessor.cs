using System;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ReferenceControlGroupProcessor<TRange, TProcess, TValue> : IControlGroupProcessor<TValue>, IDeepCopy<ReferenceControlGroupProcessor<TRange, TProcess, TValue>>, IReferenceParam<ReferenceControlGroupProcessor<TRange, TProcess, TValue>> where TRange : IControlGroupRange, IReferenceParam<TRange>, new() where TProcess : IControlGroupProcess<TValue>, IReferenceParam<TProcess>, new()
	{
		[global::UnityEngine.TooltipAttribute("パラメータに対するレイヤーとしての挙動タイプ")]
		[global::UnityEngine.SerializeField]
		protected ControlGroupLayerType layerType;

		[global::UnityEngine.TooltipAttribute("対象範囲を指定するパラメータ")]
		[global::UnityEngine.SerializeField]
		protected TRange range = new TRange();

		[global::UnityEngine.TooltipAttribute("対象範囲に対しての処理を指定するパラメータ")]
		[global::UnityEngine.SerializeField]
		protected TProcess process = new TProcess();

		public ControlGroupLayerType LayerType => layerType;

		public IControlGroupRange Range => range;

		public IControlGroupProcess<TValue> Process => process;

		public ReferenceControlGroupProcessor<TRange, TProcess, TValue> DeepCopy()
		{
			ReferenceControlGroupProcessor<TRange, TProcess, TValue> referenceControlGroupProcessor = new ReferenceControlGroupProcessor<TRange, TProcess, TValue>();
			ControlGroupLayerType controlGroupLayerType = layerType;
			referenceControlGroupProcessor.layerType = controlGroupLayerType;
			if (range is IDeepCopy<TRange> deepCopy)
			{
				TRange val = deepCopy.DeepCopy();
				referenceControlGroupProcessor.range = val;
			}
			if (process is IDeepCopy<TProcess> deepCopy2)
			{
				TProcess val2 = deepCopy2.DeepCopy();
				referenceControlGroupProcessor.process = val2;
			}
			return referenceControlGroupProcessor;
		}
	}
}
