using MessagePack.Resolvers;
using MessagePack.Unity;

namespace MessagePack.Internal
{
	internal static class StandardResolverHelper
	{
		public static readonly global::MessagePack.IFormatterResolver[] DefaultResolvers;

		static StandardResolverHelper()
		{
			global::MessagePack.IFormatterResolver[] array = new global::MessagePack.IFormatterResolver[3]
			{
				global::MessagePack.Resolvers.BuiltinResolver.Instance,
				global::MessagePack.Resolvers.AttributeFormatterResolver.Instance,
				null
			};
			global::MessagePack.IFormatterResolver instance = global::MessagePack.Unity.UnityResolver.Instance;
			if (instance != null)
			{
				array[2] = instance;
				DefaultResolvers = array;
			}
			else
			{
				array[2] = instance;
				DefaultResolvers = array;
			}
		}
	}
}
