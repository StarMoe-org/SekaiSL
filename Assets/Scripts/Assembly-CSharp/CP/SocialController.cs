using System;

namespace CP
{
	public class SocialController
	{
		public enum LoginStatus
		{
			None,
			Login,
			GetSignature,
			Complete,
			Failed,
			Logout
		}

		public const string INHERIT_VERIFY_TOKEN_SECRET_KEY = "dRmS5U3jP9XJDFzoI7eeXhzT826v2qJRO9n14h9JR1phTL6so3v7YBiODRdrrfMOl3Y8FOI3pS5UTYC5";

		public string SocialId { get; protected set; }

		public string PlatformCredentialId { get; protected set; }

		public LoginStatus CurrentLoginStatus { get; protected set; }

		public bool IsLoginCompleted => CurrentLoginStatus == LoginStatus.Complete;

		public bool InLoginProcess => (uint)(CurrentLoginStatus + -1) < 2u;

		public virtual void Initialize()
		{
			SocialId = string.Empty;
			PlatformCredentialId = string.Empty;
			CurrentLoginStatus = LoginStatus.None;
		}

		public virtual void Login(global::System.Action<bool> onFinished)
		{
		}

		public virtual void Logout(global::System.Action<bool> onFinished)
		{
		}

		public virtual void GetSignature(global::System.Action<bool> onFinished)
		{
		}

		public virtual string GetInheritVerifyToken()
		{
			return string.Empty;
		}
	}
}
