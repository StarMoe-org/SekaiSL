using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScoreDraftListResponse
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScoreDrafts")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScoreDraft> userCustomMusicScoreDrafts;
	}
}
