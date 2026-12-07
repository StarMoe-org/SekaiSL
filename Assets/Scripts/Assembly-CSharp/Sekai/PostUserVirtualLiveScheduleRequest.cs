using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostUserVirtualLiveScheduleRequest
	{
		[global::MessagePack.KeyAttribute("photonRoomName")]
		public string photonRoomName;
	}
}
