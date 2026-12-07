using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiRoomKickoutRequest
	{
		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("targetUserId")]
		public long targetUserId;

		[global::MessagePack.KeyAttribute("withBlock")]
		public bool withBlock;
	}
}
