using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	internal static class SpaceFillingCurves
	{
		private static uint Part1By1(uint x)
		{
			return ((x & 3) | (((x >> 2) & 3) << 4) | (((x >> 4) & 3) << 8) | (((x >> 6) & 3) << 12) | (((x >> 8) & 3) << 16) | (((x >> 10) & 3) << 20) | (((x >> 12) & 3) << 24) | (((x >> 14) & 3) << 28) | (((x & 3) << 1) | (((x >> 2) & 3) << 5) | (((x >> 4) & 3) << 9) | (((x >> 6) & 3) << 13) | (((x >> 8) & 3) << 17) | (((x >> 10) & 3) << 21) | (((x >> 12) & 3) << 25) | (((x >> 14) & 3) << 29))) & 0x55555555;
		}

		private static uint Compact1By1(uint x)
		{
			return (x & 1) | (((x >> 2) & 1) << 1) | (((x >> 4) & 1) << 2) | (((x >> 6) & 1) << 3) | (((x >> 8) & 1) << 4) | (((x >> 10) & 1) << 5) | (((x >> 12) & 1) << 6) | (((x >> 14) & 1) << 7) | (((x >> 16) & 1) << 8) | (((x >> 18) & 1) << 9) | (((x >> 20) & 1) << 10) | (((x >> 22) & 1) << 11) | (((x >> 24) & 1) << 12) | (((x >> 26) & 1) << 13) | (((x >> 28) & 1) << 14) | (((x >> 30) & 1) << 15);
		}

		public static uint EncodeMorton2D(global::Unity.Mathematics.uint2 coord)
		{
			return (uint)((int)(((coord.y & 3) << 2) | (((coord.y >> 2) & 3) << 6) | (((coord.y >> 4) & 3) << 10) | (((coord.y >> 6) & 3) << 14) | (((coord.y >> 8) & 3) << 18) | (((coord.y >> 10) & 3) << 22) | (((coord.y >> 12) & 3) << 26) | (((coord.y >> 14) & 3) << 30) | (((coord.y & 3) << 1) | (((coord.y >> 2) & 3) << 5) | (((coord.y >> 4) & 3) << 9) | (((coord.y >> 6) & 3) << 13) | (((coord.y >> 8) & 3) << 17) | (((coord.y >> 10) & 3) << 21) | (((coord.y >> 12) & 3) << 25) | (((coord.y >> 14) & 3) << 29))) & -1431655766) | (((coord.x & 3) | (((coord.x >> 2) & 3) << 4) | (((coord.x >> 4) & 3) << 8) | (((coord.x >> 6) & 3) << 12) | (((coord.x >> 8) & 3) << 16) | (((coord.x >> 10) & 3) << 20) | (((coord.x >> 12) & 3) << 24) | (((coord.x >> 14) & 3) << 28) | (((coord.x & 3) << 1) | (((coord.x >> 2) & 3) << 5) | (((coord.x >> 4) & 3) << 9) | (((coord.x >> 6) & 3) << 13) | (((coord.x >> 8) & 3) << 17) | (((coord.x >> 10) & 3) << 21) | (((coord.x >> 12) & 3) << 25) | (((coord.x >> 14) & 3) << 29))) & 0x55555555);
		}

		public static global::Unity.Mathematics.uint2 DecodeMorton2D(uint code)
		{
			return new global::Unity.Mathematics.uint2
			{
				x = ((code & 1) | (((code >> 2) & 1) << 1) | (((code >> 4) & 1) << 2) | (((code >> 6) & 1) << 3) | (((code >> 8) & 1) << 4) | (((code >> 10) & 1) << 5) | (((code >> 12) & 1) << 6) | (((code >> 14) & 1) << 7) | (((code >> 16) & 1) << 8) | (((code >> 18) & 1) << 9) | (((code >> 20) & 1) << 10) | (((code >> 22) & 1) << 11) | (((code >> 24) & 1) << 12) | (((code >> 26) & 1) << 13) | (((code >> 28) & 1) << 14) | (((code >> 30) & 1) << 15)),
				y = (((code >> 1) & 1) | (((code >> 3) & 1) << 1) | (((code >> 5) & 1) << 2) | (((code >> 7) & 1) << 3) | (((code >> 9) & 1) << 4) | (((code >> 11) & 1) << 5) | (((code >> 13) & 1) << 6) | (((code >> 15) & 1) << 7) | (((code >> 17) & 1) << 8) | (((code >> 19) & 1) << 9) | (((code >> 21) & 1) << 10) | (((code >> 23) & 1) << 11) | (((code >> 25) & 1) << 12) | (((code >> 27) & 1) << 13) | (((code >> 29) & 1) << 14) | (code >> 31 << 15))
			};
		}
	}
}
