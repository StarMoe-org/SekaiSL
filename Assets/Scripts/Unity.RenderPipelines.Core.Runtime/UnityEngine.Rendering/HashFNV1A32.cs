using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	internal ref struct HashFNV1A32
	{
		private const uint k_Prime = 16777619u;

		private const uint k_OffsetBasis = 2166136261u;

		private uint m_Hash;

		public int value
		{
			get
			{
				HashFNV1A32 hashFNV1A = this;
				return (int)hashFNV1A.m_Hash;
			}
		}

		public static HashFNV1A32 Create()
		{
			return new HashFNV1A32
			{
				m_Hash = 2166136261u
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(in int input)
		{
			HashFNV1A32 hashFNV1A = this;
			int num = input;
			this = new HashFNV1A32
			{
				m_Hash = (uint)((num ^ (int)hashFNV1A.m_Hash) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(in uint input)
		{
			HashFNV1A32 hashFNV1A = this;
			m_Hash = (input ^ hashFNV1A.m_Hash) * 16777619;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(in bool input)
		{
			bool flag = input;
			HashFNV1A32 hashFNV1A = this;
			this = new HashFNV1A32
			{
				m_Hash = (uint)(((int)hashFNV1A.m_Hash ^ ((flag ? 1 : 0) & 1)) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(in float input)
		{
			float num = input;
			HashFNV1A32 hashFNV1A = this;
			int hashCode = num.GetHashCode();
			this = new HashFNV1A32
			{
				m_Hash = (uint)((hashCode ^ (int)hashFNV1A.m_Hash) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(in double input)
		{
			double num = input;
			HashFNV1A32 hashFNV1A = this;
			this = new HashFNV1A32
			{
				m_Hash = (uint)(((int)hashFNV1A.m_Hash ^ ((int)((ulong)global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num)) >> 52) & 0x7FFL) << 52 != 0L) ? num : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num) >> 52) & 0x7FFL) << 52))) >> 32) ^ (int)(global::System.BitConverter.DoubleToInt64Bits(((((ulong)(0L - global::System.BitConverter.DoubleToInt64Bits(num)) >> 52) & 0x7FFL) << 52 != 0L) ? num : global::System.BitConverter.Int64BitsToDouble((long)((((ulong)global::System.BitConverter.DoubleToInt64Bits(num) >> 52) & 0x7FFL) << 52))) & 0xFFFFFFFFL))) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(in global::UnityEngine.Vector2 input)
		{
			global::UnityEngine.Vector2 vector = input;
			HashFNV1A32 hashFNV1A = this;
			int hashCode = ((float)vector.x).GetHashCode();
			int hashCode2 = ((float)vector.y).GetHashCode();
			this = new HashFNV1A32
			{
				m_Hash = (uint)((hashCode ^ (int)hashFNV1A.m_Hash ^ ((hashCode2 & 0x3FFFFFFF) << 2)) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(in global::UnityEngine.Vector3 input)
		{
			float z = input.z;
			float x = input.x;
			float y = input.y;
			HashFNV1A32 hashFNV1A = this;
			int hashCode = x.GetHashCode();
			int hashCode2 = y.GetHashCode();
			int hashCode3 = z.GetHashCode();
			this = new HashFNV1A32
			{
				m_Hash = (uint)((hashCode ^ (int)hashFNV1A.m_Hash ^ ((hashCode2 & 0x3FFFFFFF) << 2) ^ ((int)((uint)hashCode3 >> 2 << 2) >> 2)) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(in global::UnityEngine.Vector4 input)
		{
			global::UnityEngine.Vector4 vector = input;
			HashFNV1A32 hashFNV1A = this;
			int hashCode = ((float)vector.x).GetHashCode();
			int hashCode2 = ((float)vector.y).GetHashCode();
			int hashCode3 = ((float)vector.z).GetHashCode();
			int hashCode4 = ((float)vector.w).GetHashCode();
			this = new HashFNV1A32
			{
				m_Hash = (uint)((hashCode ^ (int)hashFNV1A.m_Hash ^ ((hashCode2 & 0x3FFFFFFF) << 2) ^ ((int)((uint)hashCode3 >> 2 << 2) >> 2) ^ ((int)((uint)hashCode4 >> 1 << 1) >> 1)) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append<T>(T input) where T : struct
		{
			HashFNV1A32 hashFNV1A = this;
			int hashCode = input.GetHashCode();
			this = new HashFNV1A32
			{
				m_Hash = (uint)((hashCode ^ (int)hashFNV1A.m_Hash) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Append(global::System.Delegate del)
		{
			HashFNV1A32 hashFNV1A = this;
			int hashCode = del.Method.GetHashCode();
			object target = del.Target;
			int num = ((target != null) ? global::System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(target) : 0);
			this = new HashFNV1A32
			{
				m_Hash = (uint)((hashCode ^ (int)hashFNV1A.m_Hash ^ num) * 16777619)
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		internal static int GetFuncHashCode(global::System.Delegate del)
		{
			int hashCode = del.Method.GetHashCode();
			object target = del.Target;
			return ((target != null) ? global::System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(target) : 0) ^ hashCode;
		}

		public override int GetHashCode()
		{
			HashFNV1A32 hashFNV1A = this;
			return (int)hashFNV1A.m_Hash;
		}
	}
}
