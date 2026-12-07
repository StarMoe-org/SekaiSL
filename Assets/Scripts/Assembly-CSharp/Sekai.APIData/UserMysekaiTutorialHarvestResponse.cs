using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiTutorialHarvestResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> playerRankRewards;

		[global::MessagePack.KeyAttribute("userMysekaiTutorialMysekaiStaminaLimit")]
		public UserMysekaiTutorialMysekaiStaminaLimit userMysekaiTutorialMysekaiStaminaLimit;

		[global::MessagePack.KeyAttribute("isInBreakTime")]
		public bool isInBreakTime;
	}
}
