using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionIdSearchResponse
	{
		[global::MessagePack.KeyAttribute("mysekaiOwnerUserId")]
		public long mysekaiOwnerUserId;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionId")]
		public int mysekaiHousingCompetitionId;

		[global::MessagePack.KeyAttribute("mysekaiOwnerUserName")]
		public string mysekaiOwnerUserName;

		[global::MessagePack.KeyAttribute("userMysekaiHousingCompetitionName")]
		public string userMysekaiHousingCompetitionName;

		[global::MessagePack.KeyAttribute("userMysekaiHousingCompetitionWord")]
		public string userMysekaiHousingCompetitionWord;

		[global::MessagePack.KeyAttribute("thumbnailPath")]
		public string thumbnailPath;

		[global::MessagePack.KeyAttribute("submittedAt")]
		public long submittedAt;
	}
}
