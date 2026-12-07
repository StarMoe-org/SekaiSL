using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiTutorialPostResponse
	{
		[global::MessagePack.KeyAttribute("mysekaiTutorialSectionId")]
		public int mysekaiTutorialSectionId;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaId")]
		public int mysekaiPhenomenaId;

		[global::MessagePack.KeyAttribute("mysekaiTutorialMysekaiStaminaLimitGroupId")]
		public int mysekaiTutorialMysekaiStaminaLimitGroupId;

		[global::MessagePack.KeyAttribute("userMysekaiTutorialMysekaiStaminaLimits")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit> userMysekaiTutorialMysekaiStaminaLimits;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
