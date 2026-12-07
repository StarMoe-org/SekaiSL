using System;
using MessagePack.Internal;

namespace MessagePack.Decoders
{
	internal sealed class FixExt8DateTime : IDateTimeDecoder
	{
		internal static readonly IDateTimeDecoder Instance = new FixExt8DateTime();

		private FixExt8DateTime()
		{
		}

		public global::System.DateTime Read(byte[] bytes, int offset, out int readSize)
		{
			int num = bytes.Length;
			byte b = bytes[offset + 1];
			if (b == byte.MaxValue)
			{
				if ((uint)(offset + 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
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
				byte b2 = bytes[offset + 2];
				byte b3 = bytes[offset + 3];
				byte b4 = bytes[offset + 4];
				byte b5 = bytes[offset + 5];
				byte b6 = bytes[offset + 6];
				byte b7 = bytes[offset + 7];
				byte b8 = bytes[offset + 8];
				byte b9 = bytes[offset + 9];
				readSize = 10;
				return global::MessagePack.Internal.DateTimeConstants.UnixEpoch.AddSeconds(b9 | ((ulong)b8 << 8) | ((ulong)b7 << 16) | ((ulong)b6 << 24) | ((ulong)(byte)(b5 & (byte)3) << 32)).AddTicks((long)(((byte)((uint)b5 >> (4 & 7)) | ((ulong)b4 << 4) | ((ulong)b3 << 12) | ((ulong)b2 << 20)) / 25L));
			}
			throw new global::System.InvalidOperationException($"typeCode is invalid. typeCode:{(sbyte)b}");
		}
	}
}
