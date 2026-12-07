using System;

namespace Ionic.Zlib
{
	public sealed class Adler
	{
		private static readonly uint BASE = 65521u;

		private static readonly int NMAX = 5552;

		public static uint Adler32(uint adler, byte[] buf, int index, int len)
		{
			if (buf != null)
			{
				if (len >= 1)
				{
					int num = len;
					int num2 = index;
					long num3 = (uint)index;
					int num4 = (int)(adler & 0xFFFF);
					int num5 = (int)(adler >> 16);
					uint bASE;
					while (true)
					{
						int num6 = ((num >= NMAX) ? NMAX : num);
						int num27;
						if (num6 >= 16)
						{
							int num7 = buf.Length;
							int num8 = 0;
							int num9 = num6 + 16;
							int num25;
							int num26;
							while (true)
							{
								if ((uint)(num2 + num8) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 1) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 2) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 3) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 4) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 5) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 6) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 7) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 8) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 9) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 10) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 11) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 12) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 13) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 14) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num2 + num8 + 15) >= (uint)num7)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								int num10 = num4 + buf[num2 + num8];
								int num11 = num10 + buf[num2 + num8 + 1];
								int num12 = num11 + buf[num2 + num8 + 2];
								int num13 = num12 + buf[num2 + num8 + 3];
								int num14 = num13 + buf[num2 + num8 + 4];
								int num15 = num14 + buf[num2 + num8 + 5];
								int num16 = num15 + buf[num2 + num8 + 6];
								int num17 = num16 + buf[num2 + num8 + 7];
								int num18 = num17 + buf[num2 + num8 + 8];
								int num19 = num18 + buf[num2 + num8 + 9];
								int num20 = num19 + buf[num2 + num8 + 10];
								int num21 = num20 + buf[num2 + num8 + 11];
								int num22 = num21 + buf[num2 + num8 + 12];
								int num23 = num22 + buf[num2 + num8 + 13];
								int num24 = num23 + buf[num2 + num8 + 14];
								num25 = num24 + buf[num2 + num8 + 15];
								num26 = num10 + num5 + num11 + num12 + num13 + num14 + num15 + num16 + num17 + num18 + num19 + num20 + num21 + num22 + num23 + num24 + num25;
								if (num9 + -16 <= 31)
								{
									break;
								}
								num8 += 16;
								num9 += -16;
								num4 = num25;
								num5 = num26;
							}
							if (num6 - (num8 + 16) != 0)
							{
								num3 = (uint)(num2 + (num8 + 16));
								num27 = num6 - (num8 + 16);
								num2 += num8 + 16;
								num4 = num25;
								num5 = num26;
								goto IL_08f8;
							}
							num4 = num25;
							num5 = num26;
							num3 = (uint)(num2 + (num8 + 16));
							num2 += num8 + 16;
						}
						else if (num6 != 0)
						{
							num27 = num6;
							goto IL_08f8;
						}
						IL_09f4:
						bASE = BASE;
						if (num - num6 <= 0)
						{
							break;
						}
						int num28 = num - num6;
						int num29 = num4;
						int num30 = num4;
						uint num31 = bASE;
						uint num32 = (uint)num30;
						int num33 = num29 - (int)(((num31 != 0) ? (num32 / num31) : 0) * bASE);
						int num34 = num5;
						int num35 = num5;
						uint num36 = bASE;
						uint num37 = (uint)num35;
						num5 = num34 - (int)(((num36 != 0) ? (num37 / num36) : 0) * bASE);
						num4 = num33;
						num = num28;
						continue;
						IL_08f8:
						int num38 = num27;
						int num39 = num2;
						byte b;
						while (true)
						{
							b = buf[(nint)num3];
							if (num38 == 1)
							{
								break;
							}
							num3 = (uint)(num39 + 1);
							num38 += -1;
							num39++;
							num5 = num4 + b + num5;
							num4 += b;
						}
						num5 = num4 + b + num5;
						num4 += b;
						num3 = (uint)(num27 + num2);
						num2 = num27 + num2;
						goto IL_09f4;
					}
					int num40 = num4;
					int num41 = num4;
					uint num42 = bASE;
					uint num43 = (uint)num41;
					int num44 = num40 - (int)(((num42 != 0) ? (num43 / num42) : 0) * bASE);
					int num45 = num5;
					int num46 = num5;
					uint num47 = bASE;
					uint num48 = (uint)num46;
					return (uint)(num44 | (((num45 - (int)(((num47 != 0) ? (num48 / num47) : 0) * bASE)) & 0xFFFF) << 16));
				}
				return (adler & 0xFFFF) | (((adler >> 16) & 0xFFFF) << 16);
			}
			return 1u;
		}
	}
}
