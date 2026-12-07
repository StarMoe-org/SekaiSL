using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PutUserLoginStatusRequest
	{
		[global::MessagePack.KeyAttribute("loginStatus")]
		public string loginStatus;
	}
}
