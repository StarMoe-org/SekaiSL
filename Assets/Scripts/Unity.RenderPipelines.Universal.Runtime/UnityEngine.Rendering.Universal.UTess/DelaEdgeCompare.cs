using System.Collections.Generic;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct DelaEdgeCompare : global::System.Collections.Generic.IComparer<global::Unity.Mathematics.int4>
	{
		public int Compare(global::Unity.Mathematics.int4 a, global::Unity.Mathematics.int4 b)
		{
			if (a.x != b.x)
			{
				return a.x - b.x;
			}
			if (a.y != b.y)
			{
				return a.y - b.y;
			}
			if (a.z != b.z)
			{
				return a.z - b.z;
			}
			return a.w - b.w;
		}
	}
}
