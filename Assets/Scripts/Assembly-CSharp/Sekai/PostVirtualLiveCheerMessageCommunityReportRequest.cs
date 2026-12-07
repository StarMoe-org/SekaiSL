using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostVirtualLiveCheerMessageCommunityReportRequest
	{
		[global::MessagePack.KeyAttribute("virtualLiveScheduleId")]
		public int virtualLiveScheduleId;

		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("virtualLiveType")]
		public string virtualLiveType;

		[global::MessagePack.KeyAttribute("userReportVirtualLiveChat")]
		public UserReportVirtualLiveChat userReportVirtualLiveChat;

		[global::MessagePack.KeyAttribute("userReportReason")]
		public UserReportReason userReportReason;
	}
}
