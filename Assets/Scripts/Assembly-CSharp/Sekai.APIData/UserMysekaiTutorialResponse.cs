using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiTutorialResponse
	{
		[global::MessagePack.KeyAttribute("mysekaiTutorialSectionId")]
		public int mysekaiTutorialSectionId;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaId")]
		public int mysekaiPhenomenaId;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiStaminaLimitGroupId")]
		public int mysekaiTutorialMysekaiStaminaLimitGroupId;

		[global::MessagePack.KeyAttribute("spawnedMysekaiSiteIds")]
		public global::System.Collections.Generic.List<int> spawnedMysekaiSiteIds;

		[global::MessagePack.KeyAttribute("obtainedResources")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedResources;

		[global::MessagePack.KeyAttribute("obtainedMysekaiNormalMissionRewards")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedMysekaiNormalMissionRewards;

		[global::MessagePack.KeyAttribute("releasedMysekaiPhenomenaIds")]
		public global::System.Collections.Generic.List<int> releasedMysekaiPhenomenaIds;

		[global::MessagePack.KeyAttribute("isRefreshed")]
		public bool isRefreshed;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
