using System;

namespace MessagePack.Decoders
{
	internal sealed class FixExt1 : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new FixExt1();

		private FixExt1()
		{
		}

		public global::MessagePack.ExtensionResult Read(byte[] bytes, int offset, out int readSize)
		{
			readSize = 3;
			byte typeCode = bytes[offset + 1];
			byte[] array = new byte[1];
			if ((uint)(offset + 2) >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = bytes[offset + 2];
			return new global::MessagePack.ExtensionResult((sbyte)typeCode, array);
		}
	}
}
