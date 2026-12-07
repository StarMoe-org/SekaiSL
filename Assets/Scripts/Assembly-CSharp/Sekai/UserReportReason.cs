using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserReportReason
	{
		[global::MessagePack.KeyAttribute("userReportReasonTypes")]
		public string[] userReportReasonTypes;

		[global::MessagePack.KeyAttribute("userReportLocation")]
		public string userReportLocation;
	}
}
