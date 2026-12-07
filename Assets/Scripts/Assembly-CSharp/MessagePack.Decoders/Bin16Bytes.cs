using System;

namespace MessagePack.Decoders
{
	internal sealed class Bin16Bytes : IBytesDecoder
	{
		internal static readonly IBytesDecoder Instance = new Bin16Bytes();

		private Bin16Bytes()
		{
		}

		public byte[] Read(byte[] bytes, int offset, out int readSize)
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
			byte b2 = bytes[offset + 2];
			byte[] array = new byte[b2 | (b << 8)];
			global::System.Buffer.BlockCopy(bytes, offset + 3, array, 0, b2 | (b << 8));
			readSize = (b2 | (b << 8)) + 3;
			return array;
		}
	}
}
