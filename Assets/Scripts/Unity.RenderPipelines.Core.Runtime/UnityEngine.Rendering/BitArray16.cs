using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{this.GetType().Name} {humanizedData}")]
	public struct BitArray16 : IBitArray
	{
		[global::UnityEngine.SerializeField]
		private ushort data;

		public uint capacity => 16u;

		public bool allFalse
		{
			get
			{
				BitArray16 bitArray = this;
				return bitArray.data == 0;
			}
		}

		public bool allTrue
		{
			get
			{
				BitArray16 bitArray = this;
				return (short)bitArray.data == -1;
			}
		}

		public string humanizedData
		{
			get
			{
				string format = "{0, " + 16u + "}";
				BitArray16 bitArray = this;
				return global::System.Text.RegularExpressions.Regex.Replace(string.Format(format, global::System.Convert.ToString(bitArray.data, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');
			}
		}

		public bool this[uint index]
		{
			get
			{
				BitArray16 bitArray = this;
				return (((uint)bitArray.data >> (int)index) & 1) != 0;
			}
			set
			{
				BitArray16 bitArray = this;
				data = (ushort)(((!value) ? (bitArray.data & ~(1 << (int)index)) : ((1 << (int)index) | bitArray.data)) & 0xFFFF);
			}
		}

		public BitArray16(ushort initValue)
		{
			data = initValue;
		}

		public BitArray16(global::System.Collections.Generic.IEnumerable<uint> bitIndexTrue)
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
				if (num3 <= 15)
				{
					BitArray16 bitArray = this;
					this = new BitArray16
					{
						data = (ushort)(bitArray.data | (ushort)((1 << (int)num3) & 0xFFFF))
					};
				}
				if (num2 + -1 < 0)
				{
					break;
				}
				num2 += -1;
			}
		}

		public static BitArray16 operator ~(BitArray16 a)
		{
			return new BitArray16
			{
				data = (ushort)(short)(~a.data)
			};
		}

		public static BitArray16 operator |(BitArray16 a, BitArray16 b)
		{
			return new BitArray16
			{
				data = (ushort)(b.data | a.data)
			};
		}

		public static BitArray16 operator &(BitArray16 a, BitArray16 b)
		{
			return new BitArray16
			{
				data = (ushort)(a.data & b.data)
			};
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray16 reference = (BitArray16)other;
			BitArray16 bitArray = this;
			BitArray16 bitArray2 = reference;
			return new BitArray16
			{
				data = (ushort)(bitArray2.data & bitArray.data)
			};
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray16 reference = (BitArray16)other;
			BitArray16 bitArray = this;
			BitArray16 bitArray2 = reference;
			return new BitArray16
			{
				data = (ushort)(bitArray2.data | bitArray.data)
			};
		}

		public IBitArray BitNot()
		{
			BitArray16 bitArray = this;
			return new BitArray16
			{
				data = (ushort)(short)(~bitArray.data)
			};
		}

		public static bool operator ==(BitArray16 a, BitArray16 b)
		{
			return (ulong)(ushort)(short)(b.data ^ a.data) == 0;
		}

		public static bool operator !=(BitArray16 a, BitArray16 b)
		{
			return (ulong)(ushort)(short)(b.data ^ a.data) != 0;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is BitArray16)
			{
				BitArray16 bitArray = (BitArray16)obj;
				BitArray16 bitArray2 = this;
				return bitArray.data == bitArray2.data;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return this.data.GetHashCode() + 1768953197;
		}
	}
}
