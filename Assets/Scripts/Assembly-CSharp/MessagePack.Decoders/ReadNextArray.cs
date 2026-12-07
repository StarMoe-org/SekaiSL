namespace MessagePack.Decoders
{
	internal sealed class ReadNextArray : IReadNextDecoder
	{
		internal static readonly IReadNextDecoder Instance = new ReadNextArray();

		private ReadNextArray()
		{
		}

		public int Read(byte[] bytes, int offset)
		{
			int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out var readSize);
			if (num >= 1)
			{
				int num2 = readSize + offset;
				int num3;
				while (true)
				{
					num3 = global::MessagePack.MessagePackBinary.ReadNext(bytes, num2);
					if (num == 1)
					{
						break;
					}
					num2 = num3 + num2;
					num += -1;
				}
				return num3 + num2 - offset;
			}
			return readSize + offset - offset;
		}
	}
}
