using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSNCResponse
	{
		[global::MessagePack.KeyAttribute("response")]
		public UserSNCParam response;
	}
}
