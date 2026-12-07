using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public struct SphericalHarmonicsL1
	{
		public global::UnityEngine.Vector4 shAr;

		public global::UnityEngine.Vector4 shAg;

		public global::UnityEngine.Vector4 shAb;

		public static readonly SphericalHarmonicsL1 zero;

		public static SphericalHarmonicsL1 operator +(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			return new SphericalHarmonicsL1
			{
				shAr = 
				{
					x = lhs.shAr.x + rhs.shAr.x,
					y = lhs.shAr.y + rhs.shAr.y,
					z = lhs.shAr.z + rhs.shAr.z,
					w = lhs.shAr.w + rhs.shAr.w
				},
				shAg = 
				{
					x = lhs.shAg.x + rhs.shAg.x,
					y = lhs.shAg.y + rhs.shAg.y,
					z = lhs.shAg.z + rhs.shAg.z,
					w = lhs.shAg.w + rhs.shAg.w
				},
				shAb = 
				{
					x = lhs.shAb.x + rhs.shAb.x,
					y = lhs.shAb.y + rhs.shAb.y,
					z = lhs.shAb.z + rhs.shAb.z,
					w = lhs.shAb.w + rhs.shAb.w
				}
			};
		}

		public static SphericalHarmonicsL1 operator -(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			return new SphericalHarmonicsL1
			{
				shAr = 
				{
					x = lhs.shAr.x - rhs.shAr.x,
					y = lhs.shAr.y - rhs.shAr.y,
					z = lhs.shAr.z - rhs.shAr.z,
					w = lhs.shAr.w - rhs.shAr.w
				},
				shAg = 
				{
					x = lhs.shAg.x - rhs.shAg.x,
					y = lhs.shAg.y - rhs.shAg.y,
					z = lhs.shAg.z - rhs.shAg.z,
					w = lhs.shAg.w - rhs.shAg.w
				},
				shAb = 
				{
					x = lhs.shAb.x - rhs.shAb.x,
					y = lhs.shAb.y - rhs.shAb.y,
					z = lhs.shAb.z - rhs.shAb.z,
					w = lhs.shAb.w - rhs.shAb.w
				}
			};
		}

		public static SphericalHarmonicsL1 operator *(SphericalHarmonicsL1 lhs, float rhs)
		{
			return new SphericalHarmonicsL1
			{
				shAr = 
				{
					x = lhs.shAr.x * rhs,
					y = lhs.shAr.y * rhs,
					z = lhs.shAr.z * rhs,
					w = lhs.shAr.w * rhs
				},
				shAg = 
				{
					x = lhs.shAg.x * rhs,
					y = lhs.shAg.y * rhs,
					z = lhs.shAg.z * rhs,
					w = lhs.shAg.w * rhs
				},
				shAb = 
				{
					x = lhs.shAb.x * rhs,
					y = lhs.shAb.y * rhs,
					z = lhs.shAb.z * rhs,
					w = lhs.shAb.w * rhs
				}
			};
		}

		public static SphericalHarmonicsL1 operator /(SphericalHarmonicsL1 lhs, float rhs)
		{
			return new SphericalHarmonicsL1
			{
				shAr = 
				{
					x = lhs.shAr.x / rhs,
					y = lhs.shAr.y / rhs,
					z = lhs.shAr.z / rhs,
					w = lhs.shAr.w / rhs
				},
				shAg = 
				{
					x = lhs.shAg.x / rhs,
					y = lhs.shAg.y / rhs,
					z = lhs.shAg.z / rhs,
					w = lhs.shAg.w / rhs
				},
				shAb = 
				{
					x = lhs.shAb.x / rhs,
					y = lhs.shAb.y / rhs,
					z = lhs.shAb.z / rhs,
					w = lhs.shAb.w / rhs
				}
			};
		}

		public static bool operator ==(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			if ((lhs.shAr.w - rhs.shAr.w) * (lhs.shAr.w - rhs.shAr.w) + ((lhs.shAr.z - rhs.shAr.z) * (lhs.shAr.z - rhs.shAr.z) + ((lhs.shAr.x - rhs.shAr.x) * (lhs.shAr.x - rhs.shAr.x) + (lhs.shAr.y - rhs.shAr.y) * (lhs.shAr.y - rhs.shAr.y))) < 9.9999994E-11f && (lhs.shAg.w - rhs.shAg.w) * (lhs.shAg.w - rhs.shAg.w) + ((lhs.shAg.z - rhs.shAg.z) * (lhs.shAg.z - rhs.shAg.z) + ((lhs.shAg.x - rhs.shAg.x) * (lhs.shAg.x - rhs.shAg.x) + (lhs.shAg.y - rhs.shAg.y) * (lhs.shAg.y - rhs.shAg.y))) < 9.9999994E-11f)
			{
				return (lhs.shAb.w - rhs.shAb.w) * (lhs.shAb.w - rhs.shAb.w) + ((lhs.shAb.z - rhs.shAb.z) * (lhs.shAb.z - rhs.shAb.z) + ((lhs.shAb.x - rhs.shAb.x) * (lhs.shAb.x - rhs.shAb.x) + (lhs.shAb.y - rhs.shAb.y) * (lhs.shAb.y - rhs.shAb.y))) < 9.9999994E-11f;
			}
			return false;
		}

		public static bool operator !=(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs)
		{
			return !(lhs == rhs);
		}

		public override bool Equals(object other)
		{
			if (other != null && other is SphericalHarmonicsL1)
			{
				return this == (SphericalHarmonicsL1)other;
			}
			return false;
		}

		public override int GetHashCode()
		{
			int hashCode = this.shAr.x.GetHashCode();
			int hashCode2 = shAr.y.GetHashCode();
			int hashCode3 = shAr.z.GetHashCode();
			int hashCode4 = shAr.w.GetHashCode();
			int hashCode5 = shAg.x.GetHashCode();
			int hashCode6 = shAg.y.GetHashCode();
			int hashCode7 = shAg.z.GetHashCode();
			int hashCode8 = shAg.w.GetHashCode();
			return (shAb.x.GetHashCode() ^ ((shAb.y.GetHashCode() & 0x3FFFFFFF) << 2) ^ ((int)((uint)shAb.z.GetHashCode() >> 2 << 2) >> 2) ^ ((int)((uint)shAb.w.GetHashCode() >> 1 << 1) >> 1)) + ((hashCode5 ^ ((hashCode6 & 0x3FFFFFFF) << 2) ^ ((int)((uint)hashCode7 >> 2 << 2) >> 2) ^ ((int)((uint)hashCode8 >> 1 << 1) >> 1)) + (hashCode ^ ((hashCode2 & 0x3FFFFFFF) << 2) ^ ((int)((uint)hashCode3 >> 2 << 2) >> 2) ^ ((int)((uint)hashCode4 >> 1 << 1) >> 1)) * 23) * 23 + 206839;
		}

		static SphericalHarmonicsL1()
		{
			global::UnityEngine.Vector4 vector = global::UnityEngine.Vector4.zero;
			zero = new SphericalHarmonicsL1
			{
				shAr = vector,
				shAg = vector,
				shAb = vector
			};
		}
	}
}
