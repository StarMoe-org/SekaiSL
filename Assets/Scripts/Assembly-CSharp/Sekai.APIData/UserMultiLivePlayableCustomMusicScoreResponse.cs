using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiLivePlayableCustomMusicScoreResponse
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("userCustomMusicScores")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay> userCustomMusicScores;

		[global::MessagePack.KeyAttribute("officialCustomMusicScoreIds")]
		public global::System.Collections.Generic.List<string> officialCustomMusicScoreIds;
	}
}
