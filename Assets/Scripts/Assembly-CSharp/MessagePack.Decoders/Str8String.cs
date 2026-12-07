namespace MessagePack.Decoders
{
	internal sealed class Str8String : IStringDecoder
	{
		internal static readonly IStringDecoder Instance = new Str8String();

		private Str8String()
		{
		}

		public string Read(byte[] bytes, int offset, out int readSize)
		{
			byte b = bytes[offset + 1];
			readSize = b + 2;
			return global::MessagePack.StringEncoding.UTF8.GetString(bytes, offset + 2, b);
		}
	}
}
