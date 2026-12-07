using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserIPassInheritRequest
	{
		[global::MessagePack.KeyAttribute("password")]
		public string password;
	}
}
