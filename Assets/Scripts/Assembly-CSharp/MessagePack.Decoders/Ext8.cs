using System;

namespace MessagePack.Decoders
{
	internal sealed class Ext8 : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new Ext8();

		private Ext8()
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
			byte b = bytes[offset + 1];
			byte typeCode = bytes[offset + 2];
			byte[] array = new byte[b];
			readSize = b + 3;
			global::System.Buffer.BlockCopy(bytes, offset + 3, array, 0, b);
			return new global::MessagePack.ExtensionResult((sbyte)typeCode, array);
		}
	}
}
