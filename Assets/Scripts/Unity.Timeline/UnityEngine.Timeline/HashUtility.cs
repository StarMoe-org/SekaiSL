namespace UnityEngine.Timeline
{
	internal static class HashUtility
	{
		public static int CombineHash(this int h1, int h2)
		{
			return (h2 + ((h1 & 0x3FFFFFF) << 6) + ((int)((uint)h1 >> 2 << 2) >> 2) + -1640531527) ^ h1;
		}

		public static int CombineHash(int h1, int h2, int h3)
		{
			int num = h2 + ((h1 & 0x3FFFFFF) << 6) + ((int)((uint)h1 >> 2 << 2) >> 2) + -1640531527;
			return (h3 + ((((((((((h2 & 0x3FFFFFF) + ((h1 & 0xFFFFF) << 6)) & 0x3FFFFFF) + (int)(((uint)h1 >> 2) & 0x3FFFFFF)) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ (h1 & 0x3FFFFFF)) & 0x3FFFFFF) << 6) + ((int)(((((uint)num >> 2) ^ ((uint)h1 >> 2)) & 0x3FFFFFFF) << 2) >> 2) + -1640531527) ^ (num ^ h1);
		}

		public static int CombineHash(int h1, int h2, int h3, int h4)
		{
			int num = ((((((((h2 & 0x3FFFFFF) + ((h1 & 0xFFFFF) << 6)) & 0x3FFFFFF) + (int)(((uint)h1 >> 2) & 0x3FFFFFF)) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ (h1 & 0x3FFFFFF)) & 0x3FFFFFF;
			int num2 = h2 + ((h1 & 0x3FFFFFF) << 6) + ((int)((uint)h1 >> 2 << 2) >> 2) + -1640531527;
			int num3 = (int)((uint)num2 >> 2);
			int num4 = (num3 ^ (int)((uint)h1 >> 2)) & 0x3FFFFFFF;
			int num5 = h3 + (num << 6) + (num4 << 2 >> 2) + -1640531527;
			return (h4 + ((((((((((h3 & 0x3FFFFFF) + ((((((((((h2 & 0xFFFFF) + ((h1 & 0x3FFF) << 6)) & 0xFFFFF) + (int)(((uint)h1 >> 2) & 0xFFFFF)) & 0xFFFFF) + 489913) & 0xFFFFF) ^ (h1 & 0xFFFFF)) & 0xFFFFF) << 6)) & 0x3FFFFFF) + (((num3 & 0x3FFFFFF) ^ (int)(((uint)h1 >> 2) & 0x3FFFFFF)) & 0x3FFFFFF)) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ num) & 0x3FFFFFF) << 6) + ((((int)((uint)num5 >> 2) ^ num4) & 0x3FFFFFFF) << 2 >> 2) + -1640531527) ^ (num5 ^ (num2 ^ h1));
		}

		public static int CombineHash(int h1, int h2, int h3, int h4, int h5)
		{
			int num = ((((((((h2 & 0x3FFFFFF) + ((h1 & 0xFFFFF) << 6)) & 0x3FFFFFF) + (int)(((uint)h1 >> 2) & 0x3FFFFFF)) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ (h1 & 0x3FFFFFF)) & 0x3FFFFFF;
			int num2 = ((((((((h2 & 0xFFFFF) + ((h1 & 0x3FFF) << 6)) & 0xFFFFF) + (int)(((uint)h1 >> 2) & 0xFFFFF)) & 0xFFFFF) + 489913) & 0xFFFFF) ^ (h1 & 0xFFFFF)) & 0xFFFFF;
			int num3 = h2 + ((h1 & 0x3FFFFFF) << 6) + ((int)((uint)h1 >> 2 << 2) >> 2) + -1640531527;
			int num4 = (int)((uint)num3 >> 2);
			int num5 = ((num4 & 0x3FFFFFF) ^ (int)(((uint)h1 >> 2) & 0x3FFFFFF)) & 0x3FFFFFF;
			int num6 = ((((((((h3 & 0x3FFFFFF) + (num2 << 6)) & 0x3FFFFFF) + num5) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ num) & 0x3FFFFFF;
			int num7 = (num4 ^ (int)((uint)h1 >> 2)) & 0x3FFFFFFF;
			int num8 = h3 + (num << 6) + (num7 << 2 >> 2) + -1640531527;
			int num9 = (int)((uint)num8 >> 2);
			int num10 = (num9 ^ num7) & 0x3FFFFFFF;
			int num11 = h4 + (num6 << 6) + (num10 << 2 >> 2) + -1640531527;
			return (h5 + ((((((((((h4 & 0x3FFFFFF) + ((((((((((h3 & 0xFFFFF) + ((((((((((h2 & 0x3FFF) + ((h1 & 0xFF) << 6)) & 0x3FFF) + (int)(((uint)h1 >> 2) & 0x3FFF)) & 0x3FFF) + 14777) & 0x3FFF) ^ (h1 & 0x3FFF)) & 0x3FFF) << 6)) & 0xFFFFF) + (((num4 & 0xFFFFF) ^ (int)(((uint)h1 >> 2) & 0xFFFFF)) & 0xFFFFF)) & 0xFFFFF) + 489913) & 0xFFFFF) ^ num2) & 0xFFFFF) << 6)) & 0x3FFFFFF) + (((num9 & 0x3FFFFFF) ^ num5) & 0x3FFFFFF)) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ num6) & 0x3FFFFFF) << 6) + ((((int)((uint)num11 >> 2) ^ num10) & 0x3FFFFFFF) << 2 >> 2) + -1640531527) ^ (num11 ^ (num8 ^ (num3 ^ h1)));
		}

		public static int CombineHash(int h1, int h2, int h3, int h4, int h5, int h6)
		{
			int num = ((((((((h2 & 0xFFFFF) + ((h1 & 0x3FFF) << 6)) & 0xFFFFF) + (int)(((uint)h1 >> 2) & 0xFFFFF)) & 0xFFFFF) + 489913) & 0xFFFFF) ^ (h1 & 0xFFFFF)) & 0xFFFFF;
			int num2 = ((((((((h2 & 0x3FFFFFF) + ((h1 & 0xFFFFF) << 6)) & 0x3FFFFFF) + (int)(((uint)h1 >> 2) & 0x3FFFFFF)) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ (h1 & 0x3FFFFFF)) & 0x3FFFFFF;
			int num3 = ((((((((h2 & 0x3FFF) + ((h1 & 0xFF) << 6)) & 0x3FFF) + (int)(((uint)h1 >> 2) & 0x3FFF)) & 0x3FFF) + 14777) & 0x3FFF) ^ (h1 & 0x3FFF)) & 0x3FFF;
			int num4 = h2 + ((h1 & 0x3FFFFFF) << 6) + ((int)((uint)h1 >> 2 << 2) >> 2) + -1640531527;
			int num5 = (int)((uint)num4 >> 2);
			int num6 = ((num5 & 0x3FFFFFF) ^ (int)(((uint)h1 >> 2) & 0x3FFFFFF)) & 0x3FFFFFF;
			int num7 = ((((((((h3 & 0x3FFFFFF) + (num << 6)) & 0x3FFFFFF) + num6) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ num2) & 0x3FFFFFF;
			int num8 = ((num5 & 0xFFFFF) ^ (int)(((uint)h1 >> 2) & 0xFFFFF)) & 0xFFFFF;
			int num9 = ((((((((h3 & 0xFFFFF) + (num3 << 6)) & 0xFFFFF) + num8) & 0xFFFFF) + 489913) & 0xFFFFF) ^ num) & 0xFFFFF;
			int num10 = (num5 ^ (int)((uint)h1 >> 2)) & 0x3FFFFFFF;
			int num11 = h3 + (num2 << 6) + (num10 << 2 >> 2) + -1640531527;
			int num12 = (int)((uint)num11 >> 2);
			int num13 = ((num12 & 0x3FFFFFF) ^ num6) & 0x3FFFFFF;
			int num14 = ((((((((h4 & 0x3FFFFFF) + (num9 << 6)) & 0x3FFFFFF) + num13) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ num7) & 0x3FFFFFF;
			int num15 = (num12 ^ num10) & 0x3FFFFFFF;
			int num16 = h4 + (num7 << 6) + (num15 << 2 >> 2) + -1640531527;
			int num17 = (int)((uint)num16 >> 2);
			int num18 = (num17 ^ num15) & 0x3FFFFFFF;
			int num19 = h5 + (num14 << 6) + (num18 << 2 >> 2) + -1640531527;
			return (h6 + ((((((((((h5 & 0x3FFFFFF) + ((((((((((h4 & 0xFFFFF) + ((((((((((h3 & 0x3FFF) + ((byte)((byte)((byte)((byte)((byte)(h2 & 0xFF) + (byte)((byte)(h1 & 3) << (6 & 7))) + (byte)(((uint)h1 >> 2) & 0xFF)) + (byte)185) ^ (byte)(h1 & 0xFF)) << 6)) & 0x3FFF) + (((num5 & 0x3FFF) ^ (int)(((uint)h1 >> 2) & 0x3FFF)) & 0x3FFF)) & 0x3FFF) + 14777) & 0x3FFF) ^ num3) & 0x3FFF) << 6)) & 0xFFFFF) + (((num12 & 0xFFFFF) ^ num8) & 0xFFFFF)) & 0xFFFFF) + 489913) & 0xFFFFF) ^ num9) & 0xFFFFF) << 6)) & 0x3FFFFFF) + (((num17 & 0x3FFFFFF) ^ num13) & 0x3FFFFFF)) & 0x3FFFFFF) + 37190073) & 0x3FFFFFF) ^ num14) & 0x3FFFFFF) << 6) + ((((int)((uint)num19 >> 2) ^ num18) & 0x3FFFFFFF) << 2 >> 2) + -1640531527) ^ (num19 ^ (num16 ^ (num11 ^ (num4 ^ h1))));
		}

		public static int CombineHash(int h1, int h2, int h3, int h4, int h5, int h6, int h7)
		{
			int num = CombineHash(h1, h2, h3, h4, h5, h6);
			return (h7 + ((num & 0x3FFFFFF) << 6) + ((int)((uint)num >> 2 << 2) >> 2) + -1640531527) ^ num;
		}

		public static int CombineHash(int[] hashes)
		{
			if (hashes == null)
			{
				return 0;
			}
			int num = hashes.Length;
			if (num != 0)
			{
				int num2 = hashes[0];
				if (num < 2)
				{
					return num2;
				}
				long num3 = 0L;
				long num4 = (uint)num + -1L;
				long num5 = (uint)num2;
				int num6;
				while (true)
				{
					num6 = (((int)(num5 & 0x3FFFFFFL) << 6) + ((int)(((ulong)num5 >> 2) & 0x3FFFFFFFL) << 2 >> 2) + hashes[(nint)(num3 + 1L)] + -1640531527) ^ num2;
					if (num4 == 1L)
					{
						break;
					}
					num3++;
					num4 += -1L;
					num5 = (uint)num6;
					num2 = num6;
				}
				return num6;
			}
			return 0;
		}
	}
}
