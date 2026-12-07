namespace MessagePack.Decoders
{
	internal sealed class FixExt16Header : IExtHeaderDecoder
	{
		internal static readonly IExtHeaderDecoder Instance = new FixExt16Header();

		private FixExt16Header()
		{
		}

		public global::MessagePack.ExtensionHeader Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 2;
			return new global::MessagePack.ExtensionHeader((sbyte)bytes[offset + 1], 16u);
		}
	}
}
