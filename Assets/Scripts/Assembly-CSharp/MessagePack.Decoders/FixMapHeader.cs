namespace MessagePack.Decoders
{
	internal sealed class FixMapHeader : IMapHeaderDecoder
	{
		internal static readonly IMapHeaderDecoder Instance = new FixMapHeader();

		private FixMapHeader()
		{
		}

		public uint Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 1;
			return (byte)(bytes[offset] & (byte)0xF);
		}
	}
}
