namespace MessagePack.Decoders
{
	internal sealed class FixString : IStringDecoder
	{
		internal static readonly IStringDecoder Instance = new FixString();

		private FixString()
		{
		}

		public string Read(byte[] bytes, int offset, out int readSize)
		{
			byte b = bytes[offset];
			readSize = (byte)(b & (byte)0x1F) + 1;
			return global::MessagePack.StringEncoding.UTF8.GetString(bytes, offset + 1, (byte)(b & (byte)0x1F));
		}
	}
}
