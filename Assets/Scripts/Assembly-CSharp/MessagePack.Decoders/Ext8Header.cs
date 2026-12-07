using System;

namespace MessagePack.Decoders
{
	internal sealed class Ext8Header : IExtHeaderDecoder
	{
		internal static readonly IExtHeaderDecoder Instance = new Ext8Header();

		private Ext8Header()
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
			byte b = bytes[offset + 1];
			byte typeCode = bytes[offset + 2];
			readSize = 3;
			return new global::MessagePack.ExtensionHeader((sbyte)typeCode, b);
		}
	}
}
