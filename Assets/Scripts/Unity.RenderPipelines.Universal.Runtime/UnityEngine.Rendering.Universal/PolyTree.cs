using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class PolyTree : PolyNode
	{
		internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> m_AllPolys = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode>();

		public int Total
		{
			get
			{
				int num = m_AllPolys.Count;
				if (num >= 1)
				{
					num -= ((m_Childs[0] != m_AllPolys[0]) ? 1 : 0) & 1;
				}
				return num;
			}
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> allPolys = m_AllPolys;
			for (int num = 0; num < allPolys.Count; num++)
			{
				allPolys[num] = null;
				allPolys = m_AllPolys;
			}
			allPolys.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> childs = m_Childs;
			int count = childs.Count;
			childs.Clear();
		}

		public PolyNode GetFirst()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> childs = m_Childs;
			if (childs.Count >= 1)
			{
				return childs[0];
			}
			return null;
		}
	}
}
