using System;

namespace MessagePack.Decoders
{
	internal sealed class Ext32 : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new Ext32();

		private Ext32()
		{
		}

		public global::MessagePack.ExtensionResult Read(byte[] bytes, int offset, out int readSize)
		{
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
			byte b = bytes[offset + 1];
			byte b2 = bytes[offset + 2];
			byte b3 = bytes[offset + 3];
			int num2 = bytes[offset + 4] | (b3 << 8) | (b2 << 16) | (b << 24);
			byte typeCode = bytes[offset + 5];
			byte[] array = new byte[num2];
			if ((byte)((uint)b >> (7 & 7)) << 31 == 0)
			{
				if (num2 > 2147483641)
				{
					throw new global::System.OverflowException();
				}
				readSize = num2 + 6;
				if (offset > 2147483641)
				{
					throw new global::System.OverflowException();
				}
				global::System.Buffer.BlockCopy(bytes, offset + 6, array, 0, num2);
				return new global::MessagePack.ExtensionResult((sbyte)typeCode, array);
			}
			throw new global::System.OverflowException();
		}
	}
}
