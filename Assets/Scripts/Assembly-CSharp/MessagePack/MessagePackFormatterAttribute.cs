using System;

namespace MessagePack
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class | global::System.AttributeTargets.Struct | global::System.AttributeTargets.Enum | global::System.AttributeTargets.Property | global::System.AttributeTargets.Field | global::System.AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
	public class MessagePackFormatterAttribute : global::System.Attribute
	{
		public global::System.Type FormatterType { get; private set; }

		public object[] Arguments { get; private set; }

		public MessagePackFormatterAttribute(global::System.Type formatterType)
		{
			FormatterType = formatterType;
		}

		public MessagePackFormatterAttribute(global::System.Type formatterType, params object[] arguments)
		{
			FormatterType = formatterType;
			Arguments = arguments;
		}
	}
}
