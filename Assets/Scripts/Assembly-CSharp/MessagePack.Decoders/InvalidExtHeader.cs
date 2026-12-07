using System;

namespace MessagePack.Decoders
{
	internal sealed class InvalidExtHeader : IExtHeaderDecoder
	{
		internal static readonly IExtHeaderDecoder Instance = new InvalidExtHeader();

		private InvalidExtHeader()
		{
		}

		public global::MessagePack.ExtensionHeader Read(byte[] bytes, int offset, out int readSize)
		{
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
