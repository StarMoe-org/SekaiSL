using System.Collections.Generic;

namespace Sekai.Timeline.Common.ShaderProperty
{
	public class IntensityMixerBehaviour : ShaderPropertyControlGroupMixerBehaviourBase<float>
	{
		protected override void ApplyAll(float value, global::Sekai.Timeline.Common.ControlGroupLayerType layerType = global::Sekai.Timeline.Common.ControlGroupLayerType.Override)
		{
			if (Target == null)
			{
				return;
			}
			int groupCount = GetGroupCount();
			if (groupCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ApplyValue(Target.GetProperty(num), value, layerType);
				if (num + 1 == groupCount)
				{
					break;
				}
				num++;
			}
		}

		public override void ApplyRange(global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<float> processResults, global::Sekai.Timeline.Common.ControlGroupLayerType layerType = global::Sekai.Timeline.Common.ControlGroupLayerType.Override)
		{
			if (rangeIndexes == null || processResults == null || Target == null)
			{
				return;
			}
			int count = rangeIndexes.Count;
			if (count != processResults.Count || count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				int index = rangeIndexes[num];
				ApplyValue(value: processResults[num], property: Target.GetProperty(index), layerType: layerType);
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
		}

		private void ApplyValue(IShaderProperty property, float value, global::Sekai.Timeline.Common.ControlGroupLayerType layerType)
		{
			if (property != null)
			{
				switch (layerType)
				{
				case global::Sekai.Timeline.Common.ControlGroupLayerType.Override:
					property.Intensity = value;
					break;
				case global::Sekai.Timeline.Common.ControlGroupLayerType.Multiple:
					property.Intensity *= value;
					break;
				case global::Sekai.Timeline.Common.ControlGroupLayerType.Add:
					property.Intensity += value;
					break;
				}
			}
		}

		protected override float MultiplyValue(float value, float multiplicationFactor)
		{
			return value * multiplicationFactor;
		}

		protected override float AddValue(float value1, float value2)
		{
			return value1 + value2;
		}
	}
}
