using System;

namespace MessagePack.Decoders
{
	internal sealed class Ext16Header : IExtHeaderDecoder
	{
		internal static readonly IExtHeaderDecoder Instance = new Ext16Header();

		private Ext16Header()
		{
		}

		public global::MessagePack.ExtensionHeader Read(byte[] bytes, int offset, out int readSize)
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
			readSize = 4;
			return new global::MessagePack.ExtensionHeader((sbyte)typeCode, (uint)(b2 | (b << 8)));
		}
	}
}
