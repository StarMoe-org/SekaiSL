using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiHousingCompetition
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("submitStartAt")]
		public long submitStartAt;

		[global::MessagePack.KeyAttribute("reviewStartAt")]
		public long reviewStartAt;

		[global::MessagePack.KeyAttribute("submitEndAt")]
		public long submitEndAt;

		[global::MessagePack.KeyAttribute("aggregateAt")]
		public long aggregateAt;

		[global::MessagePack.KeyAttribute("backgroundImageAssetbundleFileName")]
		public string backgroundImageAssetbundleFileName;

		[global::MessagePack.KeyAttribute("backNumberAccentColorCode")]
		public string backNumberAccentColorCode;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionReviewRankId")]
		public int mysekaiHousingCompetitionReviewRankId;
	}
}
