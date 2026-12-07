using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CustomMusicScoreOfficialCreatorPublishedResponse
	{
		[global::MessagePack.KeyAttribute("customMusicScoreId")]
		public string customMusicScoreId;

		[global::MessagePack.KeyAttribute("reviewCount")]
		public int reviewCount;

		[global::MessagePack.KeyAttribute("playCount")]
		public int playCount;

		[global::MessagePack.KeyAttribute("fullComboRate")]
		public float fullComboRate;

		[global::MessagePack.KeyAttribute("customMusicScoreSearchSortValue")]
		public float customMusicScoreSearchSortValue;

		[global::MessagePack.KeyAttribute("playResult")]
		public string playResult;

		[global::MessagePack.KeyAttribute("isReviewed")]
		public bool isReviewed;

		[global::MessagePack.KeyAttribute("isReviewAllowed")]
		public bool isReviewAllowed;
	}
}
