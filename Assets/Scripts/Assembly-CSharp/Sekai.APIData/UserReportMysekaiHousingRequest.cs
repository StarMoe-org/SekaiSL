using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserReportMysekaiHousingRequest
	{
		[global::MessagePack.KeyAttribute("userReportReason")]
		public global::Sekai.UserReportReason userReportReason;

		[global::MessagePack.KeyAttribute("userMysekaiHousingReportPartTypes")]
		public global::System.Collections.Generic.List<string> userMysekaiHousingReportPartTypes;
	}
}
