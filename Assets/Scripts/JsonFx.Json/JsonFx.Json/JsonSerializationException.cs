using System;

namespace JsonFx.Json
{
	public class JsonSerializationException : global::System.InvalidOperationException
	{
		public JsonSerializationException(string message)
			: base(message)
		{
		}
	}
}
