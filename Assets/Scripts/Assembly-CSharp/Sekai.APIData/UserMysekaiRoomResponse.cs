using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiRoomResponse
	{
		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;
	}
}
