using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{this.GetType().Name} {humanizedData}")]
	public struct BitArray8 : IBitArray
	{
		[global::UnityEngine.SerializeField]
		private byte data;

		public uint capacity => 8u;

		public bool allFalse
		{
			get
			{
				BitArray8 bitArray = this;
				return bitArray.data == 0;
			}
		}

		public bool allTrue
		{
			get
			{
				BitArray8 bitArray = this;
				return bitArray.data == byte.MaxValue;
			}
		}

		public string humanizedData
		{
			get
			{
				string format = "{0, " + 8u + "}";
				BitArray8 bitArray = this;
				return string.Format(format, global::System.Convert.ToString(bitArray.data, 2)).Replace(' ', '0');
			}
		}

		public bool this[uint index]
		{
			get
			{
				BitArray8 bitArray = this;
				return (((uint)bitArray.data >> (int)index) & 1) != 0;
			}
			set
			{
				BitArray8 bitArray = this;
				data = (byte)(((!value) ? (bitArray.data & ~(1 << (int)index)) : ((1 << (int)index) | bitArray.data)) & 0xFF);
			}
		}

		public BitArray8(byte initValue)
		{
			data = initValue;
		}

		public BitArray8(global::System.Collections.Generic.IEnumerable<uint> bitIndexTrue)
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
				if (num3 <= 7)
				{
					BitArray8 bitArray = this;
					this = new BitArray8
					{
						data = (byte)(bitArray.data | (byte)((1 << (int)num3) & 0xFF))
					};
				}
				if (num2 + -1 < 0)
				{
					break;
				}
				num2 += -1;
			}
		}

		public static BitArray8 operator ~(BitArray8 a)
		{
			return new BitArray8
			{
				data = (byte)(sbyte)(~a.data)
			};
		}

		public static BitArray8 operator |(BitArray8 a, BitArray8 b)
		{
			return new BitArray8
			{
				data = (byte)(b.data | a.data)
			};
		}

		public static BitArray8 operator &(BitArray8 a, BitArray8 b)
		{
			return new BitArray8
			{
				data = (byte)(a.data & b.data)
			};
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray8 reference = (BitArray8)other;
			BitArray8 bitArray = this;
			BitArray8 bitArray2 = reference;
			return new BitArray8
			{
				data = (byte)(bitArray2.data & bitArray.data)
			};
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray8 reference = (BitArray8)other;
			BitArray8 bitArray = this;
			BitArray8 bitArray2 = reference;
			return new BitArray8
			{
				data = (byte)(bitArray2.data | bitArray.data)
			};
		}

		public IBitArray BitNot()
		{
			BitArray8 bitArray = this;
			return new BitArray8
			{
				data = (byte)(sbyte)(~bitArray.data)
			};
		}

		public static bool operator ==(BitArray8 a, BitArray8 b)
		{
			return (ulong)(byte)(sbyte)(b.data ^ a.data) == 0;
		}

		public static bool operator !=(BitArray8 a, BitArray8 b)
		{
			return (ulong)(byte)(sbyte)(b.data ^ a.data) != 0;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is BitArray8)
			{
				BitArray8 bitArray = (BitArray8)obj;
				BitArray8 bitArray2 = this;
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
