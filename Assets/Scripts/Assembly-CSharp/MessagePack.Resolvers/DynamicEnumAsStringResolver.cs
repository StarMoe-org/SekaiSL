using System;
using System.Reflection;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	public sealed class DynamicEnumAsStringResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				global::System.Reflection.TypeInfo typeInfo = typeof(T).GetTypeInfo();
				object obj;
				if (typeInfo.IsNullable())
				{
					global::System.Reflection.TypeInfo typeInfo2 = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					if (!typeInfo2.IsEnum)
					{
						return;
					}
					object formatterDynamic = Instance.GetFormatterDynamic(typeInfo2.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					obj = global::System.Activator.CreateInstance(typeof(global::MessagePack.Formatters.StaticNullableFormatter<>).MakeGenericType(typeInfo2.AsType()), formatterDynamic);
				}
				else
				{
					if (!typeInfo.IsEnum)
					{
						return;
					}
					obj = new global::MessagePack.Formatters.EnumAsStringFormatter<T>();
				}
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

		public static readonly global::MessagePack.IFormatterResolver Instance = new DynamicEnumAsStringResolver();

		private DynamicEnumAsStringResolver()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
