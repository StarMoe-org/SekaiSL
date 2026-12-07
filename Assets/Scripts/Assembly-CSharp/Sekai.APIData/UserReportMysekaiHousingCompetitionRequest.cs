using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserReportMysekaiHousingCompetitionRequest
	{
		[global::MessagePack.KeyAttribute("userReportReason")]
		public global::Sekai.UserReportReason userReportReason;

		[global::MessagePack.KeyAttribute("userMysekaiHousingCompetitionReportPartTypes")]
		public global::System.Collections.Generic.List<string> userMysekaiHousingCompetitionReportPartTypes;
	}
}
