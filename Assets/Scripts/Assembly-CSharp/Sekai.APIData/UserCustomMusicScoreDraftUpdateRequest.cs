using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScoreDraftUpdateRequest
	{
		[global::MessagePack.KeyAttribute("baseMusicScoreId")]
		public string baseMusicScoreId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("userCustomMusicScoreJsonGzipBase64")]
		public string userCustomMusicScoreJsonGzipBase64;

		[global::MessagePack.KeyAttribute("memo")]
		public string memo;

		[global::MessagePack.KeyAttribute("baseMusicDifficultyId")]
		public int baseMusicDifficultyId;
	}
}
