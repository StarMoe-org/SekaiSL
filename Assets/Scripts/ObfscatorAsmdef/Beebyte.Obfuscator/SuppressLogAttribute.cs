using System;

namespace Beebyte.Obfuscator
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Method)]
	public class SuppressLogAttribute : global::System.Attribute
	{
		private readonly MessageCode _messageCode;

		private SuppressLogAttribute()
		{
		}

		public SuppressLogAttribute(MessageCode messageCode)
		{
			_messageCode = messageCode;
		}
	}
}
