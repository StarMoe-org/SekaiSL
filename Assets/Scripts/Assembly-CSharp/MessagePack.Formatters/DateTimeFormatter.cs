using System;

namespace MessagePack.Formatters
{
	public sealed class DateTimeFormatter : IMessagePackFormatter<global::System.DateTime>, IMessagePackFormatter
	{
		public static readonly DateTimeFormatter Instance = new DateTimeFormatter();

		private DateTimeFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.DateTime value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteDateTime(ref bytes, offset, value);
		}

		public global::System.DateTime Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return global::MessagePack.MessagePackBinary.ReadDateTime(bytes, offset, out readSize);
		}
	}
}
