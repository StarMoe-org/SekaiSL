using System;

namespace MessagePack.Decoders
{
	internal sealed class Array16Header : IArrayHeaderDecoder
	{
		internal static readonly IArrayHeaderDecoder Instance = new Array16Header();

		private Array16Header()
		{
		}

		public uint Read(byte[] bytes, int offset, out int readSize)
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
			return (uint)(bytes[offset + 2] | (b << 8));
		}
	}
}
