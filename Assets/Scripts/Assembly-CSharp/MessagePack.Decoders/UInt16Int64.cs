using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt16Int64 : IInt64Decoder
	{
		internal static readonly IInt64Decoder Instance = new UInt16Int64();

		private UInt16Int64()
		{
		}

		public long Read(byte[] bytes, int offset, out int readSize)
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
			return (long)(bytes[offset + 2] | ((ulong)b << 8));
		}
	}
}
