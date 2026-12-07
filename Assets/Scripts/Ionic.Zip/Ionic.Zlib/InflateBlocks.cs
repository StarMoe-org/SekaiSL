using System;

namespace Ionic.Zlib
{
	internal sealed class InflateBlocks
	{
		private enum InflateBlockMode
		{
			TYPE,
			LENS,
			STORED,
			TABLE,
			BTREE,
			DTREE,
			CODES,
			DRY,
			DONE,
			BAD
		}

		private const int MANY = 1440;

		internal static readonly int[] border = new int[19]
		{
			16, 17, 18, 0, 8, 7, 9, 6, 10, 5,
			11, 4, 12, 3, 13, 2, 14, 1, 15
		};

		private InflateBlockMode mode;

		internal int left;

		internal int table;

		internal int index;

		internal int[] blens;

		internal int[] bb = new int[1];

		internal int[] tb = new int[1];

		internal InflateCodes codes = new InflateCodes();

		internal int last;

		internal ZlibCodec _codec;

		internal int bitk;

		internal int bitb;

		internal int[] hufts;

		internal byte[] window;

		internal int end;

		internal int readAt;

		internal int writeAt;

		internal object checkfn;

		internal uint check;

		internal InfTree inftree = new InfTree();

		internal InflateBlocks(ZlibCodec codec, object checkfn, int w)
		{
			_codec = codec;
			hufts = new int[4320];
			window = new byte[w];
			end = w;
			this.checkfn = checkfn;
			mode = InflateBlockMode.TYPE;
			Reset();
		}

		internal uint Reset()
		{
			uint result = check;
			object obj = checkfn;
			mode = InflateBlockMode.TYPE;
			bitk = 0;
			bitb = 0;
			readAt = 0;
			writeAt = 0;
			if (obj != null)
			{
				ZlibCodec codec = _codec;
				check = 1u;
				codec._Adler32 = 1u;
			}
			return result;
		}

		internal int Process(int r)
		{
			int num84 = default;
			int num83 = default;
			ZlibCodec codec = _codec;
			int num = codec.NextIn;
			int num2 = codec.AvailableBytesIn;
			int num3 = readAt;
			int num4 = writeAt;
			int num5 = bitk;
			int num6 = bitb;
			int num7 = ((num3 <= num4) ? (end - num4) : (num3 + ~num4));
			bool flag = (num6 & 1) != 0;
			ulong num8 = (uint)num6;
			ulong num9 = (uint)num2;
			ulong num10 = (uint)num5;
			ushort num11 = (ushort)((uint)num6 >> 16);
			bool flag2 = (((uint)num6 >> 3) & 1) != 0;
			bool flag3 = (((uint)num6 >> 6) & 1) != 0;
			bool flag4 = (((uint)num6 >> 9) & 1) != 0;
			bool flag5 = (((uint)num6 >> 12) & 1) != 0;
			bool flag6 = (((uint)num6 >> 15) & 1) != 0;
			bool flag7 = (((uint)num6 >> 18) & 1) != 0;
			bool flag8 = (((uint)num6 >> 21) & 1) != 0;
			bool flag9 = (((uint)num6 >> 24) & 1) != 0;
			bool flag10 = (((uint)num6 >> 27) & 1) != 0;
			bool flag11 = (((uint)num6 >> 30) & 1) != 0;
			bool flag12 = flag10;
			bool flag13 = flag9;
			bool flag14 = flag8;
			bool flag15 = flag7;
			bool flag16 = flag6;
			bool flag17 = flag5;
			bool flag18 = flag4;
			bool flag19 = flag3;
			bool flag20 = flag2;
			ushort num12 = num11;
			long num13 = (long)num10;
			long num14 = (long)num9;
			int num15 = r;
			long num16 = (long)num8;
			bool flag21 = flag;
			while (true)
			{
				InflateBlockMode inflateBlockMode = mode;
				bool flag32;
				ZlibCodec codec4;
				if (inflateBlockMode == InflateBlockMode.TYPE)
				{
					if (num5 <= 2)
					{
						if (num2 == 0)
						{
							goto IL_3f4c;
						}
						ZlibCodec codec2 = _codec;
						long num17 = (uint)num;
						int num18 = num5;
						int num19 = 1 - num2;
						int num20 = num;
						byte b;
						while (true)
						{
							b = codec2.InputBuffer[(nint)num17];
							if (num18 >= -5)
							{
								break;
							}
							int num21 = (int)(((uint)(b << num18) >> 30) & 1);
							int num22 = (int)(((uint)(b << num18) >> 27) & 1);
							int num23 = (int)(((uint)(b << num18) >> 24) & 1);
							int num24 = (int)(((uint)(b << num18) >> 21) & 1);
							int num25 = (int)(((uint)(b << num18) >> 18) & 1);
							int num26 = (int)(((uint)(b << num18) >> 15) & 1);
							int num27 = (int)(((uint)(b << num18) >> 12) & 1);
							int num28 = (int)(((uint)(b << num18) >> 9) & 1);
							int num29 = (int)(((uint)(b << num18) >> 6) & 1);
							int num30 = (int)(((uint)(b << num18) >> 3) & 1);
							if (num19 + 1 == 1)
							{
								num6 = (b << num18) | num6;
								num15 = 0;
								goto IL_3f4c;
							}
							ulong num31 = (uint)(num20 + 1);
							int num32 = num18 + 8;
							int num33 = num19 + 1;
							int num34 = num20 + 1;
							bool num35 = ((b << num18) & 1) != 0 || flag21;
							int num36 = (b << num18) | num6;
							bool num37 = num30 != 0 || flag20;
							bool num38 = num29 != 0 || flag19;
							bool num39 = num28 != 0 || flag18;
							bool num40 = num27 != 0 || flag17;
							bool num41 = num26 != 0 || flag16;
							bool num42 = num25 != 0 || flag15;
							bool num43 = num24 != 0 || flag14;
							bool num44 = num23 != 0 || flag13;
							bool num45 = num22 != 0 || flag12;
							flag11 = num21 != 0 || flag11;
							flag12 = num45;
							flag13 = num44;
							flag14 = num43;
							flag15 = num42;
							flag16 = num41;
							flag17 = num40;
							flag18 = num39;
							flag19 = num38;
							flag20 = num37;
							num6 = num36;
							flag21 = num35;
							num20 = num34;
							num19 = num33;
							num18 = num32;
							num17 = (long)num31;
						}
						int num46 = (int)(((uint)(b << num18) >> 30) & 1);
						int num47 = (int)(((uint)(b << num18) >> 27) & 1);
						int num48 = (int)(((uint)(b << num18) >> 24) & 1);
						int num49 = (int)(((uint)(b << num18) >> 21) & 1);
						int num50 = (int)(((uint)(b << num18) >> 18) & 1);
						int num51 = (int)(((uint)(b << num18) >> 15) & 1);
						int num52 = (int)(((uint)(b << num18) >> 12) & 1);
						int num53 = (int)(((uint)(b << num18) >> 9) & 1);
						int num54 = (int)(((uint)(b << num18) >> 6) & 1);
						int num55 = (int)(((uint)(b << num18) >> 3) & 1);
						bool num56 = ((b << num18) & 1) != 0 || flag21;
						ulong num57 = (uint)((b << num18) | num6);
						int num58 = num18 + 8;
						int num59 = 0 - num19;
						int num60 = num20 + 1;
						ulong num61 = (uint)(0 - num19);
						bool num62 = num55 != 0 || flag20;
						bool num63 = num54 != 0 || flag19;
						bool num64 = num53 != 0 || flag18;
						bool num65 = num52 != 0 || flag17;
						bool num66 = num51 != 0 || flag16;
						bool num67 = num50 != 0 || flag15;
						bool num68 = num49 != 0 || flag14;
						bool num69 = num48 != 0 || flag13;
						bool num70 = num47 != 0 || flag12;
						flag11 = num46 != 0 || flag11;
						flag12 = num70;
						flag13 = num69;
						flag14 = num68;
						flag15 = num67;
						flag16 = num66;
						flag17 = num65;
						flag18 = num64;
						flag19 = num63;
						flag20 = num62;
						num14 = (long)num61;
						num = num60;
						num15 = 0;
						num2 = num59;
						num5 = num58;
						num16 = (long)num57;
						flag21 = num56;
					}
					last = (flag21 ? 1 : 0);
					int[] array12;
					int[] array13;
					int[][] array14;
					int[][] array15;
					int num130;
					InflateCodes inflateCodes2;
					int num131;
					int num132;
					int num133;
					ulong num134;
					ulong num135;
					ushort num136;
					ulong num137;
					int num124;
					uint num125;
					int num126;
					ulong num127;
					ushort num128;
					bool flag22;
					ulong num129;
					bool flag23;
					bool flag24;
					bool flag25;
					bool flag26;
					bool flag27;
					bool flag28;
					bool flag29;
					bool flag30;
					bool flag31;
					switch ((uint)(((ulong)num16 >> 1) & 3L))
					{
					case 3u:
						break;
					case 2u:
						goto IL_0d29;
					case 1u:
						array12 = new int[1];
						array13 = new int[1];
						array14 = new int[1][];
						array15 = new int[1][];
						num130 = InfTree.inflate_trees_fixed(array12, array13, array14, array15, null);
						if (array12.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array13.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array14.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array15.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						inflateCodes2 = codes;
						if (inflateCodes2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						inflateCodes2.Init(array12[0], array13[0], array14[0], 0, array15[0], 0);
						num131 = (int)(((ulong)num16 >> 3) & 0x1FFFFFFFL) << 3 >> 3;
						num132 = (int)(((uint)num131 >> 30) & 1);
						num133 = num5 + -3;
						num134 = (uint)num131;
						num135 = (uint)num2;
						num136 = (ushort)((uint)num131 >> 16);
						num137 = (uint)(num5 + -3);
						flag32 = num132 != 0;
						num13 = (long)num137;
						num12 = num136;
						num14 = (long)num135;
						num16 = (long)num134;
						num6 = num131;
						num5 = num133;
						inflateBlockMode = InflateBlockMode.CODES;
						goto IL_132a;
					default:
						num124 = (int)(((ulong)num16 >> 3) & 0x1FFFFFFFL) << 3 >> 3 >> (((int)(num13 & 7L) + 5) & 7);
						num125 = (uint)(num5 + -3) >> 3 << 3;
						num126 = num124;
						num127 = (uint)num124;
						num128 = (ushort)((uint)num124 >> 16);
						flag22 = (num124 & 1) != 0;
						num129 = (ulong)((uint)(num5 + -3) >> 3) << 3;
						flag23 = (((uint)num124 >> 3) & 1) != 0;
						flag24 = (((uint)num124 >> 6) & 1) != 0;
						flag25 = (((uint)num124 >> 9) & 1) != 0;
						flag26 = (((uint)num124 >> 12) & 1) != 0;
						flag27 = (((uint)num124 >> 15) & 1) != 0;
						flag28 = (((uint)num124 >> 18) & 1) != 0;
						flag29 = (((uint)num124 >> 21) & 1) != 0;
						flag30 = (((uint)num124 >> 24) & 1) != 0;
						flag31 = (((uint)num124 >> 27) & 1) != 0;
						flag32 = (((uint)num124 >> 30) & 1) != 0;
						flag11 = flag31;
						flag12 = flag30;
						flag13 = flag29;
						flag14 = flag28;
						flag15 = flag27;
						flag16 = flag26;
						flag17 = flag25;
						flag18 = flag24;
						flag19 = flag23;
						num13 = (long)num129;
						flag20 = flag22;
						num12 = num128;
						num16 = (long)num127;
						num6 = num126;
						num5 = (int)num125;
						inflateBlockMode = InflateBlockMode.LENS;
						goto IL_132a;
					}
					int num71 = (int)(((ulong)num16 >> 3) & 0x1FFFFFFFL) << 3 >> 3;
					ZlibCodec codec3 = _codec;
					mode = InflateBlockMode.BAD;
					codec3.Message = "invalid block type";
					codec4 = _codec;
					bitk = num5 + -3;
					bitb = num71;
					goto IL_41b4;
				}
				IL_1392:
				int num82;
				int num72;
				if ((uint)(inflateBlockMode + -1) <= 8u)
				{
					switch (inflateBlockMode + -1)
					{
					case InflateBlockMode.BTREE:
						break;
					case InflateBlockMode.TABLE:
						num82 = index;
						goto IL_18a5;
					case InflateBlockMode.STORED:
						if (num5 <= 13)
						{
							if (num2 == 0)
							{
								goto IL_3f4c;
							}
							ZlibCodec codec17 = _codec;
							long num156 = (uint)num;
							int num155 = num5;
							int num157 = 1 - num2;
							int num158 = num;
							byte b6;
							while (true)
							{
								b6 = codec17.InputBuffer[(nint)num156];
								if (num155 >= 6)
								{
									break;
								}
								if (num157 + 1 == 1)
								{
									num6 = (b6 << num155) | num6;
									num15 = 0;
									goto IL_3f4c;
								}
								num156 = (uint)(num158 + 1);
								num157++;
								num158++;
								num6 = (b6 << num155) | num6;
								num155 += 8;
							}
							num16 = (uint)((b6 << num155) | num6);
							num5 = num155 + 8;
							num2 = 0 - num157;
							num = num158 + 1;
							num6 = (b6 << num155) | num6;
							num14 = (uint)(0 - num157);
							num15 = 0;
						}
						table = (int)(num16 & 0x3FFFL);
						if ((uint)(num16 & 0x1FL) <= 29)
						{
							if ((uint)(((ulong)num16 >> 5) & 0x1FL) < 30)
							{
								int[] array21 = blens;
								if (array21 != null)
								{
									int num159 = (int)(num16 & 0x1FL) + (int)(((ulong)num16 >> 5) & 0x1FL) + 258;
									if (num159 <= array21.Length)
									{
										global::System.Array.Clear(array21, 0, num159);
										goto IL_1816;
									}
								}
								blens = new int[(int)(num16 & 0x1FL) + (int)(((ulong)num16 >> 5) & 0x1FL) + 258];
								goto IL_1816;
							}
							ZlibCodec codec18 = _codec;
							mode = InflateBlockMode.BAD;
							codec18.Message = "too many length or distance symbols";
						}
						else
						{
							ZlibCodec codec18 = _codec;
							mode = InflateBlockMode.BAD;
							codec18.Message = "too many length or distance symbols";
						}
						goto IL_4190;
					case InflateBlockMode.DTREE:
						goto IL_2cbb;
					case InflateBlockMode.CODES:
						goto IL_3072;
					case InflateBlockMode.DRY:
						goto IL_30cd;
					case InflateBlockMode.LENS:
						goto IL_335c;
					default:
						goto IL_3ceb;
					case InflateBlockMode.DONE:
						goto IL_4190;
					}
					num72 = index;
					goto IL_1dff;
				}
				codec4 = _codec;
				bitk = num5;
				bitb = num6;
				int nextIn = codec4.NextIn;
				long totalBytesIn = codec4.TotalBytesIn;
				codec4.NextIn = num;
				codec4.AvailableBytesIn = num2;
				int num73 = -2;
				codec4.TotalBytesIn = totalBytesIn + (num - nextIn);
				num15 = num73;
				writeAt = num4;
				break;
				IL_4190:
				codec4 = _codec;
				bitk = num5;
				bitb = num6;
				goto IL_41b4;
				IL_3072:
				writeAt = num4;
				num15 = Flush(num15);
				int num74 = readAt;
				num4 = writeAt;
				if (num74 == num4)
				{
					mode = InflateBlockMode.DONE;
					goto IL_30cd;
				}
				ZlibCodec codec5 = _codec;
				bitk = num5;
				bitb = num6;
				int nextIn2 = codec5.NextIn;
				long totalBytesIn2 = codec5.TotalBytesIn;
				codec5.NextIn = num;
				codec5.AvailableBytesIn = num2;
				codec5.TotalBytesIn = totalBytesIn2 + (num - nextIn2);
				break;
				IL_2a65:
				tb[0] = -1;
				int[] array = new int[1] { 9 };
				int[] array2 = new int[1] { 6 };
				int[] array3 = new int[1];
				int[] array4 = new int[1];
				InfTree infTree = inftree;
				int num75 = table;
				int num76 = infTree.inflate_trees_dynamic((num75 & 0x1F) + 257, (int)((((uint)num75 >> 5) & 0x1F) + 1), blens, array, array2, array3, array4, hufts, _codec);
				if (num76 == 0)
				{
					if (array.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array2.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array3.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array4.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					InflateCodes inflateCodes = codes;
					if (inflateCodes == null)
					{
						throw new global::System.NullReferenceException();
					}
					int[] array5 = hufts;
					inflateCodes.Init(array[0], array2[0], array5, array3[0], array5, array4[0]);
					mode = InflateBlockMode.CODES;
					goto IL_2cbb;
				}
				if (num76 == -3)
				{
					blens = null;
					mode = InflateBlockMode.BAD;
				}
				ZlibCodec codec6 = _codec;
				bitk = num5;
				bitb = num6;
				int nextIn3 = codec6.NextIn;
				long totalBytesIn3 = codec6.TotalBytesIn;
				codec6.NextIn = num;
				codec6.AvailableBytesIn = num2;
				codec6.TotalBytesIn = totalBytesIn3 + (num - nextIn3);
				writeAt = num4;
				num15 = num76;
				break;
				IL_3ceb:
				if (num5 <= 31)
				{
					if (num2 == 0)
					{
						goto IL_3f4c;
					}
					ZlibCodec codec7 = _codec;
					long num77 = (uint)num;
					int num78 = num5;
					int num79 = 1 - num2;
					int num80 = num;
					byte b2;
					while (true)
					{
						b2 = codec7.InputBuffer[(nint)num77];
						if (num78 >= 24)
						{
							break;
						}
						if (num79 + 1 == 1)
						{
							num6 = (b2 << num78) | num6;
							num15 = 0;
							goto IL_3f4c;
						}
						num77 = (uint)(num80 + 1);
						num79++;
						num80++;
						num12 = (ushort)((ushort)((uint)(b2 << num78) >> 16) | num12);
						num6 = (b2 << num78) | num6;
						num78 += 8;
					}
					num12 = (ushort)((ushort)((uint)(b2 << num78) >> 16) | num12);
					num6 = (b2 << num78) | num6;
					num2 = 0 - num79;
					num = num80 + 1;
					num15 = 0;
					num14 = (uint)(0 - num79);
					num5 = num78 + 8;
				}
				if ((ushort)(~num12) == (num6 & 0xFFFF))
				{
					left = (ushort)(~num12);
					mode = (((ushort)(~num12) == 0) ? ((last != 0) ? InflateBlockMode.DRY : InflateBlockMode.TYPE) : InflateBlockMode.STORED);
					num5 = 0;
					flag21 = false;
					num16 = 0L;
					num6 = 0;
					num13 = 0L;
					num12 = 0;
					flag20 = false;
					flag19 = false;
					flag18 = false;
					flag17 = false;
					flag16 = false;
					flag15 = false;
					flag14 = false;
					flag13 = false;
					flag12 = false;
					flag11 = false;
					continue;
				}
				ZlibCodec codec8 = _codec;
				mode = InflateBlockMode.BAD;
				codec8.Message = "invalid stored block lengths";
				goto IL_4190;
				IL_1816:
				int num81 = (int)(((ulong)num16 >> 14) & 0x3FFFFL) << 14 >> 14;
				index = 0;
				mode = InflateBlockMode.BTREE;
				num82 = 0;
				num5 += -14;
				num6 = num81;
				num16 = (uint)num81;
				goto IL_18a5;
				IL_2872:
				blens = null;
				ZlibCodec codec9 = _codec;
				mode = InflateBlockMode.BAD;
				codec9.Message = "invalid bit length repeat";
				ZlibCodec codec10 = _codec;
				bitk = num5 - num83 - ((num84 != 18) ? (num84 + -14) : 7);
				bitb = num6 >> num83 >> ((num84 != 18) ? (num84 + -14) : 7);
				int nextIn4 = codec10.NextIn;
				long totalBytesIn4 = codec10.TotalBytesIn;
				codec10.NextIn = num;
				codec10.AvailableBytesIn = num2;
				codec10.TotalBytesIn = totalBytesIn4 + (num - nextIn4);
				writeAt = num4;
				num15 = -3;
				break;
				IL_36ba:
				int num85 = left;
				global::System.Array.Copy(_codec.InputBuffer, num, window, num4, (((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2));
				int num86 = left;
				left = num86 - ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2));
				if (num86 != ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2)))
				{
					int num87 = num2 - ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2));
					int num88 = ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2)) + num4;
					int num89 = num7 - ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2));
					int num90 = ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2)) + num;
					num14 = (uint)(num2 - ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2)));
					num15 = 0;
					num = num90;
					num7 = num89;
					num4 = num88;
					num2 = num87;
				}
				else
				{
					mode = ((last != 0) ? InflateBlockMode.DRY : InflateBlockMode.TYPE);
					int num91 = num2 - ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2));
					int num92 = ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2)) + num4;
					int num93 = num7 - ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2));
					int num94 = ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2)) + num;
					num14 = (uint)(num2 - ((((num85 <= num2) ? num85 : num2) > num7) ? num7 : ((num85 <= num2) ? num85 : num2)));
					num15 = 0;
					num = num94;
					num7 = num93;
					num4 = num92;
					num2 = num91;
				}
				continue;
				IL_1dff:
				int num95 = table;
				if (num72 < (num95 & 0x1F) + (int)(((uint)num95 >> 5) & 0x1F) + 258)
				{
					int num96 = num4;
					while (true)
					{
						int num97 = bb[0];
						if (num5 < num97)
						{
							if (num2 == 0)
							{
								break;
							}
							ZlibCodec codec11 = _codec;
							long num98 = (uint)num;
							int num99 = num5;
							int num100 = 1 - num2;
							int num101 = num;
							byte b3;
							while (true)
							{
								b3 = codec11.InputBuffer[(nint)num98];
								if (num99 + 8 >= num97)
								{
									break;
								}
								if (num100 + 1 == 1)
								{
									num6 = (b3 << num99) | num6;
									num4 = num96;
									num15 = 0;
									goto IL_3f4c;
								}
								num98 = (uint)(num101 + 1);
								num100++;
								num101++;
								num6 = (b3 << num99) | num6;
								num99 += 8;
							}
							num6 = (b3 << num99) | num6;
							num5 = num99 + 8;
							num2 = 0 - num100;
							num14 = (uint)(0 - num100);
							num = num101 + 1;
							num15 = 0;
						}
						int[] array6 = tb;
						int[] array7 = hufts;
						int num102 = array6[0];
						int[] inflateMask = InternalInflateConstants.InflateMask;
						int num103 = inflateMask.Length;
						int num104 = ((inflateMask[num97] & num6) + num102) * 3 + 1;
						if ((uint)num104 >= (uint)array7.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int[] array8 = tb;
						if (array8.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num83 = array7[num104];
						if ((uint)num83 >= (uint)num103)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int[] array9 = hufts;
						if (array9 == null)
						{
							throw new global::System.NullReferenceException();
						}
						num84 = array9[((inflateMask[num83] & num6) + array8[0]) * 3 + 2];
						int num120;
						if (num84 > 15)
						{
							if (num5 < ((num84 != 18) ? (num84 + -14) : 7) + num83)
							{
								if (num2 == 0)
								{
									goto IL_247e;
								}
								ZlibCodec codec12 = _codec;
								long num105 = (uint)num;
								int num106 = num5;
								int num107 = 1 - num2;
								int num108 = num;
								byte b4;
								while (true)
								{
									b4 = codec12.InputBuffer[(nint)num105];
									if (num106 + 8 >= ((num84 != 18) ? (num84 + -14) : 7) + num83)
									{
										break;
									}
									if (num107 + 1 == 1)
									{
										num6 = (b4 << num106) | num6;
										num15 = 0;
										goto IL_247e;
									}
									num105 = (uint)(num108 + 1);
									num107++;
									num108++;
									num6 = (b4 << num106) | num6;
									num106 += 8;
								}
								num6 = (b4 << num106) | num6;
								num5 = num106 + 8;
								num = num108 + 1;
								num2 = 0 - num107;
								num14 = (uint)(0 - num107);
								num15 = 0;
							}
							int[] inflateMask2 = InternalInflateConstants.InflateMask;
							int num109 = inflateMask2.Length;
							if ((uint)((num84 != 18) ? (num84 + -14) : 7) >= (uint)num109)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num110 = table;
							int num111 = index;
							int num112 = inflateMask2[(num84 != 18) ? (num84 + -14) : 7];
							if ((num112 & (num6 >> num83)) + ((num84 != 18) ? 3 : 11) + num111 > (num110 & 0x1F) + (int)(((uint)num110 >> 5) & 0x1F) + 258 || (num111 <= 0 && num84 == 16))
							{
								goto IL_2872;
							}
							int[] array10 = blens;
							int num113 = ((num84 == 16) ? array10[num111 + -1] : 0);
							ulong num114 = (uint)num111;
							int num115 = (num112 & (num6 >> num83)) + ((num84 != 18) ? 3 : 11);
							long num116 = (long)num114;
							while (true)
							{
								array10[(nint)num116] = num113;
								if (num115 == 1)
								{
									break;
								}
								num116 = (uint)(num111 + 1);
								num115 += -1;
								num111++;
							}
							index = num111 + 1;
							int num117 = num111 + 1;
							int num118 = num5 - num83 - ((num84 != 18) ? (num84 + -14) : 7);
							int num119 = num6 >> num83 >> ((num84 != 18) ? (num84 + -14) : 7);
							num96 = num4;
							num6 = num119;
							num5 = num118;
							num120 = num117;
						}
						else
						{
							int num121 = index;
							int[] array11 = blens;
							index = num121 + 1;
							array11[num121] = num84;
							num120 = index;
							num5 -= num83;
							num6 >>= num83;
						}
						int num122 = table;
						if (num120 >= (num122 & 0x1F) + (int)(((uint)num122 >> 5) & 0x1F) + 258)
						{
							goto IL_2a65;
						}
						continue;
						IL_247e:
						int num123 = num5 + ((int)(num14 & 0x1FFFFFFFL) << 3);
						ZlibCodec codec13 = _codec;
						bitk = num123;
						bitb = num6;
						int nextIn5 = codec13.NextIn;
						long totalBytesIn5 = codec13.TotalBytesIn;
						codec13.NextIn = num2 + num;
						codec13.AvailableBytesIn = 0;
						codec13.TotalBytesIn = totalBytesIn5 + (num2 + num - nextIn5);
						writeAt = num4;
						goto end_IL_02b2;
					}
					num4 = num96;
				}
				else
				{
					goto IL_2a65;
				}
				IL_3f4c:
				int num138 = num5 + ((int)(num14 & 0x1FFFFFFFL) << 3);
				ZlibCodec codec14 = _codec;
				bitk = num138;
				bitb = num6;
				int nextIn6 = codec14.NextIn;
				long totalBytesIn6 = codec14.TotalBytesIn;
				codec14.NextIn = num2 + num;
				codec14.AvailableBytesIn = 0;
				codec14.TotalBytesIn = totalBytesIn6 + (num2 + num - nextIn6);
				writeAt = num4;
				break;
				IL_41b4:
				nextIn = codec4.NextIn;
				totalBytesIn = codec4.TotalBytesIn;
				codec4.NextIn = num;
				codec4.AvailableBytesIn = num2;
				num73 = -3;
				codec4.TotalBytesIn = totalBytesIn + (num - nextIn);
				num15 = num73;
				writeAt = num4;
				break;
				IL_1c78:
				if (num82 <= 18)
				{
					do
					{
						int[] array16 = blens;
						int num140 = index;
						int[] array17 = border;
						index = num140 + 1;
						int num141 = array17.Length;
						array16[array17[num140]] = 0;
					}
					while (index < 19);
				}
				int[] array18 = bb;
				array18[0] = 7;
				num73 = inftree.inflate_trees_bits(blens, array18, tb, hufts, _codec);
				if (num73 == 0)
				{
					index = 0;
					mode = InflateBlockMode.DTREE;
					num72 = 0;
					goto IL_1dff;
				}
				if (num73 == -3)
				{
					blens = null;
					mode = InflateBlockMode.BAD;
				}
				codec4 = _codec;
				bitk = num5;
				bitb = num6;
				nextIn = codec4.NextIn;
				totalBytesIn = codec4.TotalBytesIn;
				codec4.NextIn = num;
				codec4.AvailableBytesIn = num2;
				codec4.TotalBytesIn = totalBytesIn + (num - nextIn);
				num15 = num73;
				writeAt = num4;
				break;
				IL_18a5:
				if (num82 >= ((int)((uint)table >> 10 << 10) >> 10) + 4)
				{
					goto IL_1c78;
				}
				while (true)
				{
					int num143;
					byte b5;
					if (num5 <= 2)
					{
						if (num2 == 0)
						{
							break;
						}
						ZlibCodec codec15 = _codec;
						long num142 = (uint)num;
						num143 = num5;
						int num144 = 1 - num2;
						int num145 = num;
						while (true)
						{
							b5 = codec15.InputBuffer[(nint)num142];
							if (num143 >= -5)
							{
								break;
							}
							if (num144 + 1 == 1)
							{
								goto IL_1a46;
							}
							num142 = (uint)(num145 + 1);
							num144++;
							num145++;
							num6 = (b5 << num143) | num6;
							num143 += 8;
						}
						num16 = (uint)((b5 << num143) | num6);
						num5 = num143 + 8;
						num2 = 0 - num144;
						num = num145 + 1;
						num14 = (uint)(0 - num144);
						num15 = 0;
					}
					int num139 = (int)(((ulong)num16 >> 3) & 0x1FFFFFFFL) << 3 >> 3;
					int[] array19 = blens;
					int num146 = index;
					int[] array20 = border;
					index = num146 + 1;
					int num147 = array20.Length;
					array19[array20[num146]] = (int)(num16 & 7L);
					int num148 = table;
					num82 = index;
					if (num82 < ((int)((uint)num148 >> 10 << 10) >> 10) + 4)
					{
						num5 += -3;
						num16 = (uint)num139;
						num6 = num139;
						continue;
					}
					num5 += -3;
					num6 = num139;
					goto IL_1c78;
					IL_1a46:
					num6 = (b5 << num143) | num6;
					num15 = 0;
					break;
				}
				goto IL_3f4c;
				IL_335c:
				ZlibCodec codec16;
				int nextIn7;
				long totalBytesIn7;
				if (num2 != 0)
				{
					if (num7 == 0)
					{
						if (num4 == end)
						{
							int num149 = readAt;
							if (num149 != 0)
							{
								if (((num149 <= 0) ? num4 : (num149 + -1)) != 0)
								{
									num7 = ((num149 <= 0) ? num4 : (num149 + -1));
									num4 = 0;
									goto IL_36ba;
								}
								num4 = 0;
							}
						}
						writeAt = num4;
						num15 = Flush(num15);
						int num150 = readAt;
						int num151 = writeAt;
						int num152;
						int num153;
						if (num150 > num151)
						{
							num152 = end;
							num153 = num150 + ~num151;
						}
						else
						{
							num152 = end;
							num153 = num152 - num151;
						}
						if ((((num150 == 0) | (num151 != num152)) ? num153 : ((num150 <= 0) ? num152 : (num150 + -1))) == 0)
						{
							codec16 = _codec;
							bitk = num5;
							bitb = num6;
							nextIn7 = codec16.NextIn;
							totalBytesIn7 = codec16.TotalBytesIn;
							codec16.AvailableBytesIn = num2;
							num4 = (((num150 == 0) | (num151 != num152)) ? num151 : 0);
							codec16.NextIn = num;
							codec16.TotalBytesIn = totalBytesIn7 + (num - nextIn7);
							writeAt = num4;
							break;
						}
						int num154 = (((num150 == 0) | (num151 != num152)) ? num151 : 0);
						num7 = (((num150 == 0) | (num151 != num152)) ? num153 : ((num150 <= 0) ? num152 : (num150 + -1)));
						num4 = num154;
					}
					goto IL_36ba;
				}
				codec16 = _codec;
				bitk = num5;
				bitb = num6;
				nextIn7 = codec16.NextIn;
				totalBytesIn7 = codec16.TotalBytesIn;
				codec16.AvailableBytesIn = 0;
				codec16.NextIn = num;
				codec16.TotalBytesIn = totalBytesIn7 + (num - nextIn7);
				writeAt = num4;
				break;
				IL_30cd:
				codec4 = _codec;
				bitk = num5;
				bitb = num6;
				nextIn = codec4.NextIn;
				totalBytesIn = codec4.TotalBytesIn;
				codec4.NextIn = num;
				codec4.AvailableBytesIn = num2;
				num73 = 1;
				codec4.TotalBytesIn = totalBytesIn + (num - nextIn);
				num15 = num73;
				writeAt = num4;
				break;
				IL_0d29:
				int num160 = (int)(((ulong)num16 >> 3) & 0x1FFFFFFFL) << 3 >> 3;
				int num161 = (int)(((uint)num160 >> 30) & 1);
				int num162 = num5 + -3;
				ulong num163 = (uint)num160;
				ushort num164 = (ushort)((uint)num160 >> 16);
				ulong num165 = (uint)(num5 + -3);
				flag32 = num161 != 0;
				num13 = (long)num165;
				num12 = num164;
				num16 = (long)num163;
				num6 = num160;
				num5 = num162;
				inflateBlockMode = InflateBlockMode.TABLE;
				IL_132a:
				mode = inflateBlockMode;
				flag21 = flag20;
				flag20 = flag19;
				flag19 = flag18;
				flag18 = flag17;
				flag17 = flag16;
				flag16 = flag15;
				flag15 = flag14;
				flag14 = flag13;
				flag13 = flag12;
				flag12 = flag11;
				flag11 = flag32;
				goto IL_1392;
				IL_2cbb:
				ZlibCodec codec19 = _codec;
				bitk = num5;
				bitb = num6;
				int nextIn8 = codec19.NextIn;
				long totalBytesIn8 = codec19.TotalBytesIn;
				codec19.NextIn = num;
				codec19.AvailableBytesIn = num2;
				codec19.TotalBytesIn = totalBytesIn8 + (num - nextIn8);
				InflateCodes inflateCodes3 = codes;
				writeAt = num4;
				num15 = inflateCodes3.Process(this, num15);
				if (num15 != 1)
				{
					break;
				}
				ZlibCodec codec20 = _codec;
				int num166 = readAt;
				num4 = writeAt;
				num7 = ((num166 <= num4) ? (end - num4) : (num166 + ~num4));
				num = codec20.NextIn;
				num2 = codec20.AvailableBytesIn;
				int num167 = last;
				num5 = bitk;
				num6 = bitb;
				if (num167 == 0)
				{
					mode = InflateBlockMode.TYPE;
					bool flag33 = (num6 & 1) != 0;
					ulong num168 = (uint)num6;
					ulong num169 = (uint)num2;
					ulong num170 = (uint)num5;
					ushort num171 = (ushort)((uint)num6 >> 16);
					bool flag34 = (((uint)num6 >> 3) & 1) != 0;
					bool flag35 = (((uint)num6 >> 6) & 1) != 0;
					bool flag36 = (((uint)num6 >> 9) & 1) != 0;
					bool flag37 = (((uint)num6 >> 12) & 1) != 0;
					bool flag38 = (((uint)num6 >> 15) & 1) != 0;
					bool flag39 = (((uint)num6 >> 18) & 1) != 0;
					bool flag40 = (((uint)num6 >> 21) & 1) != 0;
					bool flag41 = (((uint)num6 >> 24) & 1) != 0;
					bool flag42 = (((uint)num6 >> 27) & 1) != 0;
					flag11 = (((uint)num6 >> 30) & 1) != 0;
					flag12 = flag42;
					flag13 = flag41;
					flag14 = flag40;
					flag15 = flag39;
					flag16 = flag38;
					flag17 = flag37;
					flag18 = flag36;
					flag19 = flag35;
					flag20 = flag34;
					num12 = num171;
					num13 = (long)num170;
					num14 = (long)num169;
					num15 = 0;
					num16 = (long)num168;
					flag21 = flag33;
					continue;
				}
				mode = InflateBlockMode.DRY;
				num15 = 0;
				goto IL_3072;
				continue;
				end_IL_02b2:
				break;
			}
			return Flush(num15);
		}

		internal void Free()
		{
			uint num = Reset();
			window = null;
			hufts = null;
		}

		internal int Flush(int r)
		{
			int num = 0;
			int num2 = r;
			while (true)
			{
				int num3;
				int num4;
				if (num != 0)
				{
					num3 = readAt;
					num4 = writeAt;
				}
				else
				{
					num3 = readAt;
					num4 = ((num3 <= writeAt) ? writeAt : end);
				}
				if (num4 - num3 == 0)
				{
					break;
				}
				ZlibCodec codec = _codec;
				int availableBytesOut = codec.AvailableBytesOut;
				long totalBytesOut = codec.TotalBytesOut;
				codec.AvailableBytesOut = availableBytesOut - ((num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut);
				codec.TotalBytesOut = totalBytesOut + ((num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut);
				if (checkfn != null)
				{
					codec._Adler32 = (check = Adler.Adler32(check, window, num3, (num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut));
					codec = _codec;
				}
				global::System.Array.Copy(window, readAt, codec.OutputBuffer, codec.NextOut, (num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut);
				ZlibCodec codec2 = _codec;
				codec2.NextOut += ((num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut);
				int num5 = end;
				int num6 = readAt;
				readAt = num6 + ((num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut);
				if (num6 + ((num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut) == num5 && num == 0)
				{
					int num7 = writeAt;
					readAt = 0;
					if (num7 == num6 + ((num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut))
					{
						writeAt = 0;
					}
				}
				else
				{
					num++;
				}
				if (num < 1)
				{
					int num8 = num + 1;
					num2 = ((((num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut) == 0 || num2 != -5) ? num2 : 0);
					num = num8;
					continue;
				}
				return (((num4 - num3 <= availableBytesOut) ? (num4 - num3) : availableBytesOut) == 0 || num2 != -5) ? num2 : 0;
			}
			return (num2 != -5) ? num2 : 0;
		}
	}
}
