namespace MessagePack.Formatters
{
	public sealed class NullableFormatter<T> : IMessagePackFormatter<T?>, IMessagePackFormatter where T : struct
	{
		public int Serialize(ref byte[] bytes, int offset, T? value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value.HasValue)
			{
				return formatterResolver.GetFormatterWithVerify<T>().Serialize(ref bytes, offset, ((T?)value).Value, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public T? Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			T? result;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				result = null;
			}
			else
			{
				T value = formatterResolver.GetFormatterWithVerify<T>().Deserialize(bytes, offset, formatterResolver, out readSize);
				result = null;
				result = value;
			}
			return result;
		}
	}
}
