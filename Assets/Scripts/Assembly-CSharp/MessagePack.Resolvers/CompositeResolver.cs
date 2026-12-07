using System;
using System.Reflection;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	public sealed class CompositeResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				global::MessagePack.Formatters.IMessagePackFormatter[] formatters = CompositeResolver.formatters;
				isFreezed = true;
				if (formatters.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::MessagePack.Formatters.IMessagePackFormatter messagePackFormatter = formatters[(nint)num];
						foreach (global::System.Type implementedInterface in messagePackFormatter.GetType().GetTypeInfo().ImplementedInterfaces)
						{
							global::System.Reflection.TypeInfo typeInfo = implementedInterface.GetTypeInfo();
							if (!typeInfo.IsGenericType || !(typeInfo.GenericTypeArguments[0] == typeof(T)))
							{
								continue;
							}
							if (!(messagePackFormatter is global::MessagePack.Formatters.IMessagePackFormatter<T> messagePackFormatter2))
							{
								throw new global::System.InvalidCastException();
							}
							formatter = messagePackFormatter2;
							if (!(messagePackFormatter is global::MessagePack.Formatters.IMessagePackFormatter<T>))
							{
								throw new global::System.InvalidCastException();
							}
							return;
						}
						if (num2 + 1 >= formatters.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				global::MessagePack.IFormatterResolver[] resolvers = CompositeResolver.resolvers;
				if (resolvers.Length < 1)
				{
					return;
				}
				long num3 = 0L;
				int num4 = 0;
				global::MessagePack.Formatters.IMessagePackFormatter<T> messagePackFormatter3;
				while (true)
				{
					messagePackFormatter3 = resolvers[(nint)num3].GetFormatter<T>();
					if (messagePackFormatter3 != null)
					{
						break;
					}
					if (num4 + 1 >= resolvers.Length)
					{
						return;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
				formatter = messagePackFormatter3;
			}
		}

		public static readonly CompositeResolver Instance = new CompositeResolver();

		private static bool isFreezed = false;

		private static global::MessagePack.Formatters.IMessagePackFormatter[] formatters = new global::MessagePack.Formatters.IMessagePackFormatter[0];

		private static global::MessagePack.IFormatterResolver[] resolvers = new global::MessagePack.IFormatterResolver[0];

		private CompositeResolver()
		{
		}

		public static void Register(params global::MessagePack.IFormatterResolver[] resolvers)
		{
			if (!isFreezed)
			{
				CompositeResolver.resolvers = resolvers;
				return;
			}
			throw new global::System.InvalidOperationException("Register must call on startup(before use GetFormatter<T>).");
		}

		public static void Register(params global::MessagePack.Formatters.IMessagePackFormatter[] formatters)
		{
			if (!isFreezed)
			{
				CompositeResolver.formatters = formatters;
				return;
			}
			throw new global::System.InvalidOperationException("Register must call on startup(before use GetFormatter<T>).");
		}

		public static void Register(global::MessagePack.Formatters.IMessagePackFormatter[] formatters, global::MessagePack.IFormatterResolver[] resolvers)
		{
			if (!isFreezed)
			{
				CompositeResolver.resolvers = resolvers;
				CompositeResolver.formatters = formatters;
				return;
			}
			throw new global::System.InvalidOperationException("Register must call on startup(before use GetFormatter<T>).");
		}

		public static void RegisterAndSetAsDefault(params global::MessagePack.IFormatterResolver[] resolvers)
		{
			Register(resolvers);
			global::MessagePack.MessagePackSerializer.SetDefaultResolver(Instance);
		}

		public static void RegisterAndSetAsDefault(params global::MessagePack.Formatters.IMessagePackFormatter[] formatters)
		{
			Register(formatters);
			global::MessagePack.MessagePackSerializer.SetDefaultResolver(Instance);
		}

		public static void RegisterAndSetAsDefault(global::MessagePack.Formatters.IMessagePackFormatter[] formatters, global::MessagePack.IFormatterResolver[] resolvers)
		{
			Register(formatters);
			Register(resolvers);
			global::MessagePack.MessagePackSerializer.SetDefaultResolver(Instance);
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
