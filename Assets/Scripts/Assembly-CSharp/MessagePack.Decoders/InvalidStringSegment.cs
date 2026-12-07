using System;

namespace MessagePack.Decoders
{
	internal sealed class InvalidStringSegment : IStringSegmentDecoder
	{
		internal static readonly IStringSegmentDecoder Instance = new InvalidStringSegment();

		private InvalidStringSegment()
		{
		}

		public global::System.ArraySegment<byte> Read(byte[] bytes, int offset, out int readSize)
		{
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
