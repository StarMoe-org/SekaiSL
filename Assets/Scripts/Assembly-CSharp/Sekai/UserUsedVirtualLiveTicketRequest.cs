using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserUsedVirtualLiveTicketRequest
	{
		[global::MessagePack.KeyAttribute("virtualLiveTicketId")]
		public int virtualLiveTicketId;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualLiveScheduleId")]
		public int virtualLiveScheduleId;
	}
}
