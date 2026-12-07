using System;

namespace MessagePack.Decoders
{
	internal sealed class InvalidByte : IByteDecoder
	{
		internal static readonly IByteDecoder Instance = new InvalidByte();

		private InvalidByte()
		{
		}

		public byte Read(byte[] bytes, int offset, out int readSize)
		{
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
