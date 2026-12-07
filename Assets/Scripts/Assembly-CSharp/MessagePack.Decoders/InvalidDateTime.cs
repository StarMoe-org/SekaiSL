using System;

namespace MessagePack.Decoders
{
	internal sealed class InvalidDateTime : IDateTimeDecoder
	{
		internal static readonly IDateTimeDecoder Instance = new InvalidDateTime();

		private InvalidDateTime()
		{
		}

		public global::System.DateTime Read(byte[] bytes, int offset, out int readSize)
		{
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
