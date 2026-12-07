namespace MessagePack.Decoders
{
	internal sealed class Float32Double : IDoubleDecoder
	{
		internal static readonly IDoubleDecoder Instance = new Float32Double();

		private Float32Double()
		{
		}

		public double Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 5;
			global::MessagePack.Float32Bits float32Bits = default;
			return new global::MessagePack.Float32Bits(bytes, offset + 1).Value;
		}
	}
}
