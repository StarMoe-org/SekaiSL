using System;

namespace MessagePack.Decoders
{
	internal sealed class Str32String : IStringDecoder
	{
		internal static readonly IStringDecoder Instance = new Str32String();

		private Str32String()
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
			if ((uint)(offset + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 4) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			byte b = bytes[offset + 1];
			byte b2 = bytes[offset + 2];
			byte b3 = bytes[offset + 3];
			int num2 = bytes[offset + 4] | (b3 << 8) | (b2 << 16) | (b << 24);
			readSize = num2 + 5;
			return global::MessagePack.StringEncoding.UTF8.GetString(bytes, offset + 5, num2);
		}
	}
}
