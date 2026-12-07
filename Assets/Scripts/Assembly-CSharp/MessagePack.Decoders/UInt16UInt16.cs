using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt16UInt16 : IUInt16Decoder
	{
		internal static readonly IUInt16Decoder Instance = new UInt16UInt16();

		private UInt16UInt16()
		{
		}

		public ushort Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 3;
			if ((uint)(offset + 1) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return (ushort)(bytes[offset + 2] | (ushort)(bytes[offset + 1] << (8 & 0xF)));
		}
	}
}
