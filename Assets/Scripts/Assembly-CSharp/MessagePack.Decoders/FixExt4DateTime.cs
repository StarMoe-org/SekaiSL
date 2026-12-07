using System;
using MessagePack.Internal;

namespace MessagePack.Decoders
{
	internal sealed class FixExt4DateTime : IDateTimeDecoder
	{
		internal static readonly IDateTimeDecoder Instance = new FixExt4DateTime();

		private FixExt4DateTime()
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
				byte b2 = bytes[offset + 2];
				byte b3 = bytes[offset + 3];
				byte b4 = bytes[offset + 4];
				byte b5 = bytes[offset + 5];
				readSize = 6;
				return global::MessagePack.Internal.DateTimeConstants.UnixEpoch.AddSeconds((uint)(b5 | (b4 << 8) | (b3 << 16) | (b2 << 24)));
			}
			throw new global::System.InvalidOperationException($"typeCode is invalid. typeCode:{(sbyte)b}");
		}
	}
}
