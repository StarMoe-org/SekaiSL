using System.Collections.Generic;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct TessCellCompare : global::System.Collections.Generic.IComparer<global::Unity.Mathematics.int3>
	{
		public int Compare(global::Unity.Mathematics.int3 a, global::Unity.Mathematics.int3 b)
		{
			if (a.x != b.x)
			{
				return a.x - b.x;
			}
			return (a.y != b.y) ? (a.y - b.y) : (a.z - b.z);
		}
	}
}
