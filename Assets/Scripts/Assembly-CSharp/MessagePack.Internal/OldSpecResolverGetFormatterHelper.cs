using System;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	internal static class OldSpecResolverGetFormatterHelper
	{
		internal static object GetFormatter(global::System.Type t)
		{
			if (t == typeof(string))
			{
				return global::MessagePack.Formatters.OldSpecStringFormatter.Instance;
			}
			if (t == typeof(string[]))
			{
				return new global::MessagePack.Formatters.ArrayFormatter<string>();
			}
			if (!(t == typeof(byte[])))
			{
				return null;
			}
			return global::MessagePack.Formatters.OldSpecBinaryFormatter.Instance;
		}
	}
}
