using System;

namespace Sekai.Service
{
	public class ServiceException : global::System.Exception
	{
		public int HttpStatusCode;

		public ServiceException(string message)
			: base(message)
		{
		}

		public ServiceException(int httpStatusCode, string message)
			: base(message)
		{
			HttpStatusCode = httpStatusCode;
		}
	}
}
