using System;

namespace MessagePack.Decoders
{
	internal sealed class FixStringSegment : IStringSegmentDecoder
	{
		internal static readonly IStringSegmentDecoder Instance = new FixStringSegment();

		private FixStringSegment()
		{
		}

		public global::System.ArraySegment<byte> Read(byte[] bytes, int offset, out int readSize)
		{
			byte b = bytes[offset];
			readSize = (byte)(b & (byte)0x1F) + 1;
			global::System.ArraySegment<byte> arraySegment = default;
			return new global::System.ArraySegment<byte>(bytes, offset + 1, (byte)(b & (byte)0x1F));
		}
	}
}
