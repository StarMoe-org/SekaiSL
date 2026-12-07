using System;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	public class GeneratedResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				object obj = GeneratedResolverGetFormatterHelper.GetFormatter(typeof(T));
				if (obj != null)
				{
					if (!(obj is global::MessagePack.Formatters.IMessagePackFormatter<T> messagePackFormatter))
					{
						throw new global::System.InvalidCastException();
					}
					formatter = messagePackFormatter;
					if (!(obj is global::MessagePack.Formatters.IMessagePackFormatter<T>))
					{
						throw new global::System.InvalidCastException();
					}
				}
			}
		}

		public static readonly global::MessagePack.IFormatterResolver Instance = new GeneratedResolver();

		private GeneratedResolver()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
