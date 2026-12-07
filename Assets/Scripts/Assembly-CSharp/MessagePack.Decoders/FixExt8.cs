using System;

namespace MessagePack.Decoders
{
	internal sealed class FixExt8 : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new FixExt8();

		private FixExt8()
		{
		}

		public global::MessagePack.ExtensionResult Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 10;
			byte typeCode = bytes[offset + 1];
			byte[] array = new byte[8];
			if ((uint)(offset + 2) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = bytes[offset + 2];
			if ((uint)(offset + 3) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (1u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = bytes[offset + 3];
			if ((uint)(offset + 4) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[2] = bytes[offset + 4];
			if ((uint)(offset + 5) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (3u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = bytes[offset + 5];
			if ((uint)(offset + 6) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (4u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[4] = bytes[offset + 6];
			if ((uint)(offset + 7) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (5u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = bytes[offset + 7];
			if ((uint)(offset + 8) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (6u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[6] = bytes[offset + 8];
			if ((uint)(offset + 9) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (7u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = bytes[offset + 9];
			return new global::MessagePack.ExtensionResult((sbyte)typeCode, array);
		}
	}
}
