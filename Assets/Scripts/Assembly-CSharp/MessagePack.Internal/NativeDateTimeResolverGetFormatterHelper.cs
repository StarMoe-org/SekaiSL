using System;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	internal static class NativeDateTimeResolverGetFormatterHelper
	{
		internal static object GetFormatter(global::System.Type t)
		{
			if (t == typeof(global::System.DateTime))
			{
				return global::MessagePack.Formatters.NativeDateTimeFormatter.Instance;
			}
			if (t == typeof(global::System.DateTime?))
			{
				return new global::MessagePack.Formatters.StaticNullableFormatter<global::System.DateTime>(global::MessagePack.Formatters.NativeDateTimeFormatter.Instance);
			}
			if (!(t == typeof(global::System.DateTime[])))
			{
				return null;
			}
			return global::MessagePack.Formatters.NativeDateTimeArrayFormatter.Instance;
		}
	}
}
