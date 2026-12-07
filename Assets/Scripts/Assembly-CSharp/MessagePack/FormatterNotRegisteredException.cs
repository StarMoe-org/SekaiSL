using System;

namespace MessagePack
{
	public class FormatterNotRegisteredException : global::System.Exception
	{
		public FormatterNotRegisteredException(string message)
			: base(message)
		{
		}
	}
}
