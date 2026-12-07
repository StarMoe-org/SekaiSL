using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt64UInt64 : IUInt64Decoder
	{
		internal static readonly IUInt64Decoder Instance = new UInt64UInt64();

		private UInt64UInt64()
		{
		}

		public ulong Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 9;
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
			if ((uint)(offset + 5) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 6) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 7) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 8) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			byte b = bytes[offset + 1];
			byte b2 = bytes[offset + 2];
			byte b3 = bytes[offset + 3];
			byte b4 = bytes[offset + 4];
			byte b5 = bytes[offset + 5];
			byte b6 = bytes[offset + 6];
			byte b7 = bytes[offset + 7];
			return bytes[offset + 8] | ((ulong)b7 << 8) | ((ulong)b6 << 16) | ((ulong)b5 << 24) | ((ulong)b4 << 32) | ((ulong)b3 << 40) | ((ulong)b2 << 48) | ((ulong)b << 56);
		}
	}
}
