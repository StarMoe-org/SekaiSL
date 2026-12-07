using System;

namespace MessagePack.Decoders
{
	internal sealed class Ext32Header : IExtHeaderDecoder
	{
		internal static readonly IExtHeaderDecoder Instance = new Ext32Header();

		private Ext32Header()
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
			byte b4 = bytes[offset + 4];
			byte typeCode = bytes[offset + 5];
			readSize = 6;
			return new global::MessagePack.ExtensionHeader((sbyte)typeCode, (uint)(b4 | (b3 << 8) | (b2 << 16) | (b << 24)));
		}
	}
}
