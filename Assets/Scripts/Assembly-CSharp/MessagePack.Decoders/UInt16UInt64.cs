using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt16UInt64 : IUInt64Decoder
	{
		internal static readonly IUInt64Decoder Instance = new UInt16UInt64();

		private UInt16UInt64()
		{
		}

		public ulong Read(byte[] bytes, int offset, out int readSize)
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
			return bytes[offset + 2] | ((ulong)b << 8);
		}
	}
}
