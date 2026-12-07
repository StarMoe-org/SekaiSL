using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt16Int32 : IInt32Decoder
	{
		internal static readonly IInt32Decoder Instance = new UInt16Int32();

		private UInt16Int32()
		{
		}

		public int Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 3;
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
			return bytes[offset + 2] | (b << 8);
		}
	}
}
