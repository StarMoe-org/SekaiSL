using System;

namespace MessagePack.Formatters
{
	public sealed class UriFormatter : IMessagePackFormatter<global::System.Uri>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::System.Uri> Instance = new UriFormatter();

		private UriFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.Uri value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			return global::MessagePack.MessagePackBinary.WriteString(ref bytes, offset, value.ToString());
		}

		public global::System.Uri Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return null;
			}
			return new global::System.Uri(global::MessagePack.MessagePackBinary.ReadString(bytes, offset, out readSize), global::System.UriKind.RelativeOrAbsolute);
		}
	}
}
