using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveRankingResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("virtualLiveRankingResults")]
		public global::System.Collections.Generic.List<global::Sekai.UserVirtualLiveRankingResult> virtualLiveRankingResults;
	}
}
