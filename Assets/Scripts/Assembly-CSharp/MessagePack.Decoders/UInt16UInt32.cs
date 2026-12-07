using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt16UInt32 : IUInt32Decoder
	{
		internal static readonly IUInt32Decoder Instance = new UInt16UInt32();

		private UInt16UInt32()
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
