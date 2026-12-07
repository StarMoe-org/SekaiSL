using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScoreInfo
	{
		[global::MessagePack.KeyAttribute("baseMusicScoreId")]
		public string baseMusicScoreId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("userCustomMusicScorePath")]
		public string userCustomMusicScorePath;
	}
}
