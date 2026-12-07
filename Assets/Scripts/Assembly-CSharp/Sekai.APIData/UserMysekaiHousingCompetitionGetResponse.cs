using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionGetResponse
	{
		[global::MessagePack.KeyAttribute("lotteryAt")]
		public long lotteryAt;

		[global::MessagePack.KeyAttribute("results")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement> results;
	}
}
