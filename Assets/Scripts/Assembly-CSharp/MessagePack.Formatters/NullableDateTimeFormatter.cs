using System;

namespace MessagePack.Formatters
{
	public sealed class NullableDateTimeFormatter : IMessagePackFormatter<global::System.DateTime?>, IMessagePackFormatter
	{
		public static readonly NullableDateTimeFormatter Instance = new NullableDateTimeFormatter();

		private NullableDateTimeFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.DateTime? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return global::MessagePack.MessagePackBinary.WriteDateTime(ref bytes, offset, ((global::System.DateTime?)value).Value);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::System.DateTime? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::System.DateTime? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				global::System.DateTime value = global::MessagePack.MessagePackBinary.ReadDateTime(bytes, offset, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
