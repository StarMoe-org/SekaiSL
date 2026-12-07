using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{this.GetType().Name} {humanizedData}")]
	public struct BitArray256 : IBitArray
	{
		[global::UnityEngine.SerializeField]
		private ulong data1;

		[global::UnityEngine.SerializeField]
		private ulong data2;

		[global::UnityEngine.SerializeField]
		private ulong data3;

		[global::UnityEngine.SerializeField]
		private ulong data4;

		public uint capacity => 256u;

		public bool allFalse
		{
			get
			{
				if (data1 == 0L)
				{
					if (data2 != 0L)
					{
						return false;
					}
					if (data3 != 0L)
					{
						return false;
					}
					return data4 == 0L;
				}
				return false;
			}
		}

		public bool allTrue
		{
			get
			{
				if (data1 + 1L == 0L)
				{
					if (data2 + 1L != 0L)
					{
						return false;
					}
					if (data3 + 1L != 0L)
					{
						return false;
					}
					return data4 + 1L == 0L;
				}
				return false;
			}
		}

		public string humanizedData => global::System.Text.RegularExpressions.Regex.Replace(string.Format("{0, " + 64u + "}", global::System.Convert.ToString((long)data4, 2)).Replace(' ', '0'), ".{8}", "$0.") + global::System.Text.RegularExpressions.Regex.Replace(string.Format("{0, " + 64u + "}", global::System.Convert.ToString((long)data3, 2)).Replace(' ', '0'), ".{8}", "$0.") + global::System.Text.RegularExpressions.Regex.Replace(string.Format("{0, " + 64u + "}", global::System.Convert.ToString((long)data2, 2)).Replace(' ', '0'), ".{8}", "$0.") + global::System.Text.RegularExpressions.Regex.Replace(string.Format("{0, " + 64u + "}", global::System.Convert.ToString((long)data1, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');

		public bool this[uint index]
		{
			get
			{
				ulong num;
				int num2;
				if (index >= 128)
				{
					if (index >= 192)
					{
						num = data4;
						num2 = (int)(index & 0x3F);
					}
					else
					{
						num = data3;
						num2 = (int)index + -128;
					}
				}
				else
				{
					num = ((index <= 63) ? data1 : data2);
					num2 = ((index <= 63) ? ((int)index) : ((int)index + -64));
				}
				return ((num >> num2) & 1L) != 0L;
			}
			set
			{
				BitArrayUtilities.Set256(index, ref System.Runtime.CompilerServices.Unsafe.As<BitArray256, ulong>(ref this), ref data2, ref data3, ref data4, value);
			}
		}

		public BitArray256(ulong initValue1, ulong initValue2, ulong initValue3, ulong initValue4)
		{
			this.data1 = initValue1;
			this.data2 = initValue2;
			this.data3 = initValue3;
			this.data4 = initValue4;
		}

		public BitArray256(global::System.Collections.Generic.IEnumerable<uint> bitIndexTrue)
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
				else if (num3 <= 191)
				{
					data3 |= (ulong)(1L << (int)num3 + -128);
				}
				else if (num3 <= 255)
				{
					data4 |= (ulong)(1L << (int)num3 + -192);
				}
				if (num2 + -1 < 0)
				{
					break;
				}
				num2 += -1;
			}
		}

		public static BitArray256 operator ~(BitArray256 a)
		{
			return new BitArray256
			{
				data1 = ~a.data1,
				data2 = ~a.data2,
				data3 = ~a.data3,
				data4 = ~a.data4
			};
		}

		public static BitArray256 operator |(BitArray256 a, BitArray256 b)
		{
			return new BitArray256
			{
				data1 = (b.data1 | a.data1),
				data2 = (b.data2 | a.data2),
				data3 = (b.data3 | a.data3),
				data4 = (b.data4 | a.data4)
			};
		}

		public static BitArray256 operator &(BitArray256 a, BitArray256 b)
		{
			return new BitArray256
			{
				data1 = (b.data1 & a.data1),
				data2 = (b.data2 & a.data2),
				data3 = (b.data3 & a.data3),
				data4 = (b.data4 & a.data4)
			};
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray256 reference = (BitArray256)other;
			ulong num = data1;
			ulong num2 = data2;
			ulong num3 = data3;
			ulong num4 = data4;
			ulong num5 = reference.data1;
			ulong num6 = reference.data2;
			ulong num7 = reference.data3;
			ulong num8 = reference.data4;
			return new BitArray256
			{
				data1 = (num5 & num),
				data2 = (num6 & num2),
				data3 = (num7 & num3),
				data4 = (num8 & num4)
			};
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray256 reference = (BitArray256)other;
			ulong num = data1;
			ulong num2 = data2;
			ulong num3 = data3;
			ulong num4 = data4;
			ulong num5 = reference.data1;
			ulong num6 = reference.data2;
			ulong num7 = reference.data3;
			ulong num8 = reference.data4;
			return new BitArray256
			{
				data1 = (num5 | num),
				data2 = (num6 | num2),
				data3 = (num7 | num3),
				data4 = (num8 | num4)
			};
		}

		public IBitArray BitNot()
		{
			ulong num = data1;
			ulong num2 = data2;
			ulong num3 = data3;
			ulong num4 = data4;
			return new BitArray256
			{
				data1 = ~num,
				data2 = ~num2,
				data3 = ~num3,
				data4 = ~num4
			};
		}

		public static bool operator ==(BitArray256 a, BitArray256 b)
		{
			if (a.data1 == b.data1 && a.data2 == b.data2 && a.data3 == b.data3)
			{
				return a.data4 == b.data4;
			}
			return false;
		}

		public static bool operator !=(BitArray256 a, BitArray256 b)
		{
			if (a.data1 == b.data1 && a.data2 == b.data2 && a.data3 == b.data3)
			{
				return a.data4 != b.data4;
			}
			return true;
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				if (!(obj is BitArray256))
				{
					return false;
				}
				if (!this.data1.Equals(((BitArray256)obj).data1))
				{
					return false;
				}
				ulong obj2 = ((BitArray256)obj).data2;
				if (!data2.Equals(obj2))
				{
					return false;
				}
				ulong obj3 = ((BitArray256)obj).data3;
				if (!data3.Equals(obj3))
				{
					return false;
				}
				ulong obj4 = ((BitArray256)obj).data4;
				return data4.Equals(obj4);
			}
			return false;
		}

		public override int GetHashCode()
		{
			int hashCode = this.data1.GetHashCode();
			int hashCode2 = data2.GetHashCode();
			int hashCode3 = data3.GetHashCode();
			return data4.GetHashCode() + ((hashCode2 + hashCode * -1521134295) * -1521134295 + 2043457062 + hashCode3) * -1521134295;
		}
	}
}
