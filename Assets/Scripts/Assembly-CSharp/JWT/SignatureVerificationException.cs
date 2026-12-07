using System;

namespace JWT
{
	public class SignatureVerificationException : global::System.Exception
	{
		public SignatureVerificationException(string message)
			: base(message)
		{
		}
	}
}
