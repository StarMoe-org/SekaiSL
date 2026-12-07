using System;

namespace MessagePack.Decoders
{
	internal sealed class Int16Int16 : IInt16Decoder
	{
		internal static readonly IInt16Decoder Instance = new Int16Int16();

		private Int16Int16()
		{
		}

		public short Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 3;
			if ((uint)(offset + 1) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return (short)(bytes[offset + 2] | (ushort)(short)(bytes[offset + 1] << (8 & 0xF)));
		}
	}
}
