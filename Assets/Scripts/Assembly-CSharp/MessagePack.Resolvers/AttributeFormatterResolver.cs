using System;
using System.Reflection;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	public sealed class AttributeFormatterResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				global::MessagePack.MessagePackFormatterAttribute customAttribute = typeof(T).GetTypeInfo().GetCustomAttribute<global::MessagePack.MessagePackFormatterAttribute>();
				if (customAttribute == null)
				{
					return;
				}
				global::System.Type formatterType = customAttribute.FormatterType;
				object[] arguments = customAttribute.Arguments;
				object obj = ((arguments == null) ? global::System.Activator.CreateInstance(formatterType) : global::System.Activator.CreateInstance(formatterType, arguments));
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

		public static global::MessagePack.IFormatterResolver Instance = new AttributeFormatterResolver();

		private AttributeFormatterResolver()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
