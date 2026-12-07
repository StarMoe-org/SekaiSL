using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetition
	{
		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionId")]
		public int mysekaiHousingCompetitionId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("word")]
		public string word;

		[global::MessagePack.KeyAttribute("thumbnailPath")]
		public string thumbnailPath;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionSubmissionScope")]
		public string mysekaiHousingCompetitionSubmissionScope;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionSearchId")]
		public string mysekaiHousingCompetitionSearchId;
	}
}
