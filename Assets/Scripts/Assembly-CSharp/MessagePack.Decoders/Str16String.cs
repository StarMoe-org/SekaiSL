using System;

namespace MessagePack.Decoders
{
	internal sealed class Str16String : IStringDecoder
	{
		internal static readonly IStringDecoder Instance = new Str16String();

		private Str16String()
		{
		}

		public string Read(byte[] bytes, int offset, out int readSize)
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
			byte b2 = bytes[offset + 2];
			readSize = (b2 | (b << 8)) + 3;
			return global::MessagePack.StringEncoding.UTF8.GetString(bytes, offset + 3, b2 | (b << 8));
		}
	}
}
