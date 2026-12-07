using System;

namespace MessagePack
{
	internal class TinyJsonException : global::System.Exception
	{
		public TinyJsonException(string message)
			: base(message)
		{
		}
	}
}
