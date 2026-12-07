using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugAddFriendAPIRequest
	{
		[global::MessagePack.KeyAttribute("createFriendNum")]
		public int createFriendNum;

		[global::MessagePack.KeyAttribute("isProfileDecorated")]
		public bool isProfileDecorated;
	}
}
