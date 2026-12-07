using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionReviewRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiOwnerUserSubmittedAt")]
		public long mysekaiOwnerUserSubmittedAt;
	}
}
