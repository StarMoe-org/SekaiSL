using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiHousingCompetitionReviewCountResponse
	{
		[global::MessagePack.KeyAttribute("reviewCount")]
		public int reviewCount;
	}
}
