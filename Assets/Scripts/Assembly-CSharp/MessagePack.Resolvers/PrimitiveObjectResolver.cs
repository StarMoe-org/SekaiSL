using System;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	public sealed class PrimitiveObjectResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				global::MessagePack.Formatters.IMessagePackFormatter<T> messagePackFormatter;
				if (!(typeof(T) == typeof(object)))
				{
					messagePackFormatter = null;
				}
				else
				{
					global::MessagePack.Formatters.IMessagePackFormatter<object> instance = global::MessagePack.Formatters.PrimitiveObjectFormatter.Instance;
					if (instance != null)
					{
						messagePackFormatter = instance as global::MessagePack.Formatters.IMessagePackFormatter<T>;
						if (messagePackFormatter == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						messagePackFormatter = null;
					}
				}
				formatter = messagePackFormatter;
			}
		}

		public static global::MessagePack.IFormatterResolver Instance = new PrimitiveObjectResolver();

		private PrimitiveObjectResolver()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
