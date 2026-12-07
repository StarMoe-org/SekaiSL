namespace UnityEngine.Rendering
{
	public class SphericalHarmonicsL2Utils
	{
		public static void GetL1(SphericalHarmonicsL2 sh, out global::UnityEngine.Vector3 L1_R, out global::UnityEngine.Vector3 L1_G, out global::UnityEngine.Vector3 L1_B)
		{
			SphericalHarmonicsL2 sphericalHarmonicsL = sh;
			float x = sphericalHarmonicsL[0, 1];
			float y = sphericalHarmonicsL[0, 2];
			float z = sphericalHarmonicsL[0, 3];
			L1_R = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			float x2 = sphericalHarmonicsL[1, 1];
			float y2 = sphericalHarmonicsL[1, 2];
			float z2 = sphericalHarmonicsL[1, 3];
			L1_G = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
			float x3 = sphericalHarmonicsL[2, 1];
			float y3 = sphericalHarmonicsL[2, 2];
			float z3 = sphericalHarmonicsL[2, 3];
			L1_B = new global::UnityEngine.Vector3
			{
				x = x3,
				y = y3,
				z = z3
			};
		}

		public static void GetL2(SphericalHarmonicsL2 sh, out global::UnityEngine.Vector3 L2_0, out global::UnityEngine.Vector3 L2_1, out global::UnityEngine.Vector3 L2_2, out global::UnityEngine.Vector3 L2_3, out global::UnityEngine.Vector3 L2_4)
		{
			SphericalHarmonicsL2 sphericalHarmonicsL = sh;
			float x = sphericalHarmonicsL[0, 4];
			float y = sphericalHarmonicsL[1, 4];
			float z = sphericalHarmonicsL[2, 4];
			L2_0 = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			float x2 = sphericalHarmonicsL[0, 5];
			float y2 = sphericalHarmonicsL[1, 5];
			float z2 = sphericalHarmonicsL[2, 5];
			L2_1 = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
			float x3 = sphericalHarmonicsL[0, 6];
			float y3 = sphericalHarmonicsL[1, 6];
			float z3 = sphericalHarmonicsL[2, 6];
			L2_2 = new global::UnityEngine.Vector3
			{
				x = x3,
				y = y3,
				z = z3
			};
			float x4 = sphericalHarmonicsL[0, 7];
			float y4 = sphericalHarmonicsL[1, 7];
			float z4 = sphericalHarmonicsL[2, 7];
			L2_3 = new global::UnityEngine.Vector3
			{
				x = x4,
				y = y4,
				z = z4
			};
			float x5 = sphericalHarmonicsL[0, 8];
			float y5 = sphericalHarmonicsL[1, 8];
			float z5 = sphericalHarmonicsL[2, 8];
			L2_4 = new global::UnityEngine.Vector3
			{
				x = x5,
				y = y5,
				z = z5
			};
		}

		public static void SetL0(ref SphericalHarmonicsL2 sh, global::UnityEngine.Vector3 L0)
		{
			sh[0, 0] = L0.x;
			sh[1, 0] = L0.y;
			sh[2, 0] = L0.z;
		}

		public static void SetL1R(ref SphericalHarmonicsL2 sh, global::UnityEngine.Vector3 L1_R)
		{
			sh[0, 1] = L1_R.x;
			sh[0, 2] = L1_R.y;
			sh[0, 3] = L1_R.z;
		}

		public static void SetL1G(ref SphericalHarmonicsL2 sh, global::UnityEngine.Vector3 L1_G)
		{
			sh[1, 1] = L1_G.x;
			sh[1, 2] = L1_G.y;
			sh[1, 3] = L1_G.z;
		}

		public static void SetL1B(ref SphericalHarmonicsL2 sh, global::UnityEngine.Vector3 L1_B)
		{
			sh[2, 1] = L1_B.x;
			sh[2, 2] = L1_B.y;
			sh[2, 3] = L1_B.z;
		}

		public static void SetL1(ref SphericalHarmonicsL2 sh, global::UnityEngine.Vector3 L1_R, global::UnityEngine.Vector3 L1_G, global::UnityEngine.Vector3 L1_B)
		{
			SetL1R(ref sh, L1_R);
			SetL1G(ref sh, L1_G);
			SetL1B(ref sh, L1_B);
		}

		public static void SetCoefficient(ref SphericalHarmonicsL2 sh, int index, global::UnityEngine.Vector3 coefficient)
		{
			sh[0, index] = coefficient.x;
			sh[1, index] = coefficient.y;
			sh[2, index] = coefficient.z;
		}

		public static global::UnityEngine.Vector3 GetCoefficient(SphericalHarmonicsL2 sh, int index)
		{
			SphericalHarmonicsL2 sphericalHarmonicsL = sh;
			float x = sphericalHarmonicsL[0, index];
			float y = sphericalHarmonicsL[1, index];
			float z = sphericalHarmonicsL[2, index];
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}
	}
}
