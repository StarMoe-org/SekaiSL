using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveLogRequest
	{
		[global::MessagePack.KeyAttribute("virtualLiveStageAccessType")]
		public string virtualLiveStageAccessType;

		[global::MessagePack.KeyAttribute("virtualLiveTransactionId")]
		public string virtualLiveTransactionId;

		[global::MessagePack.KeyAttribute("virtualLiveRoomId")]
		public string virtualLiveRoomId;

		[global::MessagePack.KeyAttribute("virtualLivePlatformName")]
		public string virtualLivePlatformName;

		[global::MessagePack.KeyAttribute("virtualLiveTicketId")]
		public int virtualLiveTicketId;
	}
}
