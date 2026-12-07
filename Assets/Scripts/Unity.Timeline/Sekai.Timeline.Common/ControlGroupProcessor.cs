using System;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ControlGroupProcessor<TRange, TProcess, TValue> : IControlGroupProcessor<TValue>, IDeepCopy<ControlGroupProcessor<TRange, TProcess, TValue>> where TRange : IControlGroupRange, new() where TProcess : IControlGroupProcess<TValue>, new()
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("パラメータに対するレイヤーとしての挙動タイプ")]
		protected ControlGroupLayerType layerType;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("対象範囲を指定するパラメータ")]
		protected TRange range = new TRange();

		[global::UnityEngine.TooltipAttribute("対象範囲に対しての処理を指定するパラメータ")]
		[global::UnityEngine.SerializeField]
		protected TProcess process = new TProcess();

		public ControlGroupLayerType LayerType => layerType;

		public IControlGroupRange Range => range;

		public IControlGroupProcess<TValue> Process => process;

		public ControlGroupProcessor<TRange, TProcess, TValue> DeepCopy()
		{
			ControlGroupProcessor<TRange, TProcess, TValue> controlGroupProcessor = new ControlGroupProcessor<TRange, TProcess, TValue>();
			ControlGroupLayerType controlGroupLayerType = layerType;
			controlGroupProcessor.layerType = controlGroupLayerType;
			if (range is IDeepCopy<TRange> deepCopy)
			{
				TRange val = deepCopy.DeepCopy();
				controlGroupProcessor.range = val;
			}
			if (process is IDeepCopy<TProcess> deepCopy2)
			{
				TProcess val2 = deepCopy2.DeepCopy();
				controlGroupProcessor.process = val2;
			}
			return controlGroupProcessor;
		}
	}
}
