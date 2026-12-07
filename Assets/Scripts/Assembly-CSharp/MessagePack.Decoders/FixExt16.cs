using System;

namespace MessagePack.Decoders
{
	internal sealed class FixExt16 : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new FixExt16();

		private FixExt16()
		{
		}

		public global::MessagePack.ExtensionResult Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 18;
			byte typeCode = bytes[offset + 1];
			byte[] array = new byte[16];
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
			if ((uint)(offset + 10) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (8u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[8] = bytes[offset + 10];
			if ((uint)(offset + 11) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (9u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = bytes[offset + 11];
			if ((uint)(offset + 12) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (10u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[10] = bytes[offset + 12];
			if ((uint)(offset + 13) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (11u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[11] = bytes[offset + 13];
			if ((uint)(offset + 14) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (12u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[12] = bytes[offset + 14];
			if ((uint)(offset + 15) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (13u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[13] = bytes[offset + 15];
			if ((uint)(offset + 16) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (14u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[14] = bytes[offset + 16];
			if ((uint)(offset + 17) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (15u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[15] = bytes[offset + 17];
			return new global::MessagePack.ExtensionResult((sbyte)typeCode, array);
		}
	}
}
