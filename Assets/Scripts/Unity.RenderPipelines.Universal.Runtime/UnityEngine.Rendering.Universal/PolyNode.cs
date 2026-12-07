using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class PolyNode
	{
		internal PolyNode m_Parent;

		internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> m_polygon = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint>();

		internal int m_Index;

		internal JoinType m_jointype;

		internal EndType m_endtype;

		internal global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> m_Childs = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode>();

		public int ChildCount => m_Childs.Count;

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.IntPoint> Contour => m_polygon;

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> Childs => m_Childs;

		public PolyNode Parent => m_Parent;

		public bool IsHole
		{
			get
			{
				PolyNode polyNode = this;
				bool flag = true;
				while (true)
				{
					polyNode = polyNode.m_Parent;
					if (polyNode == null)
					{
						break;
					}
					flag = !flag;
				}
				return flag;
			}
		}

		public bool IsOpen { get; set; }

		private bool IsHoleNode()
		{
			PolyNode polyNode = this;
			bool flag = true;
			while (true)
			{
				polyNode = polyNode.m_Parent;
				if (polyNode == null)
				{
					break;
				}
				flag = !flag;
			}
			return flag;
		}

		internal void AddChild(PolyNode Child)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> childs = m_Childs;
			int count = childs.Count;
			childs.Add(Child);
			Child.m_Parent = this;
			Child.m_Index = count;
		}

		public PolyNode GetNext()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> childs = m_Childs;
			if (childs.Count >= 1)
			{
				return childs[0];
			}
			return GetNextSiblingUp();
		}

		internal PolyNode GetNextSiblingUp()
		{
			PolyNode polyNode = this;
			while (true)
			{
				PolyNode parent = polyNode.m_Parent;
				if (parent == null)
				{
					break;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.PolyNode> childs = parent.m_Childs;
				int count = childs.Count;
				int index = polyNode.m_Index;
				if (index == count + -1)
				{
					polyNode = parent;
					continue;
				}
				return childs[index + 1];
			}
			return null;
		}
	}
}
