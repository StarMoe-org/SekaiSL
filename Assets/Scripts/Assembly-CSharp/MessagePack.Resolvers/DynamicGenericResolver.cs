using System;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	public sealed class DynamicGenericResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				object obj = global::MessagePack.Internal.DynamicGenericResolverGetFormatterHelper.GetFormatter(typeof(T));
				global::MessagePack.Formatters.IMessagePackFormatter<T> messagePackFormatter;
				if (obj != null)
				{
					messagePackFormatter = obj as global::MessagePack.Formatters.IMessagePackFormatter<T>;
					if (messagePackFormatter == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					messagePackFormatter = null;
				}
				formatter = messagePackFormatter;
				if (obj != null && !(obj is global::MessagePack.Formatters.IMessagePackFormatter<T>))
				{
					throw new global::System.InvalidCastException();
				}
			}
		}

		public static readonly global::MessagePack.IFormatterResolver Instance = new DynamicGenericResolver();

		private DynamicGenericResolver()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
