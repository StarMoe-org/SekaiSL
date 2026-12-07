using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Timeline.Common.ShaderProperty
{
	public class MetaColorMixerBehaviour : ShaderPropertyMetaControlGroupMixerBehaviourBase<global::UnityEngine.Color>
	{
		protected override void ApplyAll(global::UnityEngine.Color value, global::Sekai.Timeline.Common.ControlGroupLayerType layerType = global::Sekai.Timeline.Common.ControlGroupLayerType.Override)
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

		public override void ApplyRange(global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<global::UnityEngine.Color> processResults, global::Sekai.Timeline.Common.ControlGroupLayerType layerType = global::Sekai.Timeline.Common.ControlGroupLayerType.Override)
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

		private void ApplyValue(int index, global::UnityEngine.Color value, global::Sekai.Timeline.Common.ControlGroupLayerType layerType)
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
							property.Color = value;
							break;
						case global::Sekai.Timeline.Common.ControlGroupLayerType.Multiple:
						{
							global::UnityEngine.Color color2 = property.Color;
							property.Color = new global::UnityEngine.Color
							{
								r = value.r * color2.r,
								g = value.g * color2.g,
								b = value.b * color2.b,
								a = value.a * color2.a
							};
							break;
						}
						case global::Sekai.Timeline.Common.ControlGroupLayerType.Add:
						{
							global::UnityEngine.Color color = property.Color;
							property.Color = new global::UnityEngine.Color
							{
								r = value.r + color.r,
								g = value.g + color.g,
								b = value.b + color.b,
								a = value.a + color.a
							};
							break;
						}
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

		protected override global::UnityEngine.Color MultiplyValue(global::UnityEngine.Color value, float multiply)
		{
			return new global::UnityEngine.Color
			{
				r = value.r * multiply,
				g = value.g * multiply,
				b = value.b * multiply,
				a = value.a * multiply
			};
		}

		protected override global::UnityEngine.Color AddValue(global::UnityEngine.Color value1, global::UnityEngine.Color value2)
		{
			return new global::UnityEngine.Color
			{
				r = value1.r + value2.r,
				g = value1.g + value2.g,
				b = value1.b + value2.b,
				a = value1.a + value2.a
			};
		}
	}
}
