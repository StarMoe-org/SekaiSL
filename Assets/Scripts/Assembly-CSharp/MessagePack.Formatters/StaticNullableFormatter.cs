namespace MessagePack.Formatters
{
	public sealed class StaticNullableFormatter<T> : IMessagePackFormatter<T?>, IMessagePackFormatter where T : struct
	{
		private readonly IMessagePackFormatter<T> underlyingFormatter;

		public StaticNullableFormatter(IMessagePackFormatter<T> underlyingFormatter)
		{
			this.underlyingFormatter = underlyingFormatter;
		}

		public int Serialize(ref byte[] bytes, int offset, T? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return underlyingFormatter.Serialize(ref bytes, offset, ((T?)value).Value, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public T? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return null;
			}
			T value = underlyingFormatter.Deserialize(bytes, offset, formatterResolver, out readSize);
			T? val = null;
			return value;
		}
	}
}
