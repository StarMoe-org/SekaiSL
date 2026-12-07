using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiNormalMissionRewardResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("obtainedRewards")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedRewards;
	}
}
