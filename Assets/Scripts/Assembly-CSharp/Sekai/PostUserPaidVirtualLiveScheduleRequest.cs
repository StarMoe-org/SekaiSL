using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostUserPaidVirtualLiveScheduleRequest
	{
		[global::MessagePack.KeyAttribute("streamingLiveChapterId")]
		public int? streamingLiveChapterId;
	}
}
