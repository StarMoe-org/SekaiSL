using System;

namespace MessagePack.Formatters
{
	public sealed class VersionFormatter : IMessagePackFormatter<global::System.Version>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::System.Version> Instance = new VersionFormatter();

		private VersionFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.Version value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			return global::MessagePack.MessagePackBinary.WriteString(ref bytes, offset, value.ToString());
		}

		public global::System.Version Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return null;
			}
			return new global::System.Version(global::MessagePack.MessagePackBinary.ReadString(bytes, offset, out readSize));
		}
	}
}
