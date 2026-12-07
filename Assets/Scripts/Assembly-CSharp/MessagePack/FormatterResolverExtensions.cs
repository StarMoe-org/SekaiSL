using System;
using System.Reflection;
using MessagePack.Formatters;

namespace MessagePack
{
	public static class FormatterResolverExtensions
	{
		public static global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatterWithVerify<T>(this IFormatterResolver resolver)
		{
			global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;
			global::System.Exception ex2;
			try
			{
				formatter = resolver.GetFormatter<T>();
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (ex2 is global::System.TypeInitializationException)
				{
					while (true)
					{
						global::System.Exception innerException = ex2.InnerException;
						if (innerException == null)
						{
							break;
						}
						ex2 = innerException;
					}
					throw ex2;
				}
				throw ex2;
			}
			if (formatter != null)
			{
				return formatter;
			}
			ex2 = new FormatterNotRegisteredException(typeof(T).FullName + " is not registered in this resolver. resolver:" + resolver.GetType().Name);
			throw ex2;
		}

		public static object GetFormatterDynamic(this IFormatterResolver resolver, global::System.Type type)
		{
			global::System.Reflection.MethodInfo runtimeMethod = typeof(IFormatterResolver).GetRuntimeMethod("GetFormatter", global::System.Type.EmptyTypes);
			global::System.Type[] array = new global::System.Type[1];
			if (type is not null)
			{
				array[0] = type;
				return runtimeMethod.MakeGenericMethod(array).Invoke(resolver, null);
			}
			array[0] = type;
			return runtimeMethod.MakeGenericMethod(array).Invoke(resolver, null);
		}
	}
}
