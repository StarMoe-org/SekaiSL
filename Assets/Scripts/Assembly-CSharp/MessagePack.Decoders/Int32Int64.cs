using System;

namespace MessagePack.Decoders
{
	internal sealed class Int32Int64 : IInt64Decoder
	{
		internal static readonly IInt64Decoder Instance = new Int32Int64();

		private Int32Int64()
		{
		}

		public long Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 5;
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
			return (long)(bytes[offset + 4] | ((ulong)b3 << 8) | ((ulong)b2 << 16)) | (((sbyte)b & 0xFFFFFFFFFFL) << 24);
		}
	}
}
