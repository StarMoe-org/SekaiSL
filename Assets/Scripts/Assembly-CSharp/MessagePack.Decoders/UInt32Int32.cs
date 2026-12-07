using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt32Int32 : IInt32Decoder
	{
		internal static readonly IInt32Decoder Instance = new UInt32Int32();

		private UInt32Int32()
		{
		}

		public int Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 5;
			if (offset != int.MaxValue)
			{
				int num = bytes.Length;
				if ((uint)(offset + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (offset > 2147483645)
				{
					throw new global::System.OverflowException();
				}
				if ((uint)(offset + 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (offset >= 2147483645)
				{
					throw new global::System.OverflowException();
				}
				if ((uint)(offset + 3) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (offset > 2147483643)
				{
					throw new global::System.OverflowException();
				}
				if ((uint)(offset + 4) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte b = bytes[(nint)(offset + 1L)];
				if ((byte)((uint)b >> (7 & 7)) << 31 != 0)
				{
					throw new global::System.OverflowException();
				}
				byte b2 = bytes[(nint)(offset + 2L)];
				byte b3 = bytes[(nint)(offset + 3L)];
				return bytes[(nint)(offset + 4L)] | (b3 << 8) | (b2 << 16) | (b << 24);
			}
			throw new global::System.OverflowException();
		}
	}
}
