using System;

namespace MessagePack.Decoders
{
	internal sealed class Bin32Bytes : IBytesDecoder
	{
		internal static readonly IBytesDecoder Instance = new Bin32Bytes();

		private Bin32Bytes()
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
			int num2 = bytes[offset + 4] | (b3 << 8) | (b2 << 16) | (b << 24);
			byte[] array = new byte[num2];
			global::System.Buffer.BlockCopy(bytes, offset + 5, array, 0, num2);
			readSize = num2 + 5;
			return array;
		}
	}
}
