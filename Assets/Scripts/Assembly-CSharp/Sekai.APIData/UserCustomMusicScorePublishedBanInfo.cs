using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScorePublishedBanInfo
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScoreId")]
		public string userCustomMusicScoreId;

		[global::MessagePack.KeyAttribute("message")]
		public string message;
	}
}
