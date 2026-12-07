namespace MessagePack.Decoders
{
	internal sealed class ReadNextMap : IReadNextDecoder
	{
		internal static readonly IReadNextDecoder Instance = new ReadNextMap();

		private ReadNextMap()
		{
		}

		public int Read(byte[] bytes, int offset)
		{
			int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out var readSize);
			if (num >= 1)
			{
				int num2 = readSize + offset;
				int num3;
				int num4;
				while (true)
				{
					num3 = global::MessagePack.MessagePackBinary.ReadNext(bytes, num2);
					num4 = global::MessagePack.MessagePackBinary.ReadNext(bytes, num3 + num2);
					if (num == 1)
					{
						break;
					}
					num2 = num4 + (num3 + num2);
					num += -1;
				}
				return num4 + (num3 + num2) - offset;
			}
			return readSize + offset - offset;
		}
	}
}
