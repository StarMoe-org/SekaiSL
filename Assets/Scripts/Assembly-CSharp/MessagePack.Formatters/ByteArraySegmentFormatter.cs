using System;

namespace MessagePack.Formatters
{
	public sealed class ByteArraySegmentFormatter : IMessagePackFormatter<global::System.ArraySegment<byte>>, IMessagePackFormatter
	{
		public static readonly ByteArraySegmentFormatter Instance = new ByteArraySegmentFormatter();

		private ByteArraySegmentFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.ArraySegment<byte> value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.Array != null)
			{
				return global::MessagePack.MessagePackBinary.WriteBytes(ref bytes, offset, value.Array, value.Offset, value.Count);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::System.ArraySegment<byte> Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::System.ArraySegment<byte> result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = default;
			}
			else
			{
				byte[] array = global::MessagePack.MessagePackBinary.ReadBytes(bytes, offset, out readSize);
				int count = array.Length;
				result = default;
				result = new global::System.ArraySegment<byte>(array, 0, count);
			}
			return result;
		}
	}
}
