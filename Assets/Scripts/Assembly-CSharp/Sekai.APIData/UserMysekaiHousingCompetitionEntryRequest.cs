using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionEntryRequest
	{
		[global::MessagePack.KeyAttribute("isBackNumber")]
		public bool isBackNumber;

		[global::MessagePack.KeyAttribute("mysekaiOwnerUserSubmittedAt")]
		public long? mysekaiOwnerUserSubmittedAt;
	}
}
