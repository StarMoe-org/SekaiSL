using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct UTriangle
	{
		public global::Unity.Mathematics.float2 va;

		public global::Unity.Mathematics.float2 vb;

		public global::Unity.Mathematics.float2 vc;

		public UCircle c;

		public float area;

		public global::Unity.Mathematics.int3 indices;
	}
}
