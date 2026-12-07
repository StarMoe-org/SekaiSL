using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserReportVirtualLiveChat
	{
		[global::MessagePack.KeyAttribute("postedUserId")]
		public long postedUserId;

		[global::MessagePack.KeyAttribute("postedUserName")]
		public string postedUserName;

		[global::MessagePack.KeyAttribute("postedMessage")]
		public string postedMessage;

		[global::MessagePack.KeyAttribute("report")]
		public bool report;

		[global::MessagePack.KeyAttribute("postedAt")]
		public long postedAt;
	}
}
