using System;

namespace MessagePack.Decoders
{
	internal sealed class InvalidSingle : ISingleDecoder
	{
		internal static readonly ISingleDecoder Instance = new InvalidSingle();

		private InvalidSingle()
		{
		}

		public float Read(byte[] bytes, int offset, out int readSize)
		{
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
