using System;

namespace MessagePack.Decoders
{
	internal sealed class FixExt2 : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new FixExt2();

		private FixExt2()
		{
		}

		public global::MessagePack.ExtensionResult Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 4;
			byte typeCode = bytes[offset + 1];
			byte[] array = new byte[2];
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
			return new global::MessagePack.ExtensionResult((sbyte)typeCode, array);
		}
	}
}
