using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFriend
	{
		[global::MessagePack.KeyAttribute("opponentUserId")]
		public long opponentUserId;

		[global::MessagePack.KeyAttribute("message")]
		public string message = string.Empty;

		[global::MessagePack.KeyAttribute("friendStatus")]
		public string friendStatus = string.Empty;

		[global::MessagePack.KeyAttribute("isFavorite")]
		public bool isFavorite;

		[global::MessagePack.KeyAttribute("requestExpiredAt")]
		public long requestExpiredAt;

		[global::MessagePack.KeyAttribute("approvedAt")]
		public long approvedAt;

		[global::MessagePack.KeyAttribute("opponentUserFriendProfile")]
		public UserFriendProfile opponentUserFriendProfile;

		[global::MessagePack.KeyAttribute("userLoginStatus")]
		public UserLoginStatus userLoginStatus;

		
	}
}
