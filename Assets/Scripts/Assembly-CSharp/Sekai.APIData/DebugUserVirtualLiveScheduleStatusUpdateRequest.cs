using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserVirtualLiveScheduleStatusUpdateRequest
	{
		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualLiveScheduleId")]
		public int virtualLiveScheduleId;
	}
}
