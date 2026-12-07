using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveBeginnerScheduleStatus
	{
		[global::MessagePack.KeyAttribute("photonRoomName")]
		public string photonRoomName;

		[global::MessagePack.KeyAttribute("virtualLiveBeginnerScheduleId")]
		public int virtualLiveBeginnerScheduleId;

		[global::MessagePack.KeyAttribute("virtualLiveScheduleStatus")]
		public string virtualLiveScheduleStatus;

		[global::MessagePack.KeyAttribute("cheerPoint")]
		public long cheerPoint;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		
	}
}
