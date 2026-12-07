using System;
using System.Reflection;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	public sealed class DynamicObjectResolverAllowPrivate : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				global::System.Reflection.TypeInfo typeInfo = typeof(T).GetTypeInfo();
				if (typeInfo.IsInterface)
				{
					return;
				}
				object obj;
				if (typeInfo.IsNullable())
				{
					global::System.Reflection.TypeInfo typeInfo2 = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					object formatterDynamic = Instance.GetFormatterDynamic(typeInfo2.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					obj = global::System.Activator.CreateInstance(typeof(global::MessagePack.Formatters.StaticNullableFormatter<>).MakeGenericType(typeInfo2.AsType()), formatterDynamic);
				}
				else
				{
					bool flag = typeInfo.IsAnonymous();
					global::System.Type typeFromHandle = typeof(T);
					bool forceStringKey;
					bool contractless;
					bool allowPrivate;
					if (!flag)
					{
						forceStringKey = false;
						contractless = false;
						allowPrivate = true;
					}
					else
					{
						forceStringKey = true;
						contractless = true;
						allowPrivate = false;
					}
					obj = global::MessagePack.Internal.DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeFromHandle, forceStringKey, contractless, allowPrivate);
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
				if (obj == null || obj is global::MessagePack.Formatters.IMessagePackFormatter<T>)
				{
					return;
				}
				throw new global::System.InvalidCastException();
			}
		}

		public static readonly DynamicObjectResolverAllowPrivate Instance = new DynamicObjectResolverAllowPrivate();

		private DynamicObjectResolverAllowPrivate()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
