using System.Collections.Generic;

namespace Sekai.Timeline.Common.ShaderProperty
{
	public class MetaIntensityMixerBehaviour : ShaderPropertyMetaControlGroupMixerBehaviourBase<float>
	{
		protected override void ApplyAll(float value, global::Sekai.Timeline.Common.ControlGroupLayerType layerType = global::Sekai.Timeline.Common.ControlGroupLayerType.Override)
		{
			if (Target == null)
			{
				return;
			}
			int subGroupMinCount = GetSubGroupMinCount();
			if (subGroupMinCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ApplyValue(num, value, layerType);
				if (subGroupMinCount == num + 1)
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
				ApplyValue(rangeIndexes[num], processResults[num], layerType);
				if (count == num + 1)
				{
					break;
				}
				num++;
			}
		}

		private void ApplyValue(int index, float value, global::Sekai.Timeline.Common.ControlGroupLayerType layerType)
		{
			int subGroupMinCount = GetSubGroupMinCount();
			if ((uint)index >> 31 << 31 != 0 || subGroupMinCount <= index)
			{
				return;
			}
			int controlGroupCount = Target.GetControlGroupCount();
			if (controlGroupCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				IShaderPropertyControlGroup controlGroup = Target.GetControlGroup(num);
				if (controlGroup != null)
				{
					IShaderProperty property = controlGroup.GetProperty(index);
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
				if (num + 1 == controlGroupCount)
				{
					break;
				}
				num++;
			}
		}

		protected override float MultiplyValue(float value, float multiply)
		{
			return value * multiply;
		}

		protected override float AddValue(float value1, float value2)
		{
			return value1 + value2;
		}
	}
}
