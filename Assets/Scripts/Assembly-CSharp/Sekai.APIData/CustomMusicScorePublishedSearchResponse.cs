using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CustomMusicScorePublishedSearchResponse
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScoreInfoJson")]
		public UserCustomMusicScorePublishedResponse userCustomMusicScoreInfoJson;

		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreatorPublishedResponseJson")]
		public CustomMusicScoreOfficialCreatorPublishedResponse customMusicScoreOfficialCreatorPublishedResponseJson;
	}
}
