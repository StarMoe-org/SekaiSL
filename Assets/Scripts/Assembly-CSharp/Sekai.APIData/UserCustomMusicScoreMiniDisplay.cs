using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScoreMiniDisplay
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScoreId")]
		public string userCustomMusicScoreId;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("authorId")]
		public long authorId;

		[global::MessagePack.KeyAttribute("authorName")]
		public string authorName;

		[global::MessagePack.KeyAttribute("playLevel")]
		public int playLevel;

		[global::MessagePack.KeyAttribute("musicDifficulty")]
		public string musicDifficulty;

		[global::MessagePack.KeyAttribute("userCustomMusicScorePath")]
		public string userCustomMusicScorePath;
	}
}
