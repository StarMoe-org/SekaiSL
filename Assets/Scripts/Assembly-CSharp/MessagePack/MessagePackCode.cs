using System;

namespace MessagePack
{
	public static class MessagePackCode
	{
		public const byte MinFixInt = 0;

		public const byte MaxFixInt = 127;

		public const byte MinFixMap = 128;

		public const byte MaxFixMap = 143;

		public const byte MinFixArray = 144;

		public const byte MaxFixArray = 159;

		public const byte MinFixStr = 160;

		public const byte MaxFixStr = 191;

		public const byte Nil = 192;

		public const byte NeverUsed = 193;

		public const byte False = 194;

		public const byte True = 195;

		public const byte Bin8 = 196;

		public const byte Bin16 = 197;

		public const byte Bin32 = 198;

		public const byte Ext8 = 199;

		public const byte Ext16 = 200;

		public const byte Ext32 = 201;

		public const byte Float32 = 202;

		public const byte Float64 = 203;

		public const byte UInt8 = 204;

		public const byte UInt16 = 205;

		public const byte UInt32 = 206;

		public const byte UInt64 = 207;

		public const byte Int8 = 208;

		public const byte Int16 = 209;

		public const byte Int32 = 210;

		public const byte Int64 = 211;

		public const byte FixExt1 = 212;

		public const byte FixExt2 = 213;

		public const byte FixExt4 = 214;

		public const byte FixExt8 = 215;

		public const byte FixExt16 = 216;

		public const byte Str8 = 217;

		public const byte Str16 = 218;

		public const byte Str32 = 219;

		public const byte Array16 = 220;

		public const byte Array32 = 221;

		public const byte Map16 = 222;

		public const byte Map32 = 223;

		public const byte MinNegativeFixInt = 224;

		public const byte MaxNegativeFixInt = byte.MaxValue;

		private static readonly MessagePackType[] typeLookupTable;

		private static readonly string[] formatNameTable;

		static MessagePackCode()
		{
			typeLookupTable = new MessagePackType[256];
			formatNameTable = new string[256];
			long num = 0L;
			int num2 = -32;
			while (true)
			{
				MessagePackType[] array = typeLookupTable;
				if ((uint)num >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num2 + 32L)] = MessagePackType.Integer;
				formatNameTable[(nint)num] = "positive fixint";
				if (num + 1L == 128L)
				{
					break;
				}
				num++;
				num2++;
			}
			long num3 = 0L;
			int num4 = -32;
			long num5 = 0L;
			while (true)
			{
				MessagePackType[] array2 = typeLookupTable;
				if ((uint)(num3 + 128L) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num4 + 160L)] = MessagePackType.Map;
				string[] array3 = formatNameTable;
				if ((uint)(num3 + 128L) >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[(nint)(num5 + 128L)] = "fixmap";
				if (num3 + 161L == 176L)
				{
					break;
				}
				num3++;
				num4++;
				num5++;
			}
			long num6 = num3 + 161L;
			long num7 = 0L;
			while (true)
			{
				typeLookupTable[(nint)(num6 + -32L)] = MessagePackType.Array;
				string[] array4 = formatNameTable;
				if ((uint)(num6 + -32L) >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array4[(nint)(num7 + 144L)] = "fixarray";
				if (num6 + 1L == 192L)
				{
					break;
				}
				num6++;
				num7++;
			}
			MessagePackType[] array5 = typeLookupTable;
			long num8 = 0L;
			long num9 = 0L;
			int num10 = -32;
			while (true)
			{
				int num11 = array5.Length;
				if (num8 * 8L + 1312L == 1568L)
				{
					break;
				}
				if ((uint)(num9 + 160L) >= (uint)num11)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array5[(nint)(num10 + 192L)] = MessagePackType.String;
				string[] array6 = formatNameTable;
				if ((uint)(num9 + 160L) >= (uint)array6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array6[(nint)(num8 + 160L)] = "fixstr";
				array5 = typeLookupTable;
				num8++;
				num9++;
				num10++;
			}
			array5[192] = MessagePackType.Nil;
			typeLookupTable[193] = MessagePackType.Unknown;
			typeLookupTable[194] = MessagePackType.Boolean;
			typeLookupTable[195] = MessagePackType.Boolean;
			typeLookupTable[196] = MessagePackType.Binary;
			typeLookupTable[197] = MessagePackType.Binary;
			typeLookupTable[198] = MessagePackType.Binary;
			typeLookupTable[199] = MessagePackType.Extension;
			typeLookupTable[200] = MessagePackType.Extension;
			typeLookupTable[201] = MessagePackType.Extension;
			typeLookupTable[202] = MessagePackType.Float;
			typeLookupTable[203] = MessagePackType.Float;
			typeLookupTable[204] = MessagePackType.Integer;
			typeLookupTable[205] = MessagePackType.Integer;
			typeLookupTable[206] = MessagePackType.Integer;
			typeLookupTable[207] = MessagePackType.Integer;
			typeLookupTable[208] = MessagePackType.Integer;
			typeLookupTable[209] = MessagePackType.Integer;
			typeLookupTable[210] = MessagePackType.Integer;
			typeLookupTable[211] = MessagePackType.Integer;
			typeLookupTable[212] = MessagePackType.Extension;
			typeLookupTable[213] = MessagePackType.Extension;
			typeLookupTable[214] = MessagePackType.Extension;
			typeLookupTable[215] = MessagePackType.Extension;
			typeLookupTable[216] = MessagePackType.Extension;
			typeLookupTable[217] = MessagePackType.String;
			typeLookupTable[218] = MessagePackType.String;
			typeLookupTable[219] = MessagePackType.String;
			typeLookupTable[220] = MessagePackType.Array;
			typeLookupTable[221] = MessagePackType.Array;
			typeLookupTable[222] = MessagePackType.Map;
			typeLookupTable[223] = MessagePackType.Map;
			formatNameTable[192] = "nil";
			formatNameTable[193] = "(never used)";
			formatNameTable[194] = "false";
			formatNameTable[195] = "true";
			formatNameTable[196] = "bin 8";
			formatNameTable[197] = "bin 16";
			formatNameTable[198] = "bin 32";
			formatNameTable[199] = "ext 8";
			formatNameTable[200] = "ext 16";
			formatNameTable[201] = "ext 32";
			formatNameTable[202] = "float 32";
			formatNameTable[203] = "float 64";
			formatNameTable[204] = "uint 8";
			formatNameTable[205] = "uint 16";
			formatNameTable[206] = "uint 32";
			formatNameTable[207] = "uint 64";
			formatNameTable[208] = "int 8";
			formatNameTable[209] = "int 16";
			formatNameTable[210] = "int 32";
			formatNameTable[211] = "int 64";
			formatNameTable[212] = "fixext 1";
			formatNameTable[213] = "fixext 2";
			formatNameTable[214] = "fixext 4";
			formatNameTable[215] = "fixext 8";
			formatNameTable[216] = "fixext 16";
			formatNameTable[217] = "str 8";
			formatNameTable[218] = "str 16";
			formatNameTable[219] = "str 32";
			formatNameTable[220] = "array 16";
			formatNameTable[221] = "array 32";
			formatNameTable[222] = "map 16";
			formatNameTable[223] = "map 32";
			long num12 = 0L;
			int num13 = -32;
			long num14 = 0L;
			while (true)
			{
				MessagePackType[] array7 = typeLookupTable;
				if ((uint)(num12 + 224L) >= (uint)array7.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array7[(nint)(num13 + 256L)] = MessagePackType.Integer;
				string[] array8 = formatNameTable;
				if ((uint)(num12 + 224L) >= (uint)array8.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array8[(nint)(num14 + 224L)] = "negative fixint";
				if (num12 + 257L == 288L)
				{
					break;
				}
				num12++;
				num13++;
				num14++;
			}
		}

		public static MessagePackType ToMessagePackType(byte code)
		{
			MessagePackType[] array = typeLookupTable;
			if ((uint)code >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[code];
		}

		public static string ToFormatName(byte code)
		{
			string[] array = formatNameTable;
			if ((uint)code >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[code];
		}
	}
}
