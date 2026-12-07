namespace CP
{
	public class HttpResult
	{
		public enum Status
		{
			None,
			Informational,
			Success,
			Redirection,
			ClientError,
			ServerError,
			Timeout,
			ConnectionError,
			Exception,
			WebException,
			Interrupted
		}

		public Status HttpStatus { get; private set; }

		public int StatusCode { get; private set; }

		public string StatusMessage { get; private set; }

		public string ErrorMessage { get; private set; }

		public HttpResult()
		{
			HttpStatus = Status.None;
		}

		public void SetHttpStatus(int statusCode, string statusMessage)
		{
			long num = ((long)((ulong)(statusCode * 1374389535L) >> 37 << 37) >> 37) & 0xFFFFFFFFL;
			StatusMessage = statusMessage;
			StatusCode = statusCode;
			if ((uint)((int)num + (int)((ulong)(statusCode * 1374389535L) >> 63) + -1) <= 4u)
			{
				HttpStatus = (Status)((int)num + (int)((ulong)(statusCode * 1374389535L) >> 63));
			}
		}

		public void SetResult(Status status, int statusCode, string statusMessage, string errorMessage)
		{
			HttpStatus = status;
			StatusCode = statusCode;
			StatusMessage = statusMessage;
			ErrorMessage = errorMessage;
		}

		public void SetStatus(Status status)
		{
			HttpStatus = status;
		}

		public void SetErrorMessage(string message)
		{
			ErrorMessage = message;
		}
	}
}
