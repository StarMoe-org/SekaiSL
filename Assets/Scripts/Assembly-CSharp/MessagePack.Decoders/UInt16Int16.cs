using System;

namespace MessagePack.Decoders
{
	internal sealed class UInt16Int16 : IInt16Decoder
	{
		internal static readonly IInt16Decoder Instance = new UInt16Int16();

		private UInt16Int16()
		{
		}

		public short Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 3;
			if (offset != int.MaxValue)
			{
				int num = bytes.Length;
				if ((uint)(offset + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (offset >= 2147483646)
				{
					throw new global::System.OverflowException();
				}
				if ((uint)(offset + 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte b = bytes[(nint)(offset + 1L)];
				byte b2 = bytes[(nint)(offset + 2L)];
				if ((uint)(b2 | (b << 8)) >= 32768u)
				{
					throw new global::System.OverflowException();
				}
				return (short)(b2 | (ushort)(short)(b << (8 & 0xF)));
			}
			throw new global::System.OverflowException();
		}
	}
}
