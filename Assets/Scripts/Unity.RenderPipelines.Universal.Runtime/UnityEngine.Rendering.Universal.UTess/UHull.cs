using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct UHull
	{
		public global::Unity.Mathematics.float2 a;

		public global::Unity.Mathematics.float2 b;

		public int idx;

		public ArraySlice<int> ilarray;

		public int ilcount;

		public ArraySlice<int> iuarray;

		public int iucount;
	}
}
