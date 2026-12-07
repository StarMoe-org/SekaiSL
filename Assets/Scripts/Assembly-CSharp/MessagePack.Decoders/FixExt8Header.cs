namespace MessagePack.Decoders
{
	internal sealed class FixExt8Header : IExtHeaderDecoder
	{
		internal static readonly IExtHeaderDecoder Instance = new FixExt8Header();

		private FixExt8Header()
		{
		}

		public global::MessagePack.ExtensionHeader Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 2;
			return new global::MessagePack.ExtensionHeader((sbyte)bytes[offset + 1], 8u);
		}
	}
}
