using System;

namespace MessagePack.Decoders
{
	internal interface IDateTimeDecoder
	{
		global::System.DateTime Read(byte[] bytes, int offset, out int readSize);
	}
}
