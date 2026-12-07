using System;

namespace MessagePack.Decoders
{
	internal sealed class NilStringSegment : IStringSegmentDecoder
	{
		internal static readonly IStringSegmentDecoder Instance = new NilStringSegment();

		private NilStringSegment()
		{
		}

		public global::System.ArraySegment<byte> Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 1;
			global::System.ArraySegment<byte> arraySegment = default;
			return new global::System.ArraySegment<byte>(bytes, offset, 1);
		}
	}
}
