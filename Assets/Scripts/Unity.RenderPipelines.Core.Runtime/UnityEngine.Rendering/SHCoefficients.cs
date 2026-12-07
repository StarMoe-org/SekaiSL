using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public struct SHCoefficients : global::System.IEquatable<global::UnityEngine.Rendering.SHCoefficients>
	{
		public global::UnityEngine.Vector4 SHAr;

		public global::UnityEngine.Vector4 SHAg;

		public global::UnityEngine.Vector4 SHAb;

		public global::UnityEngine.Vector4 SHBr;

		public global::UnityEngine.Vector4 SHBg;

		public global::UnityEngine.Vector4 SHBb;

		public global::UnityEngine.Vector4 SHC;

		public global::UnityEngine.Vector4 ProbesOcclusion;

		public SHCoefficients(SphericalHarmonicsL2 sh)
		{
			SHAr = GetSHA(sh, 0);
			SHAg = GetSHA(sh, 1);
			SHAb = GetSHA(sh, 2);
			SHBr = GetSHB(sh, 0);
			SHBg = GetSHB(sh, 1);
			SHBb = GetSHB(sh, 2);
			SHC = GetSHC(sh);
			ProbesOcclusion = global::UnityEngine.Vector4.one;
		}

		public SHCoefficients(SphericalHarmonicsL2 sh, global::UnityEngine.Vector4 probesOcclusion)
			: this(sh)
		{
			ProbesOcclusion = probesOcclusion;
		}

		private static global::UnityEngine.Vector4 GetSHA(SphericalHarmonicsL2 sh, int i)
		{
			SphericalHarmonicsL2 sphericalHarmonicsL = sh;
			float x = sphericalHarmonicsL[i, 3];
			float y = sphericalHarmonicsL[i, 1];
			float z = sphericalHarmonicsL[i, 2];
			float num = sphericalHarmonicsL[i, 0];
			float num2 = sphericalHarmonicsL[i, 6];
			return new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = num - num2
			};
		}

		private static global::UnityEngine.Vector4 GetSHB(SphericalHarmonicsL2 sh, int i)
		{
			SphericalHarmonicsL2 sphericalHarmonicsL = sh;
			float x = sphericalHarmonicsL[i, 4];
			float y = sphericalHarmonicsL[i, 5];
			float num = sphericalHarmonicsL[i, 6];
			float w = sphericalHarmonicsL[i, 7];
			return new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = num * 3f,
				w = w
			};
		}

		private static global::UnityEngine.Vector4 GetSHC(SphericalHarmonicsL2 sh)
		{
			SphericalHarmonicsL2 sphericalHarmonicsL = sh;
			float x = sphericalHarmonicsL[0, 8];
			float y = sphericalHarmonicsL[1, 8];
			float z = sphericalHarmonicsL[2, 8];
			return new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = 1f
			};
		}

		public bool Equals(SHCoefficients other)
		{
			if (SHAr.x == other.SHAr.x && SHAr.y == other.SHAr.y && SHAr.z == other.SHAr.z && SHAr.w == other.SHAr.w && SHAg.x == other.SHAg.x && SHAg.y == other.SHAg.y && SHAg.z == other.SHAg.z && SHAg.w == other.SHAg.w && SHAb.x == other.SHAb.x && SHAb.y == other.SHAb.y && SHAb.z == other.SHAb.z && SHAb.w == other.SHAb.w && SHBr.x == other.SHBr.x && SHBr.y == other.SHBr.y && SHBr.z == other.SHBr.z && SHBr.w == other.SHBr.w && SHBg.x == other.SHBg.x && SHBg.y == other.SHBg.y && SHBg.z == other.SHBg.z && SHBg.w == other.SHBg.w && SHBb.x == other.SHBb.x && SHBb.y == other.SHBb.y && SHBb.z == other.SHBb.z && SHBb.w == other.SHBb.w && SHC.x == other.SHC.x && SHC.y == other.SHC.y && SHC.z == other.SHC.z && SHC.w == other.SHC.w && ProbesOcclusion.x == other.ProbesOcclusion.x && ProbesOcclusion.y == other.ProbesOcclusion.y && ProbesOcclusion.z == other.ProbesOcclusion.z)
			{
				return ProbesOcclusion.w == other.ProbesOcclusion.w;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is SHCoefficients)
			{
				return Equals((SHCoefficients)obj);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return global::System.HashCode.Combine(SHAr, SHAg, SHAb, SHBr, SHBg, SHBb, SHC, ProbesOcclusion);
		}

		public static bool operator ==(SHCoefficients left, SHCoefficients right)
		{
			return ((SHCoefficients)left).Equals(right);
		}

		public static bool operator !=(SHCoefficients left, SHCoefficients right)
		{
			return !((SHCoefficients)left).Equals(right);
		}
	}
}
