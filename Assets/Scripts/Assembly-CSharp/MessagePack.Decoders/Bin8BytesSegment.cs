using System;

namespace MessagePack.Decoders
{
	internal sealed class Bin8BytesSegment : IBytesSegmentDecoder
	{
		internal static readonly IBytesSegmentDecoder Instance = new Bin8BytesSegment();

		private Bin8BytesSegment()
		{
		}

		public global::System.ArraySegment<byte> Read(byte[] bytes, int offset, out int readSize)
		{
			byte b = bytes[offset + 1];
			readSize = b + 2;
			global::System.ArraySegment<byte> arraySegment = default;
			return new global::System.ArraySegment<byte>(bytes, offset + 2, b);
		}
	}
}
