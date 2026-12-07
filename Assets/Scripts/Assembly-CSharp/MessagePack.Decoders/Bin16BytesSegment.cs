using System;

namespace MessagePack.Decoders
{
	internal sealed class Bin16BytesSegment : IBytesSegmentDecoder
	{
		internal static readonly IBytesSegmentDecoder Instance = new Bin16BytesSegment();

		private Bin16BytesSegment()
		{
		}

		public global::System.ArraySegment<byte> Read(byte[] bytes, int offset, out int readSize)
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
			byte b = bytes[offset + 1];
			byte b2 = bytes[offset + 2];
			readSize = (b2 | (b << 8)) + 3;
			global::System.ArraySegment<byte> arraySegment = default;
			return new global::System.ArraySegment<byte>(bytes, offset + 3, b2 | (b << 8));
		}
	}
}
