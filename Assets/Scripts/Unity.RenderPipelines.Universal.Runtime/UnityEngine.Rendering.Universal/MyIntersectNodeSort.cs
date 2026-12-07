using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class MyIntersectNodeSort : global::System.Collections.Generic.IComparer<global::UnityEngine.Rendering.Universal.IntersectNode>
	{
		public int Compare(IntersectNode node1, IntersectNode node2)
		{
			long y = node2.Pt.Y;
			long y2 = node1.Pt.Y;
			if (y - y2 > 0L)
			{
				return 1;
			}
			return (y - y2 != 0L) ? (-1) : 0;
		}
	}
}
