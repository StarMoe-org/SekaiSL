namespace MessagePack.Formatters
{
	public class NullableNilFormatter : IMessagePackFormatter<global::MessagePack.Nil?>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::MessagePack.Nil?> Instance = new NullableNilFormatter();

		private NullableNilFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::MessagePack.Nil? value, global::MessagePack.IFormatterResolver typeResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::MessagePack.Nil? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver typeResolver, out int readSize)
		{
			global::MessagePack.Nil value = global::MessagePack.MessagePackBinary.ReadNil(bytes, offset, out readSize);
			global::MessagePack.Nil? nil = null;
			return value;
		}
	}
}
