using System;
using MessagePack.Formatters;

namespace MessagePack.Unity
{
	public class UnityResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				object obj = UnityResolveryResolverGetFormatterHelper.GetFormatter(typeof(T));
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

		public static global::MessagePack.IFormatterResolver Instance = new UnityResolver();

		private UnityResolver()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
