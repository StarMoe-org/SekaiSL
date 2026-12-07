using System;

namespace MessagePack.Decoders
{
	internal interface IStringSegmentDecoder
	{
		global::System.ArraySegment<byte> Read(byte[] bytes, int offset, out int readSize);
	}
}
