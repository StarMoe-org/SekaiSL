using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBirthdayPartyDeliveryResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("droppedRewardCount")]
		public int droppedRewardCount;

		[global::MessagePack.KeyAttribute("obtainedDeliveryTotalRewards")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedDeliveryTotalRewards;

		[global::MessagePack.KeyAttribute("isRefreshed")]
		public bool isRefreshed;
	}
}
