using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{this.GetType().Name} {humanizedData}")]
	public struct BitArray64 : IBitArray
	{
		[global::UnityEngine.SerializeField]
		private ulong data;

		public uint capacity => 64u;

		public bool allFalse
		{
			get
			{
				BitArray64 bitArray = this;
				return bitArray.data == 0L;
			}
		}

		public bool allTrue
		{
			get
			{
				BitArray64 bitArray = this;
				return bitArray.data + 1L == 0L;
			}
		}

		public string humanizedData
		{
			get
			{
				string format = "{0, " + 64u + "}";
				BitArray64 bitArray = this;
				return global::System.Text.RegularExpressions.Regex.Replace(string.Format(format, global::System.Convert.ToString((long)bitArray.data, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');
			}
		}

		public bool this[uint index]
		{
			get
			{
				BitArray64 bitArray = this;
				return ((bitArray.data >> (int)index) & 1L) != 0L;
			}
			set
			{
				BitArray64 bitArray = this;
				this = new BitArray64
				{
					data = ((!value) ? (bitArray.data & (ulong)(~(1L << (int)index))) : (bitArray.data | (ulong)(1L << (int)index)))
				};
			}
		}

		public BitArray64(ulong initValue)
		{
			data = initValue;
		}

		public BitArray64(global::System.Collections.Generic.IEnumerable<uint> bitIndexTrue)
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
				if (num3 <= 63)
				{
					BitArray64 bitArray = this;
					this = new BitArray64
					{
						data = (bitArray.data | (ulong)(1L << (int)num3))
					};
				}
				if (num2 + -1 < 0)
				{
					break;
				}
				num2 += -1;
			}
		}

		public static BitArray64 operator ~(BitArray64 a)
		{
			return new BitArray64
			{
				data = ~a.data
			};
		}

		public static BitArray64 operator |(BitArray64 a, BitArray64 b)
		{
			return new BitArray64
			{
				data = (b.data | a.data)
			};
		}

		public static BitArray64 operator &(BitArray64 a, BitArray64 b)
		{
			return new BitArray64
			{
				data = (b.data & a.data)
			};
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray64 reference = (BitArray64)other;
			BitArray64 bitArray = this;
			BitArray64 bitArray2 = reference;
			return new BitArray64
			{
				data = (bitArray2.data & bitArray.data)
			};
		}

		public IBitArray BitOr(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray64 reference = (BitArray64)other;
			BitArray64 bitArray = this;
			BitArray64 bitArray2 = reference;
			return new BitArray64
			{
				data = (bitArray2.data | bitArray.data)
			};
		}

		public IBitArray BitNot()
		{
			BitArray64 bitArray = this;
			return new BitArray64
			{
				data = ~bitArray.data
			};
		}

		public static bool operator ==(BitArray64 a, BitArray64 b)
		{
			return a.data == b.data;
		}

		public static bool operator !=(BitArray64 a, BitArray64 b)
		{
			return a.data != b.data;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is BitArray64)
			{
				BitArray64 bitArray = (BitArray64)obj;
				BitArray64 bitArray2 = this;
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
