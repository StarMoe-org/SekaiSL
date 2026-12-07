using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostStoryFavoriteCommunityReportRequest
	{
		[global::MessagePack.KeyAttribute("userReportReason")]
		public UserReportReason userReportReason;
	}
}
