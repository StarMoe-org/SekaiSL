using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{this.GetType().Name} {humanizedData}")]
	public struct BitArray32 : IBitArray
	{
		[global::UnityEngine.SerializeField]
		private uint data;

		public uint capacity => 32u;

		public bool allFalse
		{
			get
			{
				BitArray32 bitArray = this;
				return bitArray.data == 0;
			}
		}

		public bool allTrue
		{
			get
			{
				BitArray32 bitArray = this;
				return bitArray.data == uint.MaxValue;
			}
		}

		private string humanizedVersion
		{
			get
			{
				BitArray32 bitArray = this;
				return global::System.Convert.ToString(bitArray.data, 2);
			}
		}

		public string humanizedData
		{
			get
			{
				string format = "{0, " + 32u + "}";
				BitArray32 bitArray = this;
				return global::System.Text.RegularExpressions.Regex.Replace(string.Format(format, global::System.Convert.ToString(bitArray.data, 2)).Replace(' ', '0'), ".{8}", "$0.").TrimEnd('.');
			}
		}

		public bool this[uint index]
		{
			get
			{
				BitArray32 bitArray = this;
				return ((bitArray.data >> (int)index) & 1) != 0;
			}
			set
			{
				BitArray32 bitArray = this;
				this = new BitArray32
				{
					data = ((!value) ? (bitArray.data & (uint)(~(1 << (int)index))) : (bitArray.data | (uint)(1 << (int)index)))
				};
			}
		}

		public BitArray32(uint initValue)
		{
			data = initValue;
		}

		public BitArray32(global::System.Collections.Generic.IEnumerable<uint> bitIndexTrue)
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
				if (num3 <= 31)
				{
					BitArray32 bitArray = this;
					this = new BitArray32
					{
						data = (bitArray.data | (uint)(1 << (int)num3))
					};
				}
				if (num2 + -1 < 0)
				{
					break;
				}
				num2 += -1;
			}
		}

		public IBitArray BitAnd(IBitArray other)
		{
			if (other == null)
			{
				throw new global::System.NullReferenceException();
			}
			BitArray32 reference = (BitArray32)other;
			BitArray32 bitArray = this;
			BitArray32 bitArray2 = reference;
			return new BitArray32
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
			BitArray32 reference = (BitArray32)other;
			BitArray32 bitArray = this;
			BitArray32 bitArray2 = reference;
			return new BitArray32
			{
				data = (bitArray2.data | bitArray.data)
			};
		}

		public IBitArray BitNot()
		{
			BitArray32 bitArray = this;
			return new BitArray32
			{
				data = ~bitArray.data
			};
		}

		public static BitArray32 operator ~(BitArray32 a)
		{
			return new BitArray32
			{
				data = ~a.data
			};
		}

		public static BitArray32 operator |(BitArray32 a, BitArray32 b)
		{
			return new BitArray32
			{
				data = (b.data | a.data)
			};
		}

		public static BitArray32 operator &(BitArray32 a, BitArray32 b)
		{
			return new BitArray32
			{
				data = (a.data & b.data)
			};
		}

		public static bool operator ==(BitArray32 a, BitArray32 b)
		{
			return a.data == b.data;
		}

		public static bool operator !=(BitArray32 a, BitArray32 b)
		{
			return a.data != b.data;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is BitArray32)
			{
				BitArray32 bitArray = (BitArray32)obj;
				BitArray32 bitArray2 = this;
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
