using System;

namespace Ionic.Zlib
{
	internal sealed class InfTree
	{
		private const int MANY = 1440;

		private const int Z_OK = 0;

		private const int Z_STREAM_END = 1;

		private const int Z_NEED_DICT = 2;

		private const int Z_ERRNO = -1;

		private const int Z_STREAM_ERROR = -2;

		private const int Z_DATA_ERROR = -3;

		private const int Z_MEM_ERROR = -4;

		private const int Z_BUF_ERROR = -5;

		private const int Z_VERSION_ERROR = -6;

		internal const int fixed_bl = 9;

		internal const int fixed_bd = 5;

		internal const int BMAX = 15;

		internal static readonly int[] fixed_tl = new int[1536]
		{
			96, 7, 256, 0, 8, 80, 0, 8, 16, 84,
			8, 115, 82, 7, 31, 0, 8, 112, 0, 8,
			48, 0, 9, 192, 80, 7, 10, 0, 8, 96,
			0, 8, 32, 0, 9, 160, 0, 8, 0, 0,
			8, 128, 0, 8, 64, 0, 9, 224, 80, 7,
			6, 0, 8, 88, 0, 8, 24, 0, 9, 144,
			83, 7, 59, 0, 8, 120, 0, 8, 56, 0,
			9, 208, 81, 7, 17, 0, 8, 104, 0, 8,
			40, 0, 9, 176, 0, 8, 8, 0, 8, 136,
			0, 8, 72, 0, 9, 240, 80, 7, 4, 0,
			8, 84, 0, 8, 20, 85, 8, 227, 83, 7,
			43, 0, 8, 116, 0, 8, 52, 0, 9, 200,
			81, 7, 13, 0, 8, 100, 0, 8, 36, 0,
			9, 168, 0, 8, 4, 0, 8, 132, 0, 8,
			68, 0, 9, 232, 80, 7, 8, 0, 8, 92,
			0, 8, 28, 0, 9, 152, 84, 7, 83, 0,
			8, 124, 0, 8, 60, 0, 9, 216, 82, 7,
			23, 0, 8, 108, 0, 8, 44, 0, 9, 184,
			0, 8, 12, 0, 8, 140, 0, 8, 76, 0,
			9, 248, 80, 7, 3, 0, 8, 82, 0, 8,
			18, 85, 8, 163, 83, 7, 35, 0, 8, 114,
			0, 8, 50, 0, 9, 196, 81, 7, 11, 0,
			8, 98, 0, 8, 34, 0, 9, 164, 0, 8,
			2, 0, 8, 130, 0, 8, 66, 0, 9, 228,
			80, 7, 7, 0, 8, 90, 0, 8, 26, 0,
			9, 148, 84, 7, 67, 0, 8, 122, 0, 8,
			58, 0, 9, 212, 82, 7, 19, 0, 8, 106,
			0, 8, 42, 0, 9, 180, 0, 8, 10, 0,
			8, 138, 0, 8, 74, 0, 9, 244, 80, 7,
			5, 0, 8, 86, 0, 8, 22, 192, 8, 0,
			83, 7, 51, 0, 8, 118, 0, 8, 54, 0,
			9, 204, 81, 7, 15, 0, 8, 102, 0, 8,
			38, 0, 9, 172, 0, 8, 6, 0, 8, 134,
			0, 8, 70, 0, 9, 236, 80, 7, 9, 0,
			8, 94, 0, 8, 30, 0, 9, 156, 84, 7,
			99, 0, 8, 126, 0, 8, 62, 0, 9, 220,
			82, 7, 27, 0, 8, 110, 0, 8, 46, 0,
			9, 188, 0, 8, 14, 0, 8, 142, 0, 8,
			78, 0, 9, 252, 96, 7, 256, 0, 8, 81,
			0, 8, 17, 85, 8, 131, 82, 7, 31, 0,
			8, 113, 0, 8, 49, 0, 9, 194, 80, 7,
			10, 0, 8, 97, 0, 8, 33, 0, 9, 162,
			0, 8, 1, 0, 8, 129, 0, 8, 65, 0,
			9, 226, 80, 7, 6, 0, 8, 89, 0, 8,
			25, 0, 9, 146, 83, 7, 59, 0, 8, 121,
			0, 8, 57, 0, 9, 210, 81, 7, 17, 0,
			8, 105, 0, 8, 41, 0, 9, 178, 0, 8,
			9, 0, 8, 137, 0, 8, 73, 0, 9, 242,
			80, 7, 4, 0, 8, 85, 0, 8, 21, 80,
			8, 258, 83, 7, 43, 0, 8, 117, 0, 8,
			53, 0, 9, 202, 81, 7, 13, 0, 8, 101,
			0, 8, 37, 0, 9, 170, 0, 8, 5, 0,
			8, 133, 0, 8, 69, 0, 9, 234, 80, 7,
			8, 0, 8, 93, 0, 8, 29, 0, 9, 154,
			84, 7, 83, 0, 8, 125, 0, 8, 61, 0,
			9, 218, 82, 7, 23, 0, 8, 109, 0, 8,
			45, 0, 9, 186, 0, 8, 13, 0, 8, 141,
			0, 8, 77, 0, 9, 250, 80, 7, 3, 0,
			8, 83, 0, 8, 19, 85, 8, 195, 83, 7,
			35, 0, 8, 115, 0, 8, 51, 0, 9, 198,
			81, 7, 11, 0, 8, 99, 0, 8, 35, 0,
			9, 166, 0, 8, 3, 0, 8, 131, 0, 8,
			67, 0, 9, 230, 80, 7, 7, 0, 8, 91,
			0, 8, 27, 0, 9, 150, 84, 7, 67, 0,
			8, 123, 0, 8, 59, 0, 9, 214, 82, 7,
			19, 0, 8, 107, 0, 8, 43, 0, 9, 182,
			0, 8, 11, 0, 8, 139, 0, 8, 75, 0,
			9, 246, 80, 7, 5, 0, 8, 87, 0, 8,
			23, 192, 8, 0, 83, 7, 51, 0, 8, 119,
			0, 8, 55, 0, 9, 206, 81, 7, 15, 0,
			8, 103, 0, 8, 39, 0, 9, 174, 0, 8,
			7, 0, 8, 135, 0, 8, 71, 0, 9, 238,
			80, 7, 9, 0, 8, 95, 0, 8, 31, 0,
			9, 158, 84, 7, 99, 0, 8, 127, 0, 8,
			63, 0, 9, 222, 82, 7, 27, 0, 8, 111,
			0, 8, 47, 0, 9, 190, 0, 8, 15, 0,
			8, 143, 0, 8, 79, 0, 9, 254, 96, 7,
			256, 0, 8, 80, 0, 8, 16, 84, 8, 115,
			82, 7, 31, 0, 8, 112, 0, 8, 48, 0,
			9, 193, 80, 7, 10, 0, 8, 96, 0, 8,
			32, 0, 9, 161, 0, 8, 0, 0, 8, 128,
			0, 8, 64, 0, 9, 225, 80, 7, 6, 0,
			8, 88, 0, 8, 24, 0, 9, 145, 83, 7,
			59, 0, 8, 120, 0, 8, 56, 0, 9, 209,
			81, 7, 17, 0, 8, 104, 0, 8, 40, 0,
			9, 177, 0, 8, 8, 0, 8, 136, 0, 8,
			72, 0, 9, 241, 80, 7, 4, 0, 8, 84,
			0, 8, 20, 85, 8, 227, 83, 7, 43, 0,
			8, 116, 0, 8, 52, 0, 9, 201, 81, 7,
			13, 0, 8, 100, 0, 8, 36, 0, 9, 169,
			0, 8, 4, 0, 8, 132, 0, 8, 68, 0,
			9, 233, 80, 7, 8, 0, 8, 92, 0, 8,
			28, 0, 9, 153, 84, 7, 83, 0, 8, 124,
			0, 8, 60, 0, 9, 217, 82, 7, 23, 0,
			8, 108, 0, 8, 44, 0, 9, 185, 0, 8,
			12, 0, 8, 140, 0, 8, 76, 0, 9, 249,
			80, 7, 3, 0, 8, 82, 0, 8, 18, 85,
			8, 163, 83, 7, 35, 0, 8, 114, 0, 8,
			50, 0, 9, 197, 81, 7, 11, 0, 8, 98,
			0, 8, 34, 0, 9, 165, 0, 8, 2, 0,
			8, 130, 0, 8, 66, 0, 9, 229, 80, 7,
			7, 0, 8, 90, 0, 8, 26, 0, 9, 149,
			84, 7, 67, 0, 8, 122, 0, 8, 58, 0,
			9, 213, 82, 7, 19, 0, 8, 106, 0, 8,
			42, 0, 9, 181, 0, 8, 10, 0, 8, 138,
			0, 8, 74, 0, 9, 245, 80, 7, 5, 0,
			8, 86, 0, 8, 22, 192, 8, 0, 83, 7,
			51, 0, 8, 118, 0, 8, 54, 0, 9, 205,
			81, 7, 15, 0, 8, 102, 0, 8, 38, 0,
			9, 173, 0, 8, 6, 0, 8, 134, 0, 8,
			70, 0, 9, 237, 80, 7, 9, 0, 8, 94,
			0, 8, 30, 0, 9, 157, 84, 7, 99, 0,
			8, 126, 0, 8, 62, 0, 9, 221, 82, 7,
			27, 0, 8, 110, 0, 8, 46, 0, 9, 189,
			0, 8, 14, 0, 8, 142, 0, 8, 78, 0,
			9, 253, 96, 7, 256, 0, 8, 81, 0, 8,
			17, 85, 8, 131, 82, 7, 31, 0, 8, 113,
			0, 8, 49, 0, 9, 195, 80, 7, 10, 0,
			8, 97, 0, 8, 33, 0, 9, 163, 0, 8,
			1, 0, 8, 129, 0, 8, 65, 0, 9, 227,
			80, 7, 6, 0, 8, 89, 0, 8, 25, 0,
			9, 147, 83, 7, 59, 0, 8, 121, 0, 8,
			57, 0, 9, 211, 81, 7, 17, 0, 8, 105,
			0, 8, 41, 0, 9, 179, 0, 8, 9, 0,
			8, 137, 0, 8, 73, 0, 9, 243, 80, 7,
			4, 0, 8, 85, 0, 8, 21, 80, 8, 258,
			83, 7, 43, 0, 8, 117, 0, 8, 53, 0,
			9, 203, 81, 7, 13, 0, 8, 101, 0, 8,
			37, 0, 9, 171, 0, 8, 5, 0, 8, 133,
			0, 8, 69, 0, 9, 235, 80, 7, 8, 0,
			8, 93, 0, 8, 29, 0, 9, 155, 84, 7,
			83, 0, 8, 125, 0, 8, 61, 0, 9, 219,
			82, 7, 23, 0, 8, 109, 0, 8, 45, 0,
			9, 187, 0, 8, 13, 0, 8, 141, 0, 8,
			77, 0, 9, 251, 80, 7, 3, 0, 8, 83,
			0, 8, 19, 85, 8, 195, 83, 7, 35, 0,
			8, 115, 0, 8, 51, 0, 9, 199, 81, 7,
			11, 0, 8, 99, 0, 8, 35, 0, 9, 167,
			0, 8, 3, 0, 8, 131, 0, 8, 67, 0,
			9, 231, 80, 7, 7, 0, 8, 91, 0, 8,
			27, 0, 9, 151, 84, 7, 67, 0, 8, 123,
			0, 8, 59, 0, 9, 215, 82, 7, 19, 0,
			8, 107, 0, 8, 43, 0, 9, 183, 0, 8,
			11, 0, 8, 139, 0, 8, 75, 0, 9, 247,
			80, 7, 5, 0, 8, 87, 0, 8, 23, 192,
			8, 0, 83, 7, 51, 0, 8, 119, 0, 8,
			55, 0, 9, 207, 81, 7, 15, 0, 8, 103,
			0, 8, 39, 0, 9, 175, 0, 8, 7, 0,
			8, 135, 0, 8, 71, 0, 9, 239, 80, 7,
			9, 0, 8, 95, 0, 8, 31, 0, 9, 159,
			84, 7, 99, 0, 8, 127, 0, 8, 63, 0,
			9, 223, 82, 7, 27, 0, 8, 111, 0, 8,
			47, 0, 9, 191, 0, 8, 15, 0, 8, 143,
			0, 8, 79, 0, 9, 255
		};

		internal static readonly int[] fixed_td = new int[96]
		{
			80, 5, 1, 87, 5, 257, 83, 5, 17, 91,
			5, 4097, 81, 5, 5, 89, 5, 1025, 85, 5,
			65, 93, 5, 16385, 80, 5, 3, 88, 5, 513,
			84, 5, 33, 92, 5, 8193, 82, 5, 9, 90,
			5, 2049, 86, 5, 129, 192, 5, 24577, 80, 5,
			2, 87, 5, 385, 83, 5, 25, 91, 5, 6145,
			81, 5, 7, 89, 5, 1537, 85, 5, 97, 93,
			5, 24577, 80, 5, 4, 88, 5, 769, 84, 5,
			49, 92, 5, 12289, 82, 5, 13, 90, 5, 3073,
			86, 5, 193, 192, 5, 24577
		};

		internal static readonly int[] cplens = new int[31]
		{
			3, 4, 5, 6, 7, 8, 9, 10, 11, 13,
			15, 17, 19, 23, 27, 31, 35, 43, 51, 59,
			67, 83, 99, 115, 131, 163, 195, 227, 258, 0,
			0
		};

		internal static readonly int[] cplext = new int[31]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
			4, 4, 4, 4, 5, 5, 5, 5, 0, 112,
			112
		};

		internal static readonly int[] cpdist = new int[30]
		{
			1, 2, 3, 4, 5, 7, 9, 13, 17, 25,
			33, 49, 65, 97, 129, 193, 257, 385, 513, 769,
			1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577
		};

		internal static readonly int[] cpdext = new int[30]
		{
			0, 0, 0, 0, 1, 1, 2, 2, 3, 3,
			4, 4, 5, 5, 6, 6, 7, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 13, 13
		};

		internal int[] hn;

		internal int[] v;

		internal int[] c;

		internal int[] r;

		internal int[] u;

		internal int[] x;

		private int huft_build(int[] b, int bindex, int n, int s, int[] d, int[] e, int[] t, int[] m, int[] hp, int[] hn, int[] v)
		{
			int[] array = c;
			int num = b.Length;
			int num2 = 0;
			int num4;
			while (true)
			{
				if ((uint)(bindex + num2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num3 = b[bindex + num2];
				num4 = array.Length;
				array[num3]++;
				if (n == num2 + 1)
				{
					break;
				}
				num2++;
			}
			if (array[0] == n)
			{
				t[0] = -1;
				m[0] = 0;
				return 0;
			}
			int num5 = m[0];
			long num6 = 0L;
			int num7 = 0;
			sbyte b2 = 0;
			int num8;
			sbyte b3;
			while (true)
			{
				if ((((uint)num4 <= 1u) ? 1L : ((uint)num4)) + -1L == num6)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[(nint)(num6 + 1L)] == 0)
				{
					if (num6 + 1L != 15L)
					{
						num6++;
						num7++;
						b2 = (sbyte)((byte)b2 + (byte)1);
						continue;
					}
					num8 = 16;
					b3 = 16;
					break;
				}
				num8 = num7 + 1;
				b3 = (sbyte)((byte)b2 + (byte)1);
				break;
			}
			long num9 = 15L;
			int num10 = 15;
			while (true)
			{
				if (15u >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[(nint)num9] != 0)
				{
					break;
				}
				if (num10 == 1)
				{
					num9 = (uint)(num10 + -1);
					num10 += -1;
					break;
				}
				num9 = (uint)(num10 + -1);
				num10 += -1;
			}
			m[0] = ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8));
			int num11;
			if (num8 >= num10)
			{
				num11 = 1 << num8;
			}
			else
			{
				int num12 = num8;
				long num13 = (uint)num8;
				int num14 = 1 << num8;
				long num15 = (uint)(1 << num8);
				int num18;
				while (true)
				{
					if ((((uint)num8 <= (uint)num4) ? num4 : num8) == num12)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num16 = array[(nint)num13];
					if (num14 - num16 >= 0)
					{
						int num17 = ((int)(num15 & 0x7FFFFFFFL) - (num16 & 0x7FFFFFFF)) & 0x7FFFFFFF;
						num18 = num17 << 1;
						if (num10 == num12 + 1)
						{
							break;
						}
						num13 = (uint)(num12 + 1);
						num12++;
						num14 = num18;
						num15 = (long)((ulong)(uint)num17 << 1);
						continue;
					}
					return -3;
				}
				num11 = num18;
			}
			int num19 = array[(nint)num9];
			if (num11 - num19 < 0)
			{
				return -3;
			}
			array[(nint)num9] = num11;
			int[] array2 = x;
			int num20 = array2.Length;
			array2[1] = 0;
			long num24;
			int num25;
			if (num10 != 1)
			{
				int num21 = 0;
				int num22 = 0;
				while (true)
				{
					if (num4 + -1 == num21)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num20 + -2 == num21)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num23 = array[num21 + 1];
					array2[num21 + 2] = num23 + num22;
					if (num10 + -1 == num21 + 1)
					{
						break;
					}
					num21++;
					num22 = num23 + num22;
				}
				num24 = 0L;
				num25 = 0;
			}
			else
			{
				num24 = 0L;
				num25 = 0;
			}
			while (true)
			{
				if ((((uint)num >= (uint)bindex) ? ((uint)(num - bindex)) : 0L) == num24)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num26 = b[bindex + num25];
				if (num26 != 0)
				{
					int num27 = array2[num26];
					array2[num26] = num27 + 1;
					v[num27] = num25;
				}
				if (((n <= 1) ? 1L : ((uint)n)) == num24 + 1L)
				{
					break;
				}
				num24++;
				num25++;
			}
			int num28 = array2[(nint)num9];
			array2[0] = 0;
			u[0] = 0;
			if (num8 <= num10)
			{
				ulong num29 = (uint)num8;
				int num30 = 0 - ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8));
				int num31 = num8;
				int num32 = num8 + 1;
				sbyte b4 = (sbyte)((byte)b3 + (byte)1);
				sbyte b5 = (sbyte)((byte)0 - (byte)(((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)) & 0xFF));
				long num33 = (uint)(0 - ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)));
				long num34 = 4294967295L;
				int num35 = 0;
				int num36 = 0;
				sbyte b6 = b5;
				sbyte b7 = b4;
				int num37 = -1;
				int num38 = 0;
				int num39 = 0;
				int num40 = num32;
				int num41 = num31;
				int num42 = num30;
				long num43 = (long)num29;
				while (true)
				{
					int num44 = array[(nint)num43];
					if (num44 != 0)
					{
						int num82;
						while (true)
						{
							sbyte b8;
							int num45;
							if (num43 <= num42 + ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)))
							{
								b8 = b3;
								num45 = num41;
							}
							else
							{
								int num46 = num41;
								int num47 = num42 + ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8));
								int num48 = 0 - ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)) - num42;
								ulong num49 = (uint)num37;
								int num50 = num10 - (num42 + ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)));
								sbyte b9 = b3;
								sbyte b10 = (sbyte)((byte)b6 + (byte)(((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)) & 0xFF));
								sbyte b11 = (sbyte)((byte)(sbyte)((byte)0 - (byte)(((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)) & 0xFF)) - (byte)b6);
								long num51 = num43;
								sbyte b12 = b11;
								b6 = b10;
								b8 = b9;
								int num52 = num50;
								long num53 = (long)num49;
								int num54 = num48;
								int num55 = num47;
								num45 = num46;
								int num56;
								while (true)
								{
									sbyte b13;
									if (1 << num45 - num55 <= num44)
									{
										num56 = num45 - num55;
										b13 = (sbyte)((byte)b8 - (byte)b6);
									}
									else if (num45 - num55 >= ((num10 - num55 <= ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))) ? (num10 - num55) : ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))))
									{
										num56 = num45 - num55;
										b13 = (sbyte)((byte)b8 - (byte)b6);
									}
									else if (num45 - num55 + 1 >= ((num10 - num55 <= ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))) ? (num10 - num55) : ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))))
									{
										num56 = num45 - num55 + 1;
										b13 = (sbyte)((byte)(sbyte)((byte)b8 - (byte)b6) + (byte)1);
									}
									else
									{
										int[] array3 = c;
										long num57 = (uint)num40;
										long num58 = (uint)((1 << num45 - num55) - num44);
										int num59 = num40;
										sbyte b14 = b7;
										while (true)
										{
											int num60 = array3[(nint)num57];
											if ((int)(num58 & 0x7FFFFFFFL) << 1 > num60)
											{
												if (num54 + (num59 + 1) < ((num10 - num55 <= ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))) ? (num10 - num55) : ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))))
												{
													num57 = (uint)(num59 + 1);
													num58 = (uint)(((int)(num58 & 0x7FFFFFFFL) << 1) - num60);
													num59++;
													b14 = (sbyte)((byte)b14 + (byte)1);
													continue;
												}
												int num61 = ((num52 <= ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))) ? num52 : ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)));
												b13 = (sbyte)(byte)(((num52 <= ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))) ? num52 : ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8))) & 0xFF);
												num56 = num61;
												break;
											}
											num56 = num54 + num59;
											b13 = (sbyte)((byte)b12 + (byte)b14);
											break;
										}
									}
									num35 = hn[0];
									if (num35 + (1 << num56) > 1440)
									{
										return -3;
									}
									int[] array4 = u;
									int num62 = array4.Length;
									array4[num37 + 1] = num35;
									hn[0] = hn[0] + (1 << num56);
									if (num37 + 1 != 0)
									{
										int num63 = (int)((uint)num39 >> num42);
										x[num37 + 1] = num39;
										int[] array5 = r;
										int num64 = array5.Length;
										array5[0] = b13;
										if (num64 == 1)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										array5[1] = (sbyte)(byte)(((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)) & 0xFF);
										if ((uint)num37 >= (uint)num62)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										if (2u >= (uint)num64)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										array5[2] = num35 - num63 - array4[(nint)num53];
										global::System.Array.Copy(array5, 0, hp, (array4[(nint)num53] + num63) * 3, 3);
										num51 = num43;
										num45 = num41;
										b8 = b3;
									}
									else
									{
										t[0] = num35;
									}
									if (num51 <= num55 + ((((num5 >= num8) ? num5 : num8) > num10) ? num10 : ((num5 >= num8) ? num5 : num8)))
									{
										break;
									}
									int num65 = num55 + ((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10);
									int num66 = num54 - ((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10);
									int num67 = num37 + 1;
									ulong num68 = (uint)(num37 + 1);
									int num69 = num55;
									int num70 = num52 - ((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10);
									sbyte b15 = (sbyte)((byte)b6 + (byte)(((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10) & 0xFF));
									b12 = (sbyte)((byte)b12 - (byte)(((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10) & 0xFF));
									b6 = b15;
									num52 = num70;
									num42 = num69;
									num53 = (long)num68;
									num37 = num67;
									num54 = num66;
									num55 = num65;
								}
								num42 = num55;
								num36 = 1 << num56;
								num34 = (uint)(num37 + 1);
								num37++;
								num33 = (uint)num55;
							}
							int[] array6 = r;
							int num71 = array6.Length;
							array6[1] = (sbyte)((byte)b8 - (byte)b6);
							if (num38 < num28)
							{
								int num72 = v[num38];
								int num73;
								if (num72 < s)
								{
									array6[0] = ((num72 >= 256) ? 96 : 0);
									if (2u >= (uint)num71)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									num73 = v[num38];
								}
								else
								{
									array6[0] = (sbyte)(byte)((byte)(e[num72 - s] & 0xFF) + (byte)80);
									if (d == null)
									{
										throw new global::System.NullReferenceException();
									}
									int num74 = v[num38];
									if ((uint)(num74 - s) >= (uint)d.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (2u >= (uint)num71)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									num73 = d[num74 - s];
								}
								array6[2] = num73;
								num38++;
							}
							else
							{
								array6[0] = 192;
							}
							int num75 = (int)((uint)num39 >> num42);
							if (num75 < num36)
							{
								int num76 = 1 << num45 - num42;
								int num77 = num75 + num76;
								global::System.Array.Copy(array6, 0, hp, (num75 + num35) * 3, 3);
								if (num77 < num36)
								{
									int num78 = (num35 + num75 + num76) * 3;
									int num79 = num77;
									while (true)
									{
										int num80 = 1 << num45 - num42;
										int num81 = num79 + num80;
										global::System.Array.Copy(r, 0, hp, num78, 3);
										if (num81 >= num36)
										{
											break;
										}
										num78 += num80 * 3;
										num79 = num81;
									}
								}
							}
							num82 = 1 << num41 + -1;
							long num83 = (uint)(1 << num41 + -1);
							while ((num39 & num82) != 0)
							{
								num39 ^= num82;
								num82 = (int)(((ulong)num83 >> 1) & 0x7FFFFFFFL);
								num83 = (long)(((ulong)num83 >> 1) & 0x7FFFFFFFL);
							}
							int[] array7 = x;
							int num84 = array7.Length;
							if ((uint)num37 >= (uint)num84)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num85 = (int)(num33 & 0x1FL);
							while (((num39 ^ num82) & ~(-1 << num85)) != array7[(nint)num34])
							{
								if ((uint)(num37 + -1) >= (uint)num84)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								ulong num86 = (uint)(num37 + -1);
								int num87 = (((0 - (((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10) & 0x1F)) & 0x1F) + (int)(num33 & 0x1FL)) & 0x1F;
								int num88 = num37 + -1;
								int num89 = num42 - ((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10);
								ulong num90 = (uint)(num42 - ((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10));
								b6 = (sbyte)((byte)b6 - (byte)(((((num5 >= num8) ? num5 : num8) <= num10) ? ((num5 >= num8) ? num5 : num8) : num10) & 0xFF));
								num33 = (long)num90;
								num42 = num89;
								num37 = num88;
								num85 = num87;
								num34 = (long)num86;
							}
							if (num44 + -1 == 0)
							{
								break;
							}
							num44 += -1;
							num39 ^= num82;
						}
						num39 ^= num82;
					}
					if (num43 + 1L == (uint)(num10 + 1))
					{
						break;
					}
					array = c;
					num43++;
					num41++;
					num40++;
					b3 = (sbyte)((byte)b3 + (byte)1);
					b7 = (sbyte)((byte)b7 + (byte)1);
				}
			}
			if (num11 - num19 != 0)
			{
				return (num10 != 1) ? (-5) : 0;
			}
			return 0;
		}

		internal int inflate_trees_bits(int[] c, int[] bb, int[] tb, int[] hp, ZlibCodec z)
		{
			initWorkArea(19);
			int[] array = hn;
			array[0] = 0;
			int num = huft_build(c, 0, 19, 19, null, null, tb, bb, hp, array, v);
			switch (num)
			{
			case -3:
				z.Message = "oversubscribed dynamic bit lengths tree";
				num = -3;
				break;
			default:
				if (bb[0] == 0)
				{
					z.Message = "incomplete dynamic bit lengths tree";
					num = -3;
				}
				break;
			case -5:
				z.Message = "incomplete dynamic bit lengths tree";
				num = -3;
				break;
			}
			return num;
		}

		internal int inflate_trees_dynamic(int nl, int nd, int[] c, int[] bl, int[] bd, int[] tl, int[] td, int[] hp, ZlibCodec z)
		{
			initWorkArea(288);
			hn[0] = 0;
			int num = huft_build(c, 0, nl, 257, cplens, cplext, tl, bl, hp, hn, v);
			switch (num)
			{
			case 0:
				if (bl[0] == 0)
				{
					z.Message = "incomplete literal/length tree";
					num = -3;
					break;
				}
				initWorkArea(288);
				num = huft_build(c, nl, nd, 0, cpdist, cpdext, td, bd, hp, hn, v);
				if ((uint)(num + 5) <= 5u)
				{
					switch (num + 5)
					{
					case 5:
						break;
					case 2:
						z.Message = "oversubscribed distance tree";
						num = -3;
						goto end_IL_0092;
					default:
						z.Message = "incomplete distance tree";
						num = -3;
						goto end_IL_0092;
					case 3:
					case 4:
						goto IL_02d3;
					case 1:
						goto end_IL_0092;
					}
					if (bd.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (nl < 258)
					{
						num = 0;
						break;
					}
					if (bd[0] != 0)
					{
						num = 0;
						break;
					}
				}
				goto IL_02d3;
			default:
				z.Message = "incomplete literal/length tree";
				num = -3;
				break;
			case -3:
				z.Message = "oversubscribed literal/length tree";
				num = -3;
				break;
			case -4:
				break;
				IL_02d3:
				z.Message = "empty distance tree with lengths";
				num = -3;
				break;
				end_IL_0092:
				break;
			}
			return num;
		}

		internal static int inflate_trees_fixed(int[] bl, int[] bd, int[][] tl, int[][] td, ZlibCodec z)
		{
			bl[0] = 9;
			bd[0] = 5;
			tl[0] = fixed_tl;
			td[0] = fixed_td;
			return 0;
		}

		private void initWorkArea(int vsize)
		{
			if (hn != null)
			{
				int[] array = v;
				if (array.Length < vsize)
				{
					v = new int[vsize];
					array = v;
				}
				global::System.Array.Clear(array, 0, vsize);
				global::System.Array.Clear(c, 0, 16);
				int[] array2 = r;
				int num = array2.Length;
				array2[0] = 0;
				array2[1] = 0;
				array2[2] = 0;
				global::System.Array.Clear(u, 0, 15);
				global::System.Array.Clear(x, 0, 16);
			}
			else
			{
				hn = new int[1];
				v = new int[vsize];
				c = new int[16];
				r = new int[3];
				u = new int[15];
				x = new int[16];
			}
		}
	}
}
