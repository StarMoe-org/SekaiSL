using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	public sealed class ContractlessStandardResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				formatter = ((!(typeof(T) == typeof(object))) ? global::MessagePack.Internal.ContractlessStandardResolverCore.Instance.GetFormatter<T>() : PrimitiveObjectResolver.Instance.GetFormatter<T>());
			}
		}

		public static readonly global::MessagePack.IFormatterResolver Instance = new ContractlessStandardResolver();

		private ContractlessStandardResolver()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
