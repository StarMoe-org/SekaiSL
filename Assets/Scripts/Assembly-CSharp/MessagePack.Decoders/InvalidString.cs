using System;

namespace MessagePack.Decoders
{
	internal sealed class InvalidString : IStringDecoder
	{
		internal static readonly IStringDecoder Instance = new InvalidString();

		private InvalidString()
		{
		}

		public string Read(byte[] bytes, int offset, out int readSize)
		{
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
