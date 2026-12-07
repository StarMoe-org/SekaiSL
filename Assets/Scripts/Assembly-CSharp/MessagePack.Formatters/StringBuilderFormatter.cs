using System.Text;

namespace MessagePack.Formatters
{
	public sealed class StringBuilderFormatter : IMessagePackFormatter<global::System.Text.StringBuilder>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::System.Text.StringBuilder> Instance = new StringBuilderFormatter();

		private StringBuilderFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.Text.StringBuilder value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				return global::MessagePack.MessagePackBinary.WriteString(ref bytes, offset, value.ToString());
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::System.Text.StringBuilder Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return null;
			}
			return new global::System.Text.StringBuilder(global::MessagePack.MessagePackBinary.ReadString(bytes, offset, out readSize));
		}
	}
}
