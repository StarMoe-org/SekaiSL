using System;

namespace JsonFx.Json
{
	public class JsonTypeCoercionException : global::System.ArgumentException
	{
		public JsonTypeCoercionException(string message)
			: base(message)
		{
		}

		public JsonTypeCoercionException(string message, global::System.Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
