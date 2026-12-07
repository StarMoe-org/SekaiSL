using System;

namespace Ionic.Zlib
{
	internal sealed class InflateCodes
	{
		private const int START = 0;

		private const int LEN = 1;

		private const int LENEXT = 2;

		private const int DIST = 3;

		private const int DISTEXT = 4;

		private const int COPY = 5;

		private const int LIT = 6;

		private const int WASH = 7;

		private const int END = 8;

		private const int BADCODE = 9;

		internal int mode;

		internal int len;

		internal int[] tree;

		internal int tree_index;

		internal int need;

		internal int lit;

		internal int bitsToGet;

		internal int dist;

		internal byte lbits;

		internal byte dbits;

		internal int[] ltree;

		internal int ltree_index;

		internal int[] dtree;

		internal int dtree_index;

		internal InflateCodes()
		{
		}

		internal void Init(int bl, int bd, int[] tl, int tl_index, int[] td, int td_index)
		{
			mode = 0;
			lbits = (byte)(bl & 0xFF);
			dbits = (byte)(bd & 0xFF);
			ltree = tl;
			ltree_index = tl_index;
			dtree = td;
			tree = null;
			dtree_index = td_index;
		}

		internal int Process(InflateBlocks blocks, int r)
		{
			int[] array2 = default;
			int num37 = default;
			int num36 = default;
			int num35 = default;
			int bitb = default;
			int bitk = default;
			string message = default;
			ZlibCodec codec = blocks._codec;
			int readAt = blocks.readAt;
			int num = blocks.writeAt;
			int num2 = codec.NextIn;
			int num3 = codec.AvailableBytesIn;
			int num4 = blocks.bitk;
			int num5 = blocks.bitb;
			int num6 = ((readAt <= num) ? (blocks.end - num) : (readAt + ~num));
			int num7 = r;
			long num8 = (uint)num;
			long num9 = (uint)num3;
			while (true)
			{
				int num10 = mode;
				int num12;
				if ((uint)num10 <= 9u)
				{
					int num25;
					int num30;
					int num31;
					int num38;
					int num43;
					int num44;
					byte b5;
					int[] array3;
					switch (num10)
					{
					case 9:
						break;
					case 7:
						goto IL_01e5;
					case 8:
						goto IL_02c2;
					case 6:
						if (num6 == 0)
						{
							if (num == blocks.end)
							{
								int readAt5 = blocks.readAt;
								if (readAt5 != 0)
								{
									if (((readAt5 <= 0) ? num : (readAt5 + -1)) != 0)
									{
										num6 = ((readAt5 <= 0) ? num : (readAt5 + -1));
										num8 = 0L;
										num = 0;
										goto IL_0766;
									}
									num = 0;
								}
							}
							blocks.writeAt = num;
							num7 = blocks.Flush(num7);
							int readAt6 = blocks.readAt;
							int writeAt2 = blocks.writeAt;
							int end4;
							int num32;
							if (readAt6 > writeAt2)
							{
								end4 = blocks.end;
								num32 = readAt6 + ~writeAt2;
							}
							else
							{
								end4 = blocks.end;
								num32 = end4 - writeAt2;
							}
							if ((((readAt6 == 0) | (writeAt2 != end4)) ? num32 : ((readAt6 <= 0) ? end4 : (readAt6 + -1))) == 0)
							{
								num = (((readAt6 == 0) | (writeAt2 != end4)) ? writeAt2 : 0);
								goto IL_0edb;
							}
							int num33 = (((readAt6 == 0) | (writeAt2 != end4)) ? writeAt2 : 0);
							long num34 = ((!((readAt6 == 0) | (writeAt2 != end4))) ? 0L : ((uint)writeAt2));
							num6 = (((readAt6 == 0) | (writeAt2 != end4)) ? num32 : ((readAt6 <= 0) ? end4 : (readAt6 + -1)));
							num8 = num34;
							num = num33;
						}
						goto IL_0766;
					case 5:
						num12 = dist;
						goto IL_0a90;
					case 4:
						num25 = bitsToGet;
						if (num4 < num25)
						{
							if (num3 == 0)
							{
								goto IL_1c6f;
							}
							byte[] inputBuffer = codec.InputBuffer;
							long num26 = (uint)num2;
							int num27 = num4;
							int num28 = 1 - num3;
							int num29 = num2;
							byte b3;
							while (true)
							{
								b3 = inputBuffer[(nint)num26];
								if (num27 + 8 >= num25)
								{
									break;
								}
								if (num28 + 1 == 1)
								{
									num5 = (b3 << num27) | num5;
									num7 = 0;
									goto IL_1c6f;
								}
								num26 = (uint)(num29 + 1);
								num28++;
								num29++;
								num5 = (b3 << num27) | num5;
								num27 += 8;
							}
							num5 = (b3 << num27) | num5;
							num4 = num27 + 8;
							num2 = num29 + 1;
							num3 = 0 - num28;
							num7 = 0;
						}
						num30 = dist;
						num31 = InternalInflateConstants.InflateMask[num25];
						dist = (num31 & num5) + num30;
						mode = 5;
						num12 = (num31 & num5) + num30;
						num4 -= num25;
						num5 >>= num25;
						num9 = (uint)num3;
						goto IL_0a90;
					case 2:
						num38 = bitsToGet;
						if (num4 < num38)
						{
							if (num3 == 0)
							{
								goto IL_1c6f;
							}
							byte[] inputBuffer2 = codec.InputBuffer;
							long num39 = (uint)num2;
							int num40 = num4;
							int num41 = 1 - num3;
							int num42 = num2;
							byte b4;
							while (true)
							{
								b4 = inputBuffer2[(nint)num39];
								if (num40 + 8 >= num38)
								{
									break;
								}
								if (num41 + 1 == 1)
								{
									num5 = (b4 << num40) | num5;
									num7 = 0;
									goto IL_1c6f;
								}
								num39 = (uint)(num42 + 1);
								num41++;
								num42++;
								num5 = (b4 << num40) | num5;
								num40 += 8;
							}
							num5 = (b4 << num40) | num5;
							num4 = num40 + 8;
							num3 = 0 - num41;
							num2 = num42 + 1;
							num7 = 0;
						}
						num43 = len;
						num44 = InternalInflateConstants.InflateMask[num38];
						b5 = dbits;
						array3 = dtree;
						need = b5;
						len = (num44 & num5) + num43;
						tree = array3;
						tree_index = dtree_index;
						mode = 3;
						num4 -= num38;
						num5 >>= num38;
						num9 = (uint)num3;
						goto IL_1371;
					case 3:
						goto IL_1371;
					default:
						goto IL_17e4;
					case 1:
						goto IL_1a7d;
					}
					blocks.bitk = num4;
					blocks.bitb = num5;
					int nextIn = codec.NextIn;
					long totalBytesIn = codec.TotalBytesIn;
					codec.NextIn = num2;
					codec.AvailableBytesIn = num3;
					codec.TotalBytesIn = totalBytesIn + (num2 - nextIn);
					blocks.writeAt = num;
					num7 = -3;
					break;
				}
				blocks.bitk = num4;
				blocks.bitb = num5;
				int nextIn2 = codec.NextIn;
				long totalBytesIn2 = codec.TotalBytesIn;
				codec.NextIn = num2;
				num7 = -2;
				codec.AvailableBytesIn = num3;
				goto IL_22d6;
				IL_17e4:
				if (num6 >= 258 && num3 >= 10)
				{
					blocks.bitk = num4;
					blocks.bitb = num5;
					int nextIn3 = codec.NextIn;
					long totalBytesIn3 = codec.TotalBytesIn;
					codec.NextIn = num2;
					codec.AvailableBytesIn = num3;
					codec.TotalBytesIn = totalBytesIn3 + (num2 - nextIn3);
					blocks.writeAt = num;
					num7 = InflateFast(lbits, dbits, ltree, ltree_index, dtree, dtree_index, blocks, codec);
					int readAt2 = blocks.readAt;
					num = blocks.writeAt;
					num6 = ((readAt2 <= num) ? (blocks.end - num) : (readAt2 + ~num));
					num2 = codec.NextIn;
					num3 = codec.AvailableBytesIn;
					num4 = blocks.bitk;
					num5 = blocks.bitb;
					if (num7 != 0)
					{
						mode = ((num7 != 1) ? 9 : 7);
						num8 = (uint)num;
						num9 = (uint)num3;
						continue;
					}
					num9 = (uint)num3;
					num7 = 0;
					num8 = (uint)num;
				}
				byte b2 = lbits;
				int[] array = ltree;
				need = b2;
				tree = array;
				tree_index = ltree_index;
				mode = 1;
				goto IL_1a7d;
				IL_0a90:
				int num13;
				long num14;
				if (num - num12 >= 0)
				{
					num13 = num - num12;
					num14 = (uint)(num - num12);
				}
				else
				{
					int end = blocks.end;
					int num15 = num - num12;
					while (num15 + end < 0)
					{
						num15 += end;
					}
					num13 = num15 + end;
					num14 = (uint)(num15 + end);
				}
				if (len == 0)
				{
					goto IL_10af;
				}
				int readAt4;
				int writeAt;
				int end2;
				while (true)
				{
					if (num6 == 0)
					{
						if (num == blocks.end)
						{
							int readAt3 = blocks.readAt;
							if (readAt3 != 0)
							{
								if (((readAt3 <= 0) ? num : (readAt3 + -1)) != 0)
								{
									num6 = ((readAt3 <= 0) ? num : (readAt3 + -1));
									num8 = 0L;
									num = 0;
									goto IL_0f22;
								}
								num = 0;
							}
						}
						blocks.writeAt = num;
						num7 = blocks.Flush(num7);
						readAt4 = blocks.readAt;
						writeAt = blocks.writeAt;
						int num16;
						if (readAt4 > writeAt)
						{
							end2 = blocks.end;
							num16 = readAt4 + ~writeAt;
						}
						else
						{
							end2 = blocks.end;
							num16 = end2 - writeAt;
						}
						if ((((readAt4 == 0) | (writeAt != end2)) ? num16 : ((readAt4 <= 0) ? end2 : (readAt4 + -1))) == 0)
						{
							break;
						}
						int num17 = (((readAt4 == 0) | (writeAt != end2)) ? writeAt : 0);
						long num18 = ((!((readAt4 == 0) | (writeAt != end2))) ? 0L : ((uint)writeAt));
						num6 = (((readAt4 == 0) | (writeAt != end2)) ? num16 : ((readAt4 <= 0) ? end2 : (readAt4 + -1)));
						num8 = num18;
						num = num17;
					}
					IL_0f22:
					byte[] window = blocks.window;
					int num19 = window.Length;
					if ((uint)num13 >= (uint)num19)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num >= (uint)num19)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					window[(nint)num8] = window[(nint)num14];
					int end3 = blocks.end;
					int num20 = len;
					len = num20 + -1;
					if (num20 == 1)
					{
						num++;
						num6 += -1;
						goto IL_10af;
					}
					int num21 = num6 + -1;
					int num22 = num + 1;
					int num23 = ((num13 + 1 != end3) ? (num13 + 1) : 0);
					long num24 = ((num13 + 1 != end3) ? ((uint)(num13 + 1)) : 0L);
					num8 = (uint)(num + 1);
					num14 = num24;
					num13 = num23;
					num = num22;
					num6 = num21;
				}
				num = (((readAt4 == 0) | (writeAt != end2)) ? writeAt : 0);
				goto IL_0edb;
				IL_2081:
				codec.Message = message;
				blocks.bitk = bitk;
				blocks.bitb = bitb;
				int nextIn4 = codec.NextIn;
				long totalBytesIn4 = codec.TotalBytesIn;
				codec.NextIn = num2;
				codec.AvailableBytesIn = num3;
				codec.TotalBytesIn = totalBytesIn4 + (num2 - nextIn4);
				blocks.writeAt = num;
				num7 = -3;
				break;
				IL_22d6:
				codec.TotalBytesIn = totalBytesIn2 + (num2 - nextIn2);
				blocks.writeAt = num;
				break;
				IL_1f0f:
				need = num35;
				if ((uint)(num36 + 2) >= (uint)num37)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				tree_index = array2[num36 + 2] + ((int)((ulong)(num36 * 1431655766L) >> 32) + (int)((ulong)(num36 * 1431655766L) >> 63));
				continue;
				IL_1c6f:
				blocks.bitk = num4 + ((int)(num9 & 0x1FFFFFFFL) << 3);
				blocks.bitb = num5;
				int nextIn5 = codec.NextIn;
				long totalBytesIn5 = codec.TotalBytesIn;
				codec.NextIn = num3 + num2;
				codec.AvailableBytesIn = 0;
				codec.TotalBytesIn = totalBytesIn5 + (num3 + num2 - nextIn5);
				blocks.writeAt = num;
				break;
				IL_1a7d:
				int num45 = need;
				if (num4 < num45)
				{
					if (num3 == 0)
					{
						goto IL_1c6f;
					}
					byte[] inputBuffer3 = codec.InputBuffer;
					long num46 = (uint)num2;
					int num47 = num4;
					int num48 = 1 - num3;
					int num49 = num2;
					byte b6;
					while (true)
					{
						b6 = inputBuffer3[(nint)num46];
						if (num47 + 8 >= num45)
						{
							break;
						}
						if (num48 + 1 == 1)
						{
							num5 = (b6 << num47) | num5;
							num7 = 0;
							goto IL_1c6f;
						}
						num46 = (uint)(num49 + 1);
						num48++;
						num49++;
						num5 = (b6 << num47) | num5;
						num47 += 8;
					}
					num5 = (b6 << num47) | num5;
					num4 = num47 + 8;
					num2 = num49 + 1;
					num3 = 0 - num48;
					num7 = 0;
				}
				int num50 = tree_index;
				int[] inflateMask = InternalInflateConstants.InflateMask;
				int num51 = inflateMask.Length;
				array2 = tree;
				int num52 = ((inflateMask[num45] & num5) + num50) * 3;
				int num53 = num52 + 1;
				num37 = array2.Length;
				if ((uint)num53 >= (uint)num37)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num52 >= (uint)num37)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num54 = array2[num53];
				num35 = array2[num52];
				if (num35 != 0)
				{
					if ((((uint)num35 >> 4) & 1) << 4 == 0)
					{
						if ((((uint)num35 >> 6) & 1) << 6 == 0)
						{
							num36 = num52;
							num4 -= num54;
							num5 >>= num54;
							num9 = (uint)num3;
							goto IL_1f0f;
						}
						if ((((uint)num35 >> 5) & 1) << 5 != 0)
						{
							mode = 7;
							num4 -= num54;
							num5 >>= num54;
							num9 = (uint)num3;
							continue;
						}
						mode = 9;
						int num55 = num4 - num54;
						bitb = num5 >> num54;
						bitk = num55;
						message = "invalid literal/length code";
						goto IL_2081;
					}
					num52 += 2;
					bitsToGet = num35 & 0xF;
					int num56 = array2[num52];
					mode = 2;
					len = num56;
					num4 -= num54;
					num5 >>= num54;
					num9 = (uint)num3;
					continue;
				}
				int num57 = array2[num52 + 2];
				mode = 6;
				lit = num57;
				num4 -= num54;
				num5 >>= num54;
				num9 = (uint)num3;
				continue;
				IL_10af:
				mode = 0;
				num8 = (uint)num;
				continue;
				IL_0766:
				byte[] window2 = blocks.window;
				if ((uint)num >= (uint)window2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				window2[(nint)num8] = (byte)(lit & 0xFF);
				mode = 0;
				num7 = 0;
				num6 += -1;
				num8 = (uint)(num + 1);
				num++;
				continue;
				IL_1371:
				int num58 = need;
				if (num4 < num58)
				{
					if (num3 == 0)
					{
						goto IL_1c6f;
					}
					byte[] inputBuffer4 = codec.InputBuffer;
					long num59 = (uint)num2;
					int num11 = num4;
					int num60 = 1 - num3;
					int num61 = num2;
					byte b;
					while (true)
					{
						b = inputBuffer4[(nint)num59];
						if (num11 + 8 >= num58)
						{
							break;
						}
						if (num60 + 1 == 1)
						{
							num5 = (b << num11) | num5;
							num7 = 0;
							goto IL_1c6f;
						}
						num59 = (uint)(num61 + 1);
						num60++;
						num61++;
						num5 = (b << num11) | num5;
						num11 += 8;
					}
					num5 = (b << num11) | num5;
					num4 = num11 + 8;
					num2 = num61 + 1;
					num3 = 0 - num60;
					num7 = 0;
				}
				int num62 = tree_index;
				int[] inflateMask2 = InternalInflateConstants.InflateMask;
				int num63 = inflateMask2.Length;
				array2 = tree;
				int num64 = ((inflateMask2[num58] & num5) + num62) * 3;
				int num65 = num64 + 1;
				num37 = array2.Length;
				if ((uint)num65 >= (uint)num37)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num64 >= (uint)num37)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num66 = array2[num65];
				num35 = array2[num64];
				if ((((uint)num35 >> 4) & 1) << 4 == 0)
				{
					if ((((uint)num35 >> 6) & 1) << 6 == 0)
					{
						num36 = num64;
						num4 -= num66;
						num5 >>= num66;
						num9 = (uint)num3;
						goto IL_1f0f;
					}
					mode = 9;
					int num67 = num4 - num66;
					bitb = num5 >> num66;
					bitk = num67;
					message = "invalid distance code";
					goto IL_2081;
				}
				bitsToGet = num35 & 0xF;
				int num68 = array2[num64 + 2];
				mode = 4;
				dist = num68;
				num4 -= num66;
				num5 >>= num66;
				num9 = (uint)num3;
				continue;
				IL_0edb:
				blocks.bitk = num4;
				blocks.bitb = num5;
				nextIn2 = codec.NextIn;
				totalBytesIn2 = codec.TotalBytesIn;
				codec.NextIn = num2;
				codec.AvailableBytesIn = num3;
				codec.TotalBytesIn = totalBytesIn2 + (num2 - nextIn2);
				blocks.writeAt = num;
				break;
				IL_02c2:
				blocks.bitk = num4;
				blocks.bitb = num5;
				nextIn2 = codec.NextIn;
				totalBytesIn2 = codec.TotalBytesIn;
				codec.NextIn = num2;
				codec.AvailableBytesIn = num3;
				num7 = 1;
				goto IL_22d6;
				IL_01e5:
				blocks.writeAt = num;
				num7 = blocks.Flush(num7);
				int readAt7 = blocks.readAt;
				num = blocks.writeAt;
				if (readAt7 == num)
				{
					mode = 8;
					int num69 = ((num4 >= 8) ? (num4 + -8) : num4);
					int num70 = num2 - (((num4 > 7) ? 1 : 0) & 1);
					num3 = ((num4 > 7) ? (num3 + 1) : num3);
					num2 = num70;
					num4 = num69;
					goto IL_02c2;
				}
				blocks.bitk = ((num4 >= 8) ? (num4 + -8) : num4);
				blocks.bitb = num5;
				int nextIn6 = codec.NextIn;
				long totalBytesIn6 = codec.TotalBytesIn;
				codec.NextIn = num2 - (((num4 > 7) ? 1 : 0) & 1);
				codec.AvailableBytesIn = ((num4 > 7) ? (num3 + 1) : num3);
				codec.TotalBytesIn = totalBytesIn6 + (num2 - (((num4 > 7) ? 1 : 0) & 1) - nextIn6);
				break;
			}
			return blocks.Flush(num7);
		}

		internal int InflateFast(int bl, int bd, int[] tl, int tl_index, int[] td, int td_index, InflateBlocks s, ZlibCodec z)
		{
			int readAt = s.readAt;
			int num = s.writeAt;
			int num2 = ((readAt <= num) ? (s.end - num) : (readAt + ~num));
			int num3 = z.NextIn;
			int num4 = z.AvailableBytesIn;
			int num5 = s.bitk;
			int num6 = s.bitb;
			int[] inflateMask = InternalInflateConstants.InflateMask;
			int num7 = inflateMask.Length;
			if ((uint)bl >= (uint)num7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)bd >= (uint)num7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num8 = inflateMask[bl];
			int num9 = inflateMask[bd];
			long num10 = (uint)num;
			long num11 = (uint)num3;
			while (true)
			{
				long num12;
				if (num5 <= 19)
				{
					byte[] inputBuffer = z.InputBuffer;
					byte b;
					while (true)
					{
						b = inputBuffer[(nint)num11];
						if (num5 >= 12)
						{
							break;
						}
						num11 = (uint)(num3 + 1);
						num3++;
						num6 = (b << num5) | num6;
						num5 += 8;
						num4 += -1;
					}
					num6 = (b << num5) | num6;
					num5 += 8;
					num12 = (uint)(num3 + 1);
					num4 += -1;
					num3++;
				}
				else
				{
					num12 = (uint)num3;
				}
				int num13 = tl.Length;
				int num14 = num6 & num8;
				while (true)
				{
					int num15 = (num14 + tl_index) * 3;
					int num16 = tl[num15];
					int result;
					int availableBytesIn2;
					int num26;
					long num27;
					long num94;
					if (num16 != 0)
					{
						int num17 = tl[num15 + 1];
						if ((((uint)num16 >> 4) & 1) << 4 == 0)
						{
							if ((((uint)num16 >> 6) & 1) << 6 == 0)
							{
								int num18 = num6 >> num17;
								int num19 = tl[(num14 + tl_index) * 3 + 2];
								int num20 = InternalInflateConstants.InflateMask[num16];
								num13 = tl.Length;
								num14 = num19 + num14 + (num20 & num18);
								num5 -= num17;
								num6 = num18;
								continue;
							}
							int availableBytesIn;
							if ((((uint)num16 >> 5) & 1) << 5 == 0)
							{
								z.Message = "invalid literal/length code";
								availableBytesIn = z.AvailableBytesIn;
								result = -3;
							}
							else
							{
								availableBytesIn = z.AvailableBytesIn;
								result = 1;
							}
							int num21 = num6 >> num17;
							int num22 = (num14 + tl_index) * 3 + 1;
							int num23 = num5 - num17;
							ulong num24 = (((int)((uint)(num5 - tl[num22]) >> 3 << 3) >> 3 >= availableBytesIn - num4) ? ((uint)(availableBytesIn - num4)) : ((uint)((int)((uint)(num5 - tl[num22]) >> 3 << 3) >> 3)));
							int num25 = num3 - (((int)((uint)(num5 - tl[num22]) >> 3 << 3) >> 3 >= availableBytesIn - num4) ? (availableBytesIn - num4) : ((int)((uint)(num5 - tl[num22]) >> 3 << 3) >> 3));
							availableBytesIn2 = (((int)((uint)(num5 - tl[num22]) >> 3 << 3) >> 3 >= availableBytesIn - num4) ? (availableBytesIn - num4) : ((int)((uint)(num5 - tl[num22]) >> 3 << 3) >> 3)) + num4;
							num26 = num25;
							num6 = num21;
							num27 = (long)num24;
							num5 = num23;
							goto IL_1e6a;
						}
						int num28 = tl[(num14 + tl_index) * 3 + 2];
						int[] inflateMask2 = InternalInflateConstants.InflateMask;
						if ((uint)(num16 & 0xF) >= (uint)inflateMask2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num29 = inflateMask2[(uint)(num16 & 0xF)];
						int num33;
						int num34;
						long num35;
						if (num5 - num17 - (num16 & 0xF) <= 14)
						{
							int num30 = num6 >> num17;
							byte[] inputBuffer2 = z.InputBuffer;
							int num31 = num5 - num17 - (num16 & 0xF);
							int num32 = num30 >> (num16 & 0xF);
							byte b2;
							while (true)
							{
								b2 = inputBuffer2[(nint)num12];
								if (num31 >= 7)
								{
									break;
								}
								num12 = (uint)(num3 + 1);
								num3++;
								num32 = (b2 << num31) | num32;
								num31 += 8;
								num4 += -1;
							}
							num33 = (b2 << num31) | num32;
							num34 = num31 + 8;
							num35 = (uint)(num3 + 1);
							num4 += -1;
							num3++;
						}
						else
						{
							num33 = num6 >> num17 >> (num16 & 0xF);
							num34 = num5 - num17 - (num16 & 0xF);
							num35 = (uint)num3;
						}
						int num36 = ((num33 & num9) + td_index) * 3;
						if ((uint)num36 >= (uint)td.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num37 = num36;
						long num38 = (uint)num36;
						int num39 = num33 & num9;
						int num40;
						int num41;
						while (true)
						{
							num40 = td[num37 + 1];
							num41 = td[(nint)num38];
							if ((((uint)num41 >> 4) & 1) << 4 != 0)
							{
								break;
							}
							if ((((uint)num41 >> 6) & 1) << 6 != 0)
							{
								int num113 = (int)((uint)(num34 - num40) >> 3 << 3) >> 3;
								z.Message = "invalid distance code";
								int availableBytesIn4 = z.AvailableBytesIn;
								int num114 = num34 - num40;
								ulong num115 = ((num113 >= availableBytesIn4 - num4) ? ((uint)(availableBytesIn4 - num4)) : ((uint)num113));
								int num116 = num33 >> num40;
								int num117 = num3 - ((num113 >= availableBytesIn4 - num4) ? (availableBytesIn4 - num4) : num113);
								int num118 = ((num113 >= availableBytesIn4 - num4) ? (availableBytesIn4 - num4) : num113) + num4;
								result = -3;
								availableBytesIn2 = num118;
								num26 = num117;
								num6 = num116;
								num27 = (long)num115;
								num5 = num114;
								goto IL_1e6a;
							}
							int num42 = td[num37 + 2] + num39 + (InternalInflateConstants.InflateMask[num41] & (num33 >> num40));
							int num43 = (num42 + td_index) * 3;
							if ((uint)num43 >= (uint)td.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num37 = num43;
							num38 = (uint)num43;
							num39 = num42;
							num33 >>= num40;
							num34 -= num40;
						}
						int num46;
						int num47;
						if (num34 - num40 < (num41 & 0xF))
						{
							byte[] inputBuffer3 = z.InputBuffer;
							int num44 = num34 - num40;
							int num45 = num33 >> num40;
							byte b3;
							while (true)
							{
								b3 = inputBuffer3[(nint)num35];
								if (num44 + 8 >= (num41 & 0xF))
								{
									break;
								}
								num35 = (uint)(num3 + 1);
								num3++;
								num45 = (b3 << num44) | num45;
								num44 += 8;
								num4 += -1;
							}
							num46 = (b3 << num44) | num45;
							num4 += -1;
							num47 = num44 + 8;
							num11 = (uint)(num3 + 1);
							num3++;
						}
						else
						{
							num46 = num33 >> num40;
							num47 = num34 - num40;
							num11 = (uint)num3;
						}
						int num48 = td[num37 + 2];
						int[] inflateMask3 = InternalInflateConstants.InflateMask;
						if ((uint)(num41 & 0xF) >= (uint)inflateMask3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num49 = inflateMask3[(uint)(num41 & 0xF)];
						int num50 = (num49 & num46) + num48;
						int num65;
						int num66;
						long num67;
						long num68;
						if (num < num50)
						{
							int end = s.end;
							int num51 = 0;
							int num52;
							int num54;
							int num53;
							while (true)
							{
								num52 = num51 + end;
								num53 = (num49 & num46) + num48;
								num54 = end + (num - num53 + num51);
								if (num54 >= 0)
								{
									break;
								}
								num51 = num52;
							}
							int num55 = (num49 & num46) + (num48 + end) - num - num52;
							int num56 = (num29 & (num6 >> num17)) + num28;
							if (num56 > num55)
							{
								num53 -= num52;
								if (num53 >= 1 && num53 < num55)
								{
									int num57 = (num49 & num46) + (num48 + end) - num;
									int num58 = num;
									int num59 = num57;
									int num60;
									int num61;
									while (true)
									{
										num60 = (num49 & num46) + num48;
										num61 = num51 + end;
										int num62 = num61 - num60 + num58;
										byte[] window = s.window;
										int num63 = window.Length;
										if ((uint)num62 >= (uint)num63)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										if ((uint)num58 >= (uint)num63)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										window[(nint)num10] = window[num62];
										if (num61 == num59 + -1)
										{
											break;
										}
										num10 = (uint)(num58 + 1);
										num58++;
										num59 += -1;
									}
									int num64 = num + num28 + (num29 & (num6 >> num17)) - end - num60 + num61;
									num = num58 + 1;
									num65 = 0;
									num66 = num64;
									num67 = 0L;
									num68 = (uint)(num58 + 1);
								}
								else
								{
									int num69 = num29 & (num6 >> num17);
									int num70 = (num49 & num46) + (num48 + end);
									int num71 = num70 - num;
									int num72 = num51 + end;
									num70 -= num72;
									int length = num71 - num72;
									int num73 = (num49 & num46) + num48;
									int num74 = num + num28 + num69 - end - num73 + num72;
									int num75 = num - num73;
									byte[] window2 = s.window;
									global::System.Array.Copy(window2, num75 + num72, window2, num, length);
									num = num70;
									num65 = 0;
									num66 = num74;
									num67 = 0L;
									num68 = (uint)num70;
								}
							}
							else
							{
								num65 = num54;
								num66 = num56;
								num67 = (uint)num54;
								num68 = (uint)num;
							}
						}
						else
						{
							if (num50 == 1)
							{
								int num76 = num - num50;
								int num77 = num76 + 1;
								byte[] window3 = s.window;
								int num78 = window3.Length;
								if ((uint)num76 >= (uint)num78)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num >= (uint)num78)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								window3[(nint)num10] = window3[num76];
								byte[] window4 = s.window;
								int num79 = window4.Length;
								if ((uint)num77 >= (uint)num79)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num + 1) >= (uint)num79)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								window4[num + 1] = window4[num77];
							}
							else
							{
								int sourceIndex = num - num50;
								byte[] window5 = s.window;
								global::System.Array.Copy(window5, sourceIndex, window5, num, 2);
							}
							int num80 = (num14 + tl_index) * 3;
							int num81 = num80 + 2;
							int num82 = num80 + 1;
							int num83 = num - ((num49 & num46) + num48) + 2;
							int num84 = num + 2;
							int num85 = (inflateMask2[(uint)(tl[num80] & 0xF)] & (num6 >> tl[num82])) + tl[num81] + -2;
							ulong num86 = (uint)num83;
							num68 = (uint)(num + 2);
							num67 = (long)num86;
							num66 = num85;
							num65 = num83;
							num = num84;
						}
						if (num - num65 >= 1 && num66 > num - num65)
						{
							while (true)
							{
								byte[] window6 = s.window;
								int num87 = window6.Length;
								if ((uint)num65 >= (uint)num87)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num >= (uint)num87)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								window6[(nint)num68] = window6[(nint)num67];
								if (num66 == 1)
								{
									break;
								}
								num67 = (uint)(num65 + 1);
								num65++;
								num68 = (uint)(num + 1);
								num++;
								num66 += -1;
							}
							int num88 = (num14 + tl_index) * 3;
							int num89 = num2 - ((inflateMask2[(uint)(tl[num88] & 0xF)] & (num6 >> tl[num88 + 1])) + tl[num88 + 2]);
							int num90 = num47 - (num41 & 0xF);
							int num91 = num + 1;
							ulong num92 = (uint)(num + 1);
							ulong num93 = (uint)(num47 - (num41 & 0xF));
							num6 = num46 >> (num41 & 0xF);
							num94 = (long)num93;
							num10 = (long)num92;
							num = num91;
							num5 = num90;
							num2 = num89;
						}
						else
						{
							int num95 = (num14 + tl_index) * 3;
							int num96 = num95 + 2;
							int num97 = num95 + 1;
							byte[] window7 = s.window;
							global::System.Array.Copy(window7, num65, window7, num, num66);
							int num98 = num2 - ((inflateMask2[(uint)(tl[num95] & 0xF)] & (num6 >> tl[num97])) + tl[num96]);
							int num99 = num47 - (num41 & 0xF);
							int num100 = num + num66;
							ulong num101 = (uint)(num + num66);
							ulong num102 = (uint)(num47 - (num41 & 0xF));
							num6 = num46 >> (num41 & 0xF);
							num94 = (long)num102;
							num10 = (long)num101;
							num = num100;
							num5 = num99;
							num2 = num98;
						}
					}
					else
					{
						int num103 = (num14 + tl_index) * 3 + 2;
						num15++;
						if ((uint)num15 >= (uint)num13)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num103 >= (uint)num13)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						byte[] window8 = s.window;
						if ((uint)num >= (uint)window8.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num104 = tl[num15];
						window8[(nint)num10] = (byte)(tl[num103] & 0xFF);
						num2 += -1;
						num10 = (uint)(num + 1);
						num++;
						num94 = (uint)(num5 - num104);
						num5 -= num104;
						num6 >>= num104;
						num11 = (uint)num3;
					}
					if (num2 >= 258)
					{
						if (num4 > 9)
						{
							break;
						}
						int num105 = (int)(((ulong)num94 >> 3) & 0x1FFFFFFFL) << 3 >> 3;
						int availableBytesIn3 = z.AvailableBytesIn;
						ulong num106 = ((num105 >= availableBytesIn3 - num4) ? ((uint)(availableBytesIn3 - num4)) : ((uint)num105));
						int num107 = num3 - ((num105 >= availableBytesIn3 - num4) ? (availableBytesIn3 - num4) : num105);
						int num108 = ((num105 >= availableBytesIn3 - num4) ? (availableBytesIn3 - num4) : num105) + num4;
						result = 0;
						availableBytesIn2 = num108;
						num26 = num107;
						num27 = (long)num106;
					}
					else
					{
						int num109 = (int)(((ulong)num94 >> 3) & 0x1FFFFFFFL) << 3 >> 3;
						int availableBytesIn3 = z.AvailableBytesIn;
						ulong num110 = ((num109 >= availableBytesIn3 - num4) ? ((uint)(availableBytesIn3 - num4)) : ((uint)num109));
						int num111 = num3 - ((num109 >= availableBytesIn3 - num4) ? (availableBytesIn3 - num4) : num109);
						int num112 = ((num109 >= availableBytesIn3 - num4) ? (availableBytesIn3 - num4) : num109) + num4;
						result = 0;
						availableBytesIn2 = num112;
						num26 = num111;
						num27 = (long)num110;
					}
					IL_1e6a:
					s.bitk = num5 - ((int)(num27 & 0x1FFFFFFFL) << 3);
					s.bitb = num6;
					int nextIn = z.NextIn;
					long totalBytesIn = z.TotalBytesIn;
					z.NextIn = num26;
					z.AvailableBytesIn = availableBytesIn2;
					z.TotalBytesIn = totalBytesIn + (num26 - nextIn);
					s.writeAt = num;
					return result;
				}
			}
		}
	}
}
