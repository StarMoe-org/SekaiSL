using System;

namespace MessagePack.Decoders
{
	internal sealed class Ext16 : IExtDecoder
	{
		internal static readonly IExtDecoder Instance = new Ext16();

		private Ext16()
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
			byte b = bytes[offset + 1];
			byte b2 = bytes[offset + 2];
			byte typeCode = bytes[offset + 3];
			byte[] array = new byte[b2 | (b << 8)];
			readSize = (b2 | (b << 8)) + 4;
			global::System.Buffer.BlockCopy(bytes, offset + 4, array, 0, b2 | (b << 8));
			return new global::MessagePack.ExtensionResult((sbyte)typeCode, array);
		}
	}
}
