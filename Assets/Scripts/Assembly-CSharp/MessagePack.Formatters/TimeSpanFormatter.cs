using System;

namespace MessagePack.Formatters
{
	public sealed class TimeSpanFormatter : IMessagePackFormatter<global::System.TimeSpan>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::System.TimeSpan> Instance = new TimeSpanFormatter();

		private TimeSpanFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.TimeSpan value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, offset, value.Ticks);
		}

		public global::System.TimeSpan Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return new global::System.TimeSpan(global::MessagePack.MessagePackBinary.ReadInt64(bytes, offset, out readSize));
		}
	}
}
