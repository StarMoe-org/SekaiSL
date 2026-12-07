using System;

namespace MessagePack.Decoders
{
	internal sealed class InvalidExt : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new InvalidExt();

		private InvalidExt()
		{
		}

		public global::MessagePack.ExtensionResult Read(byte[] bytes, int offset, out int readSize)
		{
			throw new global::System.InvalidOperationException($"code is invalid. code:{bytes[offset]} format:{(global::MessagePack.MessagePackCode.ToFormatName(bytes[offset]))}");
		}
	}
}
