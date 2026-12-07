using System;

namespace MessagePack.Decoders
{
	internal sealed class FixExt4 : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new FixExt4();

		private FixExt4()
		{
		}

		public global::MessagePack.ExtensionResult Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 6;
			byte typeCode = bytes[offset + 1];
			byte[] array = new byte[4];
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
			return new global::MessagePack.ExtensionResult((sbyte)typeCode, array);
		}
	}
}
