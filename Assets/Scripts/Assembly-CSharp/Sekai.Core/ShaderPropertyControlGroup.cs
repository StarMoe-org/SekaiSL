using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using Sekai.Timeline.Common;
using Sekai.Timeline.Common.ShaderProperty;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteAlways]
	public class ShaderPropertyControlGroup : global::Sekai.Timeline.Common.ControlGroupBase, global::Sekai.Timeline.Common.ShaderProperty.IShaderPropertyControlGroup
	{
		private global::Sekai.Timeline.Common.ShaderProperty.IShaderProperty[] m_ShaderProperties;

		private void InitializeIfNeed()
		{
			if (m_ShaderProperties == null)
			{
				m_ShaderProperties = ((global::System.Collections.Generic.List<global::UnityEngine.GameObject>)GroupTargets).Select((global::UnityEngine.GameObject t) => t.GetComponent<global::Sekai.Timeline.Common.ShaderProperty.IShaderProperty>()).ToArray();
			}
		}

		public void ClearProperties()
		{
			if (!m_ShaderProperties.IsNullOrEmpty())
			{
				global::Sekai.Timeline.Common.ShaderProperty.IShaderProperty[] shaderProperties = m_ShaderProperties;
				if (shaderProperties.Length < 1)
				{
					m_ShaderProperties = null;
					return;
				}
				long num = 0L;
				while (true)
				{
					global::Sekai.Timeline.Common.ShaderProperty.IShaderProperty shaderProperty = shaderProperties[(nint)num];
					if (shaderProperty != null)
					{
						shaderProperty.Color = new global::UnityEngine.Color
						{
							r = 1f,
							g = 1f,
							b = 1f,
							a = 1f
						};
						shaderProperty.Intensity = 1f;
					}
					if (num + 1L >= shaderProperties.Length)
					{
						break;
					}
					num++;
				}
				m_ShaderProperties = null;
			}
			else
			{
				m_ShaderProperties = null;
			}
		}

		public int GetPropertyCount()
		{
			InitializeIfNeed();
			return m_ShaderProperties?.Length ?? 0;
		}

		public global::Sekai.Timeline.Common.ShaderProperty.IShaderProperty GetProperty(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (((global::System.Collections.Generic.IReadOnlyCollection<global::UnityEngine.GameObject>)(global::System.Collections.Generic.List<global::UnityEngine.GameObject>)GroupTargets).Count <= index)
				{
					return null;
				}
				InitializeIfNeed();
				return m_ShaderProperties[index];
			}
			return null;
		}
	}
}
