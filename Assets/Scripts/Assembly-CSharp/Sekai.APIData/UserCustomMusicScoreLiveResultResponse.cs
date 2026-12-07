using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScoreLiveResultResponse
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("userName")]
		public string userName;

		[global::MessagePack.KeyAttribute("customMusicScoreId")]
		public string customMusicScoreId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("playLevel")]
		public int playLevel;

		[global::MessagePack.KeyAttribute("isReviewed")]
		public bool isReviewed;
	}
}
