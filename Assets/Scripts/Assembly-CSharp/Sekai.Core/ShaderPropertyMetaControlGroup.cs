using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using Sekai.Timeline.Common;
using Sekai.Timeline.Common.ShaderProperty;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteAlways]
	public class ShaderPropertyMetaControlGroup : global::Sekai.Timeline.Common.ControlGroupBase, global::Sekai.Timeline.Common.ShaderProperty.IShaderPropertyMetaControlGroup
	{
		private global::Sekai.Timeline.Common.ShaderProperty.IShaderPropertyControlGroup[] m_ShaderPropertyControlGroups;

		private void InitializeIfNeed()
		{
			if (m_ShaderPropertyControlGroups == null)
			{
				m_ShaderPropertyControlGroups = ((global::System.Collections.Generic.List<global::UnityEngine.GameObject>)GroupTargets).Select((global::UnityEngine.GameObject t) => t.GetComponent<global::Sekai.Timeline.Common.ShaderProperty.IShaderPropertyControlGroup>()).ToArray();
			}
		}

		public void ClearControlGroups()
		{
			if (!m_ShaderPropertyControlGroups.IsNullOrEmpty())
			{
				global::Sekai.Timeline.Common.ShaderProperty.IShaderPropertyControlGroup[] shaderPropertyControlGroups = m_ShaderPropertyControlGroups;
				if (shaderPropertyControlGroups.Length < 1)
				{
					m_ShaderPropertyControlGroups = null;
					return;
				}
				long num = 0L;
				while (true)
				{
					global::Sekai.Timeline.Common.ShaderProperty.IShaderPropertyControlGroup shaderPropertyControlGroup = shaderPropertyControlGroups[(nint)num];
					if (shaderPropertyControlGroup != null && shaderPropertyControlGroup is ShaderPropertyControlGroup)
					{
						(shaderPropertyControlGroup as ShaderPropertyControlGroup).ClearProperties();
					}
					if (num + 1L >= shaderPropertyControlGroups.Length)
					{
						break;
					}
					num++;
				}
				m_ShaderPropertyControlGroups = null;
			}
			else
			{
				m_ShaderPropertyControlGroups = null;
			}
		}

		public int GetControlGroupCount()
		{
			InitializeIfNeed();
			return m_ShaderPropertyControlGroups?.Length ?? 0;
		}

		public global::Sekai.Timeline.Common.ShaderProperty.IShaderPropertyControlGroup GetControlGroup(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (((global::System.Collections.Generic.IReadOnlyCollection<global::UnityEngine.GameObject>)(global::System.Collections.Generic.List<global::UnityEngine.GameObject>)GroupTargets).Count <= index)
				{
					return null;
				}
				InitializeIfNeed();
				return m_ShaderPropertyControlGroups[index];
			}
			return null;
		}
	}
}
