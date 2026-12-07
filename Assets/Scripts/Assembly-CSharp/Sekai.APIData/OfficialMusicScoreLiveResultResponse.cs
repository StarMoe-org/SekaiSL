using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class OfficialMusicScoreLiveResultResponse
	{
		[global::MessagePack.KeyAttribute("customMusicScoreId")]
		public string customMusicScoreId;

		[global::MessagePack.KeyAttribute("isReviewed")]
		public bool isReviewed;
	}
}
