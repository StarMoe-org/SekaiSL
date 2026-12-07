using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionSubmitRequest
	{
		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("word")]
		public string word;

		[global::MessagePack.KeyAttribute("thumbnail")]
		public string thumbnail;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionSubmissionScope")]
		public string mysekaiHousingCompetitionSubmissionScope;

		[global::MessagePack.KeyAttribute("mysekaiHarvestSiteMysekaiPhenomenaId")]
		public int mysekaiHarvestSiteMysekaiPhenomenaId;
	}
}
