using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Threading;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	public sealed class DynamicEnumResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				global::System.Reflection.TypeInfo typeInfo = typeof(T).GetTypeInfo();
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
					object obj = global::System.Activator.CreateInstance(typeof(global::MessagePack.Formatters.StaticNullableFormatter<>).MakeGenericType(typeInfo2.AsType()), formatterDynamic);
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
				else if (typeInfo.IsEnum)
				{
					global::System.Reflection.TypeInfo typeInfo3 = BuildType(typeof(T));
				}
			}
		}

		public static readonly DynamicEnumResolver Instance;

		private const string ModuleName = "MessagePack.Resolvers.DynamicEnumResolver";

		private static readonly global::MessagePack.Internal.DynamicAssembly assembly;

		private static int nameSequence;

		private DynamicEnumResolver()
		{
		}

		static DynamicEnumResolver()
		{
			Instance = new DynamicEnumResolver();
			nameSequence = 0;
			global::MessagePack.Internal.DynamicAssembly dynamicAssembly = new global::MessagePack.Internal.DynamicAssembly("MessagePack.Resolvers.DynamicEnumResolver");
			throw null;
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}

		private static global::System.Reflection.TypeInfo BuildType(global::System.Type enumType)
		{
			global::System.Type underlyingType = global::System.Enum.GetUnderlyingType(enumType);
			global::System.Type type = typeof(global::MessagePack.Formatters.IMessagePackFormatter<>).MakeGenericType(enumType);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicEnumResolver).TypeHandle);
			global::System.Reflection.Emit.TypeBuilder typeBuilder = assembly.DefineType("MessagePack.Formatters." + enumType.FullName.Replace(".", "_") + "Formatter" + global::System.Threading.Interlocked.Increment(ref nameSequence), global::System.Reflection.TypeAttributes.NotPublic, null, new global::System.Type[1] { type });
			global::System.Type typeFromHandle = typeof(int);
			global::System.Type[] array = new global::System.Type[4]
			{
				typeof(byte[]).MakeByRefType(),
				typeof(int),
				enumType,
				null
			};
			global::System.Type typeFromHandle2 = typeof(global::MessagePack.IFormatterResolver);
			global::System.Reflection.Emit.MethodBuilder methodBuilder;
			if (typeFromHandle2 is not null)
			{
				array[3] = typeFromHandle2;
				methodBuilder = typeBuilder.DefineMethod("Serialize", global::System.Reflection.MethodAttributes.PrivateScope, typeFromHandle, array);
				throw null;
			}
			array[3] = typeFromHandle2;
			methodBuilder = typeBuilder.DefineMethod("Serialize", global::System.Reflection.MethodAttributes.PrivateScope, typeFromHandle, array);
			throw null;
		}
	}
}
