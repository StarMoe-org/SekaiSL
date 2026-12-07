using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostCustomProfileCommunityReportRequest
	{
		[global::MessagePack.KeyAttribute("userReportReason")]
		public UserReportReason userReportReason;
	}
}
