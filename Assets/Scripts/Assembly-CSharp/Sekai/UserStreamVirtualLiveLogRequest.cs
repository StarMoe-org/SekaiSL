using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStreamVirtualLiveLogRequest
	{
		public const string ACCESS_TYPE_ENTER = "enter";

		public const string ACCESS_TYPE_LEAVE = "leave";

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("scheduleId")]
		public int scheduleId;

		[global::MessagePack.KeyAttribute("virtualLiveStageAccessType")]
		public string virtualLiveStageAccessType;

		[global::MessagePack.KeyAttribute("virtualLiveTransactionId")]
		public string virtualLiveTransactionId;

		[global::MessagePack.KeyAttribute("virtualLiveRoomId")]
		public string virtualLiveRoomId;

		[global::MessagePack.KeyAttribute("virtualLiveTicketId")]
		public int virtualLiveTicketId;
	}
}
