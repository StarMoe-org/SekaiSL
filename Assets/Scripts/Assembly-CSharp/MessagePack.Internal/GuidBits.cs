using System;
using System.Runtime.InteropServices;

namespace MessagePack.Internal
{
	[StructLayout((LayoutKind)2)]
	internal struct GuidBits
	{
		[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
		public readonly global::System.Guid Value;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(0)]
		public readonly byte Byte0;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(1)]
		public readonly byte Byte1;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(2)]
		public readonly byte Byte2;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(3)]
		public readonly byte Byte3;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(4)]
		public readonly byte Byte4;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(5)]
		public readonly byte Byte5;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(6)]
		public readonly byte Byte6;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(7)]
		public readonly byte Byte7;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(8)]
		public readonly byte Byte8;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(9)]
		public readonly byte Byte9;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(10)]
		public readonly byte Byte10;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(11)]
		public readonly byte Byte11;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(12)]
		public readonly byte Byte12;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(13)]
		public readonly byte Byte13;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(14)]
		public readonly byte Byte14;

		[global::System.Runtime.InteropServices.FieldOffsetAttribute(15)]
		public readonly byte Byte15;

		private static byte[] byteToHexStringHigh = new byte[256]
		{
			48, 48, 48, 48, 48, 48, 48, 48, 48, 48,
			48, 48, 48, 48, 48, 48, 49, 49, 49, 49,
			49, 49, 49, 49, 49, 49, 49, 49, 49, 49,
			49, 49, 50, 50, 50, 50, 50, 50, 50, 50,
			50, 50, 50, 50, 50, 50, 50, 50, 51, 51,
			51, 51, 51, 51, 51, 51, 51, 51, 51, 51,
			51, 51, 51, 51, 52, 52, 52, 52, 52, 52,
			52, 52, 52, 52, 52, 52, 52, 52, 52, 52,
			53, 53, 53, 53, 53, 53, 53, 53, 53, 53,
			53, 53, 53, 53, 53, 53, 54, 54, 54, 54,
			54, 54, 54, 54, 54, 54, 54, 54, 54, 54,
			54, 54, 55, 55, 55, 55, 55, 55, 55, 55,
			55, 55, 55, 55, 55, 55, 55, 55, 56, 56,
			56, 56, 56, 56, 56, 56, 56, 56, 56, 56,
			56, 56, 56, 56, 57, 57, 57, 57, 57, 57,
			57, 57, 57, 57, 57, 57, 57, 57, 57, 57,
			97, 97, 97, 97, 97, 97, 97, 97, 97, 97,
			97, 97, 97, 97, 97, 97, 98, 98, 98, 98,
			98, 98, 98, 98, 98, 98, 98, 98, 98, 98,
			98, 98, 99, 99, 99, 99, 99, 99, 99, 99,
			99, 99, 99, 99, 99, 99, 99, 99, 100, 100,
			100, 100, 100, 100, 100, 100, 100, 100, 100, 100,
			100, 100, 100, 100, 101, 101, 101, 101, 101, 101,
			101, 101, 101, 101, 101, 101, 101, 101, 101, 101,
			102, 102, 102, 102, 102, 102, 102, 102, 102, 102,
			102, 102, 102, 102, 102, 102
		};

		private static byte[] byteToHexStringLow = new byte[256]
		{
			48, 49, 50, 51, 52, 53, 54, 55, 56, 57,
			97, 98, 99, 100, 101, 102, 48, 49, 50, 51,
			52, 53, 54, 55, 56, 57, 97, 98, 99, 100,
			101, 102, 48, 49, 50, 51, 52, 53, 54, 55,
			56, 57, 97, 98, 99, 100, 101, 102, 48, 49,
			50, 51, 52, 53, 54, 55, 56, 57, 97, 98,
			99, 100, 101, 102, 48, 49, 50, 51, 52, 53,
			54, 55, 56, 57, 97, 98, 99, 100, 101, 102,
			48, 49, 50, 51, 52, 53, 54, 55, 56, 57,
			97, 98, 99, 100, 101, 102, 48, 49, 50, 51,
			52, 53, 54, 55, 56, 57, 97, 98, 99, 100,
			101, 102, 48, 49, 50, 51, 52, 53, 54, 55,
			56, 57, 97, 98, 99, 100, 101, 102, 48, 49,
			50, 51, 52, 53, 54, 55, 56, 57, 97, 98,
			99, 100, 101, 102, 48, 49, 50, 51, 52, 53,
			54, 55, 56, 57, 97, 98, 99, 100, 101, 102,
			48, 49, 50, 51, 52, 53, 54, 55, 56, 57,
			97, 98, 99, 100, 101, 102, 48, 49, 50, 51,
			52, 53, 54, 55, 56, 57, 97, 98, 99, 100,
			101, 102, 48, 49, 50, 51, 52, 53, 54, 55,
			56, 57, 97, 98, 99, 100, 101, 102, 48, 49,
			50, 51, 52, 53, 54, 55, 56, 57, 97, 98,
			99, 100, 101, 102, 48, 49, 50, 51, 52, 53,
			54, 55, 56, 57, 97, 98, 99, 100, 101, 102,
			48, 49, 50, 51, 52, 53, 54, 55, 56, 57,
			97, 98, 99, 100, 101, 102
		};

		public GuidBits(ref global::System.Guid value)
		{
			this = default;
			Value = value;
		}

		public GuidBits(global::System.ArraySegment<byte> utf8string)
		{
			this = default;
			int highOffset;
			if (utf8string.Count == 32)
			{
				Byte0 = Parse(utf8string.Array, utf8string.Offset + 6);
				Byte1 = Parse(utf8string.Array, utf8string.Offset + 4);
				Byte2 = Parse(utf8string.Array, utf8string.Offset + 2);
				Byte3 = Parse(utf8string.Array, utf8string.Offset);
				Byte4 = Parse(utf8string.Array, utf8string.Offset + 10);
				Byte5 = Parse(utf8string.Array, utf8string.Offset + 8);
				Byte6 = Parse(utf8string.Array, utf8string.Offset + 14);
				Byte7 = Parse(utf8string.Array, utf8string.Offset + 12);
				Byte8 = Parse(utf8string.Array, utf8string.Offset + 16);
				Byte9 = Parse(utf8string.Array, utf8string.Offset + 18);
				Byte10 = Parse(utf8string.Array, utf8string.Offset + 20);
				Byte11 = Parse(utf8string.Array, utf8string.Offset + 22);
				Byte12 = Parse(utf8string.Array, utf8string.Offset + 24);
				Byte13 = Parse(utf8string.Array, utf8string.Offset + 26);
				Byte14 = Parse(utf8string.Array, utf8string.Offset + 28);
				highOffset = utf8string.Offset + 30;
			}
			else
			{
				if (utf8string.Count != 36)
				{
					throw new global::System.ArgumentException("Invalid Guid Pattern.");
				}
				Byte0 = Parse(utf8string.Array, utf8string.Offset + 6);
				Byte1 = Parse(utf8string.Array, utf8string.Offset + 4);
				Byte2 = Parse(utf8string.Array, utf8string.Offset + 2);
				Byte3 = Parse(utf8string.Array, utf8string.Offset);
				if (utf8string.Array[utf8string.Offset + 8] != 45)
				{
					throw new global::System.ArgumentException("Invalid Guid Pattern.");
				}
				Byte4 = Parse(utf8string.Array, utf8string.Offset + 11);
				Byte5 = Parse(utf8string.Array, utf8string.Offset + 9);
				if (utf8string.Array[utf8string.Offset + 13] != 45)
				{
					throw new global::System.ArgumentException("Invalid Guid Pattern.");
				}
				Byte6 = Parse(utf8string.Array, utf8string.Offset + 16);
				Byte7 = Parse(utf8string.Array, utf8string.Offset + 14);
				if (utf8string.Array[utf8string.Offset + 18] != 45)
				{
					throw new global::System.ArgumentException("Invalid Guid Pattern.");
				}
				Byte8 = Parse(utf8string.Array, utf8string.Offset + 19);
				Byte9 = Parse(utf8string.Array, utf8string.Offset + 21);
				if (utf8string.Array[utf8string.Offset + 23] != 45)
				{
					throw new global::System.ArgumentException("Invalid Guid Pattern.");
				}
				Byte10 = Parse(utf8string.Array, utf8string.Offset + 24);
				Byte11 = Parse(utf8string.Array, utf8string.Offset + 26);
				Byte12 = Parse(utf8string.Array, utf8string.Offset + 28);
				Byte13 = Parse(utf8string.Array, utf8string.Offset + 30);
				Byte14 = Parse(utf8string.Array, utf8string.Offset + 32);
				highOffset = utf8string.Offset + 34;
			}
			Byte15 = Parse(utf8string.Array, highOffset);
		}

		private static byte Parse(byte[] bytes, int highOffset)
		{
			byte b = SwitchParse(bytes[highOffset]);
			return (byte)(SwitchParse(bytes[highOffset + 1]) + (byte)((byte)(b & (byte)0xF) << (4 & 7)));
		}

		private static byte SwitchParse(byte b)
		{
			if ((uint)(b + -48) > 54u)
			{
				throw new global::System.ArgumentException("Invalid Guid Pattern.");
			}
			byte b2;
			if (((1L << b + -48) & 0x3FFL) == 0L)
			{
				if ((((ulong)(1L << b + -48) >> 17) & 0x3FL) << 17 == 0L)
				{
					if ((((ulong)(1L << b + -48) >> 49) & 0x3FL) << 49 == 0L)
					{
						throw new global::System.ArgumentException("Invalid Guid Pattern.");
					}
					b2 = 169;
				}
				else
				{
					b2 = 201;
				}
			}
			else
			{
				b2 = 208;
			}
			return (byte)(b2 + b);
		}

		public void Write(byte[] buffer, int offset)
		{
			byte[] array = byteToHexStringHigh;
			byte @byte = Byte0;
			if ((uint)@byte >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (buffer == null)
			{
				throw new global::System.NullReferenceException();
			}
			buffer[offset + 6] = array[@byte];
			byte[] array2 = byteToHexStringLow;
			byte byte2 = Byte0;
			if ((uint)byte2 >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 7) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 7] = array2[byte2];
			byte[] array3 = byteToHexStringHigh;
			byte byte3 = Byte1;
			if ((uint)byte3 >= (uint)array3.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 4) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 4] = array3[byte3];
			byte[] array4 = byteToHexStringLow;
			byte byte4 = Byte1;
			if ((uint)byte4 >= (uint)array4.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 5) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 5] = array4[byte4];
			byte[] array5 = byteToHexStringHigh;
			byte byte5 = Byte2;
			if ((uint)byte5 >= (uint)array5.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 2) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 2] = array5[byte5];
			byte[] array6 = byteToHexStringLow;
			byte byte6 = Byte2;
			if ((uint)byte6 >= (uint)array6.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 3) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 3] = array6[byte6];
			byte[] array7 = byteToHexStringHigh;
			byte byte7 = Byte3;
			if ((uint)byte7 >= (uint)array7.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)offset >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset] = array7[byte7];
			byte[] array8 = byteToHexStringLow;
			byte byte8 = Byte3;
			if ((uint)byte8 >= (uint)array8.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 1) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 1] = array8[byte8];
			buffer[offset + 8] = 45;
			byte[] array9 = byteToHexStringHigh;
			byte byte9 = Byte4;
			if ((uint)byte9 >= (uint)array9.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 11) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 11] = array9[byte9];
			byte[] array10 = byteToHexStringLow;
			byte byte10 = Byte4;
			if ((uint)byte10 >= (uint)array10.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 12) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 12] = array10[byte10];
			byte[] array11 = byteToHexStringHigh;
			byte byte11 = Byte5;
			if ((uint)byte11 >= (uint)array11.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 9) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 9] = array11[byte11];
			byte[] array12 = byteToHexStringLow;
			byte byte12 = Byte5;
			if ((uint)byte12 >= (uint)array12.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 10) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 10] = array12[byte12];
			buffer[offset + 13] = 45;
			byte[] array13 = byteToHexStringHigh;
			byte byte13 = Byte6;
			if ((uint)byte13 >= (uint)array13.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 16) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 16] = array13[byte13];
			byte[] array14 = byteToHexStringLow;
			byte byte14 = Byte6;
			if ((uint)byte14 >= (uint)array14.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 17) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 17] = array14[byte14];
			byte[] array15 = byteToHexStringHigh;
			byte byte15 = Byte7;
			if ((uint)byte15 >= (uint)array15.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 14) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 14] = array15[byte15];
			byte[] array16 = byteToHexStringLow;
			byte byte16 = Byte7;
			if ((uint)byte16 >= (uint)array16.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 15) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 15] = array16[byte16];
			buffer[offset + 18] = 45;
			byte[] array17 = byteToHexStringHigh;
			byte byte17 = Byte8;
			if ((uint)byte17 >= (uint)array17.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 19) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 19] = array17[byte17];
			byte[] array18 = byteToHexStringLow;
			byte byte18 = Byte8;
			if ((uint)byte18 >= (uint)array18.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 20) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 20] = array18[byte18];
			byte[] array19 = byteToHexStringHigh;
			byte byte19 = Byte9;
			if ((uint)byte19 >= (uint)array19.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 21) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 21] = array19[byte19];
			byte[] array20 = byteToHexStringLow;
			byte byte20 = Byte9;
			if ((uint)byte20 >= (uint)array20.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 22) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 22] = array20[byte20];
			buffer[offset + 23] = 45;
			byte[] array21 = byteToHexStringHigh;
			byte byte21 = Byte10;
			if ((uint)byte21 >= (uint)array21.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 24) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 24] = array21[byte21];
			byte[] array22 = byteToHexStringLow;
			byte byte22 = Byte10;
			if ((uint)byte22 >= (uint)array22.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 25) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 25] = array22[byte22];
			byte[] array23 = byteToHexStringHigh;
			byte byte23 = Byte11;
			if ((uint)byte23 >= (uint)array23.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 26) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 26] = array23[byte23];
			byte[] array24 = byteToHexStringLow;
			byte byte24 = Byte11;
			if ((uint)byte24 >= (uint)array24.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 27) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 27] = array24[byte24];
			byte[] array25 = byteToHexStringHigh;
			byte byte25 = Byte12;
			if ((uint)byte25 >= (uint)array25.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 28) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 28] = array25[byte25];
			byte[] array26 = byteToHexStringLow;
			byte byte26 = Byte12;
			if ((uint)byte26 >= (uint)array26.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 29) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 29] = array26[byte26];
			byte[] array27 = byteToHexStringHigh;
			byte byte27 = Byte13;
			if ((uint)byte27 >= (uint)array27.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 30) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 30] = array27[byte27];
			byte[] array28 = byteToHexStringLow;
			byte byte28 = Byte13;
			if ((uint)byte28 >= (uint)array28.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 31) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 31] = array28[byte28];
			byte[] array29 = byteToHexStringHigh;
			byte byte29 = Byte14;
			if ((uint)byte29 >= (uint)array29.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 32) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 32] = array29[byte29];
			byte[] array30 = byteToHexStringLow;
			byte byte30 = Byte14;
			if ((uint)byte30 >= (uint)array30.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 33) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 33] = array30[byte30];
			byte[] array31 = byteToHexStringHigh;
			byte byte31 = Byte15;
			if ((uint)byte31 >= (uint)array31.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 34) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 34] = array31[byte31];
			byte[] array32 = byteToHexStringLow;
			byte byte32 = Byte15;
			if ((uint)byte32 >= (uint)array32.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 35) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 35] = array32[byte32];
		}
	}
}
