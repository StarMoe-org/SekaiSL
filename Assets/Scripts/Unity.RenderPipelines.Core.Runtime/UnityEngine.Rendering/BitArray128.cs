using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{this.GetType().Name} {humanizedData}")]
	public struct BitArray128 : IBitArray
	{
		[global::UnityEngine.SerializeField]
		private ulong data1;

		[global::UnityEngine.SerializeField]
		private ulong data2;

		public uint capacity => 128u;

		public bool allFalse
		{
			get
			{
				if (data1 != 0L)
				{
					return false;
				}
				return data2 == 0L;
			}
		}

		public bool allTrue
		{
			get
			{
				if (data1 + 1L != 0L)
				{
					return false;
				}
				return data2 + 1L == 0L;
			}
		}

		public string humanizedData => global::System.Text.RegularExpressions.Regex.Replace(string.Format("{0, " + 64u + "}", global::System.Convert.ToString((long)data2, 2)).Replace(' ', '0'), ".{8}", "$0.") + global::System.Text.RegularExpressions.Regex.Replace(string.Format("{0, " + 64u + "}", global::System.Convert.ToString((long)data1, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');

		public bool this[uint index]
		{
			get
			{
				return ((((index > 63) ? data2 : data1) >> (int)((index <= 63) ? index : (index & 0x3F))) & 1L) != 0L;
			}
			set
			{
				if (index > 63)
				{
					ulong num = data2;
					data2 = ((!value) ? (num & (ulong)(~(1L << (int)index))) : (num | (ulong)(1L << (int)index)));
				}
				else
				{
					ulong num2 = data1;
					data1 = ((!value) ? (num2 & (ulong)(~(1L << (int)index))) : (num2 | (ulong)(1L << (int)index)));
				}
			}
		}

		public BitArray128(ulong initValue1, ulong initValue2)
		{
			this.data1 = initValue1;
			this.data2 = initValue2;
		}

		public BitArray128(global::System.Collections.Generic.IEnumerable<uint> bitIndexTrue)
		{
			this = default;
			if (bitIndexTrue == null)
			{
				return;
			}
			int num = bitIndexTrue.Count();
			if (num + -1 < 0)
			{
				return;
			}
			int num2 = num + -1;
			while (true)
			{
				uint num3 = bitIndexTrue.ElementAt(num2);
				if (num3 < 64)
				{
					data1 |= (ulong)(1L << (int)num3);
				}
				else if (num3 <= 127)
				{
					data2 |= (ulong)(1L << (int)num3 + -64);
				}
				if (num2 + -1 < 0)
				{
					break;
				}
				num2 += -1;
			}
		}

		public static BitArray128 operator ~(BitArray128 a)
		{
			return new BitArray128
			{
				data1 = ~a.data1,
				data2 = ~a.data2
			};
		}

		public static BitArray128 operator |(BitArray128 a, BitArray128 b)
		{
			return new BitArray128
			{
				data1 = (b.data1 | a.data1),
				data2 = (b.data2 | a.data2)
			};
		}

		public static BitArray128 operator &(BitArray128 a, BitArray128 b)
		{
			return new BitArray128
			{
				data1 = (b.data1 & a.data1),
				data2 = (b.data2 & a.data2)
			};
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray128 reference = (BitArray128)other;
			ulong num = data1;
			ulong num2 = data2;
			ulong num3 = reference.data1;
			ulong num4 = reference.data2;
			return new BitArray128
			{
				data1 = (num3 & num),
				data2 = (num4 & num2)
			};
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray128 reference = (BitArray128)other;
			ulong num = data1;
			ulong num2 = data2;
			ulong num3 = reference.data1;
			ulong num4 = reference.data2;
			return new BitArray128
			{
				data1 = (num3 | num),
				data2 = (num4 | num2)
			};
		}

		public IBitArray BitNot()
		{
			BitArray128 bitArray = this;
			return new BitArray128
			{
				data1 = ~bitArray.data1,
				data2 = ~bitArray.data2
			};
		}

		public static bool operator ==(BitArray128 a, BitArray128 b)
		{
			return a.data1 == b.data1 && a.data2 == b.data2;
		}

		public static bool operator !=(BitArray128 a, BitArray128 b)
		{
			return (a.data1 != b.data1) | (a.data2 != b.data2);
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				if (!(obj is BitArray128))
				{
					return false;
				}
				if (!this.data1.Equals(((BitArray128)obj).data1))
				{
					return false;
				}
				ulong obj2 = ((BitArray128)obj).data2;
				return data2.Equals(obj2);
			}
			return false;
		}

		public override int GetHashCode()
		{
			int hashCode = this.data1.GetHashCode();
			return data2.GetHashCode() + hashCode * -1521134295 + 808587169;
		}
	}
}
