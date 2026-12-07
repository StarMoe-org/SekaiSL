using System.Collections.Generic;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct TessJunctionCompare : global::System.Collections.Generic.IComparer<global::Unity.Mathematics.int2>
	{
		public int Compare(global::Unity.Mathematics.int2 a, global::Unity.Mathematics.int2 b)
		{
			return (a.x != b.x) ? (a.x - b.x) : (a.y - b.y);
		}
	}
}
