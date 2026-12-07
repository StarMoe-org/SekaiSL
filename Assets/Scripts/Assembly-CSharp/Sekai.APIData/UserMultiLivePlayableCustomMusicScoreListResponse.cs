using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiLivePlayableCustomMusicScoreListResponse
	{
		[global::MessagePack.KeyAttribute("userMultiLivePlayableCustomMusicScores")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse> userMultiLivePlayableCustomMusicScores;
	}
}
