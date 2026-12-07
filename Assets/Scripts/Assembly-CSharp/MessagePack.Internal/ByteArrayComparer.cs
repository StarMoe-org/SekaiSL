using System;

namespace MessagePack.Internal
{
	public static class ByteArrayComparer
	{
		public static bool Equals(byte[] xs, int xsOffset, int xsCount, byte[] ys)
		{
			if (xs == null)
			{
				return false;
			}
			if (ys == null)
			{
				return false;
			}
			if (ys.Length == xsCount)
			{
				if (xsCount >= 1)
				{
					int num = xs.Length;
					int num2 = 0;
					long num3 = 0L;
					byte b;
					byte b2;
					while (true)
					{
						if ((((uint)num >= (uint)xsOffset) ? (num - xsOffset) : 0) == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						b = ys[(nint)num3];
						b2 = xs[xsOffset + num2];
						if (xsCount + -1 == num2)
						{
							return b2 == b;
						}
						if (b2 != b)
						{
							break;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					return b2 == b;
				}
				return true;
			}
			return false;
		}

		public static bool Equals(byte[] xs, int xsOffset, int xsCount, byte[] ys, int ysOffset, int ysCount)
		{
			if (xs == null)
			{
				return false;
			}
			if (ys == null)
			{
				return false;
			}
			if (xsCount != ysCount)
			{
				return false;
			}
			if (xsCount >= 1)
			{
				int num = xs.Length;
				int num2 = (((uint)num >= (uint)xsOffset) ? (num - xsOffset) : 0);
				ulong num3 = (uint)xsOffset;
				ulong num4 = (uint)ysOffset;
				int num5 = xsCount + -1;
				int num6 = xsOffset;
				int num7 = num5;
				long num8 = (long)num4;
				long num9 = (long)num3;
				int num10 = ysOffset;
				int num11 = num2;
				byte b;
				byte b2;
				while (true)
				{
					if (num11 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num10 >= (uint)ys.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					b = xs[(nint)num9];
					b2 = ys[(nint)num8];
					if (num7 == 0)
					{
						return b == b2;
					}
					if (b != b2)
					{
						break;
					}
					num11 += -1;
					num9 = (uint)(num6 + 1);
					num8 = (uint)(num10 + 1);
					num10++;
					num7 += -1;
					num6++;
				}
				return b == b2;
			}
			return true;
		}
	}
}
