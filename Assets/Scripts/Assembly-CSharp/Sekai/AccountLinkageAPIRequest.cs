using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class AccountLinkageAPIRequest
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("credentialJwt")]
		public string credentialJwt;

		public AccountLinkageAPIRequest(long userId, string credentialJwt)
		{
			this.credentialJwt = credentialJwt;
			this.userId = userId;
		}
	}
}
