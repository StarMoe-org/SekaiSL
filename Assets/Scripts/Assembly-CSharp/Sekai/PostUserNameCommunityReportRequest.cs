using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostUserNameCommunityReportRequest
	{
		[global::MessagePack.KeyAttribute("userReportReason")]
		public UserReportReason userReportReason;
	}
}
