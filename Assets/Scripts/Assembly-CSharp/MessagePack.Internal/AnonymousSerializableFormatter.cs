using System;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	internal class AnonymousSerializableFormatter<T> : global::MessagePack.Formatters.IMessagePackFormatter<T>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly byte[][] stringByteKeysField;

		private readonly object[] serializeCustomFormatters;

		private readonly object[] deserializeCustomFormatters;

		private readonly AnonymousSerializeFunc<T> serialize;

		private readonly AnonymousDeserializeFunc<T> deserialize;

		public AnonymousSerializableFormatter(byte[][] stringByteKeysField, object[] serializeCustomFormatters, object[] deserializeCustomFormatters, AnonymousSerializeFunc<T> serialize, AnonymousDeserializeFunc<T> deserialize)
		{
			this.stringByteKeysField = stringByteKeysField;
			this.serializeCustomFormatters = serializeCustomFormatters;
			this.deserializeCustomFormatters = deserializeCustomFormatters;
			this.serialize = serialize;
			this.deserialize = deserialize;
		}

		public int Serialize(ref byte[] bytes, int offset, T value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			AnonymousSerializeFunc<T> anonymousSerializeFunc = serialize;
			if (anonymousSerializeFunc != null)
			{
				return anonymousSerializeFunc(stringByteKeysField, serializeCustomFormatters, ref bytes, offset, value, formatterResolver);
			}
			throw new global::System.InvalidOperationException(GetType().Name + " does not support Serialize.");
		}

		public T Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			AnonymousDeserializeFunc<T> anonymousDeserializeFunc = deserialize;
			if (anonymousDeserializeFunc != null)
			{
				return anonymousDeserializeFunc(deserializeCustomFormatters, bytes, offset, formatterResolver, out readSize);
			}
			throw new global::System.InvalidOperationException(GetType().Name + " does not support Deserialize.");
		}
	}
}
