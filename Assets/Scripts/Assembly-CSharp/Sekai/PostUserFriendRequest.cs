using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostUserFriendRequest
	{
		[global::MessagePack.KeyAttribute("message")]
		public string message = string.Empty;

		[global::MessagePack.KeyAttribute("friendRequestSentLocation")]
		public string sentLocation = string.Empty;
	}
}
