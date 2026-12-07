using System;

namespace MessagePack.Decoders
{
	internal sealed class ReadNextExt16 : IReadNextDecoder
	{
		internal static readonly IReadNextDecoder Instance = new ReadNextExt16();

		private ReadNextExt16()
		{
		}

		public int Read(byte[] bytes, int offset)
		{
			int num = bytes.Length;
			if ((uint)(offset + 1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 2) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			byte b = bytes[offset + 1];
			return (bytes[offset + 2] | (b << 8)) + 4;
		}
	}
}
