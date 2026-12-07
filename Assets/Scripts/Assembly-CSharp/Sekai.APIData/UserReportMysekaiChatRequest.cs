using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserReportMysekaiChatRequest
	{
		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("userReportChats")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> userReportChats;

		[global::MessagePack.KeyAttribute("userReportReason")]
		public global::Sekai.UserReportReason userReportReason;
	}
}
