using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostVirtualLiveCommunityReportRequest
	{
		[global::MessagePack.KeyAttribute("virtualLiveScheduleId")]
		public int virtualLiveScheduleId;

		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("virtualLiveType")]
		public string virtualLiveType;

		[global::MessagePack.KeyAttribute("userReportVirtualLiveChats")]
		public UserReportVirtualLiveChat[] userReportVirtualLiveChats;

		[global::MessagePack.KeyAttribute("userReportReason")]
		public UserReportReason userReportReason;
	}
}
