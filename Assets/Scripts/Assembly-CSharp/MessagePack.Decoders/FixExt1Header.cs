namespace MessagePack.Decoders
{
	internal sealed class FixExt1Header : IExtHeaderDecoder
	{
		internal static readonly IExtHeaderDecoder Instance = new FixExt1Header();

		private FixExt1Header()
		{
		}

		public global::MessagePack.ExtensionHeader Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 2;
			return new global::MessagePack.ExtensionHeader((sbyte)bytes[offset + 1], 1u);
		}
	}
}
