using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiHousingCompetitionBackNumberTopListResponse
	{
		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionBackNumberTopList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse> mysekaiHousingCompetitionBackNumberTopList;
	}
}
