using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt64Int64 : IInt64Decoder
	{
		internal static readonly IInt64Decoder Instance = new UInt64Int64();

		private UInt64Int64()
		{
		}

		public long Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 9;
			if (offset != int.MaxValue)
			{
				int num = bytes.Length;
				if ((uint)(offset + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (offset <= 2147483645)
				{
					if ((uint)(offset + 2) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (offset < 2147483645)
					{
						if ((uint)(offset + 3) >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (offset <= 2147483643)
						{
							if ((uint)(offset + 4) >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (offset <= 2147483642)
							{
								if ((uint)(offset + 5) >= (uint)num)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (offset <= 2147483641)
								{
									if ((uint)(offset + 6) >= (uint)num)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (offset < 2147483641)
									{
										if ((uint)(offset + 7) >= (uint)num)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										if (offset <= 2147483639)
										{
											if ((uint)(offset + 8) >= (uint)num)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											byte b = bytes[(nint)(offset + 1L)];
											byte b2 = bytes[(nint)(offset + 2L)];
											byte b3 = bytes[(nint)(offset + 3L)];
											byte b4 = bytes[(nint)(offset + 4L)];
											byte b5 = bytes[(nint)(offset + 5L)];
											byte b6 = bytes[(nint)(offset + 6L)];
											byte b7 = bytes[(nint)(offset + 7L)];
											return (long)(bytes[(nint)(offset + 8L)] | ((ulong)b7 << 8) | ((ulong)b6 << 16) | ((ulong)b5 << 24) | ((ulong)b4 << 32) | ((ulong)b3 << 40) | ((ulong)b2 << 48) | ((ulong)b << 56));
										}
									}
								}
							}
						}
					}
				}
			}
			throw new global::System.OverflowException();
		}
	}
}
