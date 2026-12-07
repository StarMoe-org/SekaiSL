using System;

namespace MessagePack.Decoders
{
	internal sealed class InvalidMapHeader : IMapHeaderDecoder
	{
		internal static readonly IMapHeaderDecoder Instance = new InvalidMapHeader();

		private InvalidMapHeader()
		{
		}

		public uint Read(byte[] bytes, int offset, out int readSize)
		{
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
