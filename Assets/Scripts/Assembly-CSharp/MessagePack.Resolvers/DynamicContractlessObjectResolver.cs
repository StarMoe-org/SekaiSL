using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	public sealed class DynamicContractlessObjectResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				if (typeof(T) == typeof(object))
				{
					return;
				}
				global::System.Reflection.TypeInfo typeInfo = typeof(T).GetTypeInfo();
				if (typeInfo.IsInterface)
				{
					return;
				}
				object obj;
				if (typeInfo.IsNullable())
				{
					global::System.Reflection.TypeInfo typeInfo2 = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicContractlessObjectResolver).TypeHandle);
					object formatterDynamic = Instance.GetFormatterDynamic(typeInfo2.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					obj = global::System.Activator.CreateInstance(typeof(global::MessagePack.Formatters.StaticNullableFormatter<>).MakeGenericType(typeInfo2.AsType()), formatterDynamic);
				}
				else if (typeInfo.IsAnonymous())
				{
					obj = global::MessagePack.Internal.DynamicObjectTypeBuilder.BuildFormatterToDynamicMethod(typeof(T), forceStringKey: true, contractless: true, allowPrivate: false);
				}
				else
				{
					global::System.Reflection.TypeInfo typeInfo3 = global::MessagePack.Internal.DynamicObjectTypeBuilder.BuildType(assembly, typeof(T), forceStringKey: true, contractless: true);
					if (typeInfo3 == null)
					{
						return;
					}
					obj = global::System.Activator.CreateInstance(typeInfo3.AsType());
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

		public static readonly DynamicContractlessObjectResolver Instance;

		private const string ModuleName = "MessagePack.Resolvers.DynamicContractlessObjectResolver";

		private static readonly global::MessagePack.Internal.DynamicAssembly assembly;

		private DynamicContractlessObjectResolver()
		{
		}

		static DynamicContractlessObjectResolver()
		{
			Instance = new DynamicContractlessObjectResolver();
			global::MessagePack.Internal.DynamicAssembly dynamicAssembly = new global::MessagePack.Internal.DynamicAssembly("MessagePack.Resolvers.DynamicContractlessObjectResolver");
			throw null;
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
