using System;

namespace MessagePack.Decoders
{
	internal sealed class ReadNextBin32 : IReadNextDecoder
	{
		internal static readonly IReadNextDecoder Instance = new ReadNextBin32();

		private ReadNextBin32()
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
			if ((uint)(offset + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 4) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			byte b = bytes[offset + 1];
			byte b2 = bytes[offset + 2];
			byte b3 = bytes[offset + 3];
			return (bytes[offset + 4] | (b3 << 8) | (b2 << 16) | (b << 24)) + 5;
		}
	}
}
