using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriendRequestCacheData
	{
		[global::MessagePack.KeyAttribute("opponentUserId")]
		public long opponentUserId;

		[global::MessagePack.KeyAttribute("requestExpiredAt")]
		public long requestExpiredAt;
	}
}
