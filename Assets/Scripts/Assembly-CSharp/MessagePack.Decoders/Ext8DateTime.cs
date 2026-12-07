using System;
using MessagePack.Internal;

namespace MessagePack.Decoders
{
	internal sealed class Ext8DateTime : IDateTimeDecoder
	{
		internal static readonly IDateTimeDecoder Instance = new Ext8DateTime();

		private Ext8DateTime()
		{
		}

		public global::System.DateTime Read(byte[] bytes, int offset, out int readSize)
		{
			if (offset != int.MaxValue)
			{
				int num = bytes.Length;
				if ((uint)(offset + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(offset + 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte b = bytes[(nint)(offset + 1L)];
				byte b2 = bytes[offset + 2];
				if (b == 12 && b2 == byte.MaxValue)
				{
					if ((uint)(offset + 3) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 4) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 5) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 6) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 7) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 8) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 9) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 10) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 11) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 12) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 13) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(offset + 14) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b3 = bytes[offset + 3];
					byte b4 = bytes[offset + 4];
					byte b5 = bytes[offset + 5];
					byte b6 = bytes[offset + 6];
					byte b7 = bytes[offset + 7];
					byte b8 = bytes[offset + 8];
					byte b9 = bytes[offset + 9];
					byte b10 = bytes[offset + 10];
					byte b11 = bytes[offset + 11];
					byte b12 = bytes[offset + 12];
					byte b13 = bytes[offset + 13];
					byte b14 = bytes[offset + 14];
					readSize = 15;
					return global::MessagePack.Internal.DateTimeConstants.UnixEpoch.AddSeconds((long)(b14 | ((ulong)b13 << 8) | ((ulong)b12 << 16) | ((ulong)b11 << 24) | ((ulong)b10 << 32) | ((ulong)b9 << 40) | ((ulong)b8 << 48) | ((ulong)b7 << 56))).AddTicks((long)((b6 | ((ulong)b5 << 8) | ((ulong)b4 << 16) | ((ulong)b3 << 24)) * 1374389535L >> 37));
				}
				throw new global::System.InvalidOperationException($"typeCode is invalid. typeCode:{(sbyte)b2}");
			}
			throw new global::System.OverflowException();
		}
	}
}
