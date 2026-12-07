using System.Linq;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	internal sealed class ContractlessStandardResolverAllowPrivateCore : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				global::MessagePack.IFormatterResolver[] resolvers = ContractlessStandardResolverAllowPrivateCore.resolvers;
				if (resolvers.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				global::MessagePack.Formatters.IMessagePackFormatter<T> messagePackFormatter;
				while (true)
				{
					messagePackFormatter = resolvers[(nint)num].GetFormatter<T>();
					if (messagePackFormatter != null)
					{
						break;
					}
					if (num2 + 1 >= resolvers.Length)
					{
						return;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				formatter = messagePackFormatter;
			}
		}

		public static readonly global::MessagePack.IFormatterResolver Instance = new ContractlessStandardResolverAllowPrivateCore();

		private static readonly global::MessagePack.IFormatterResolver[] resolvers = StandardResolverHelper.DefaultResolvers.Concat(new global::MessagePack.IFormatterResolver[0]).ToArray();

		private ContractlessStandardResolverAllowPrivateCore()
		{
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}
	}
}
