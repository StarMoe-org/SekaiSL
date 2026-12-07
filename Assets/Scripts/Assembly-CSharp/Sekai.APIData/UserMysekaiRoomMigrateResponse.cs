using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiRoomMigrateResponse
	{
		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;
	}
}
