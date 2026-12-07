using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionGetBackNumberListResponse
	{
		[global::MessagePack.KeyAttribute("userMysekaiHousingCompetitionBackNumberList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionBackNumber> userMysekaiHousingCompetitionBackNumberList;
	}
}
