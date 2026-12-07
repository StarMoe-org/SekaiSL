namespace MessagePack.Decoders
{
	internal sealed class Float32Single : ISingleDecoder
	{
		internal static readonly ISingleDecoder Instance = new Float32Single();

		private Float32Single()
		{
		}

		public float Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 5;
			global::MessagePack.Float32Bits float32Bits = default;
			return new global::MessagePack.Float32Bits(bytes, offset + 1).Value;
		}
	}
}
