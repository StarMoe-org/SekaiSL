using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBanInfo
	{
		[global::MessagePack.KeyAttribute("message")]
		public string message;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;
	}
}
