using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSerialCodeCampaign
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("serialCodeCampaignType")]
		public string serialCodeCampaignType;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		[global::MessagePack.KeyAttribute("useCountLimit")]
		public int useCountLimit;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("closedAt")]
		public long closedAt;

		[global::MessagePack.KeyAttribute("distributionEndAt")]
		public long distributionEndAt;

		[global::MessagePack.KeyAttribute("serialCodeCampaignRewards")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSerialCodeCampaignReward> serialCodeCampaignRewards;
	}
}
