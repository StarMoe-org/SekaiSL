using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteBulkHarvestResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("obtainedDropResources")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedDropResources;

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> playerRankRewards;

		[global::MessagePack.KeyAttribute("isInBreakTime")]
		public bool isInBreakTime;
	}
}
