using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CustomMusicScorePublishedSearchListResponse
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScorePublishedList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> userCustomMusicScorePublishedList;

		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreatorPublishedList")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse> customMusicScoreOfficialCreatorPublishedList;
	}
}
