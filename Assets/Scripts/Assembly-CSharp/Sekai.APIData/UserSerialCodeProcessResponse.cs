using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSerialCodeProcessResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("alreadyProcessedCount")]
		public int alreadyProcessedCount;

		[global::MessagePack.KeyAttribute("processedCount")]
		public int processedCount;

		[global::MessagePack.KeyAttribute("serialCodeCampaignRewardIds")]
		public global::System.Collections.Generic.List<int> serialCodeCampaignRewardIds;

		[global::MessagePack.KeyAttribute("newObtainedCostume3dIdsByCard")]
		public global::System.Collections.Generic.List<int> newObtainedCostume3dIdsByCard;
	}
}
