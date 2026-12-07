using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserInheritRequest
	{
		[global::MessagePack.KeyAttribute("platformCredentialJwt")]
		public string platformCredentialJwt;
	}
}
