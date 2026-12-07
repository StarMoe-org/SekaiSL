using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiRoomMigrateRequest
	{
		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;
	}
}
