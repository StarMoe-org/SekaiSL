using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class MasterSerialCodeCampaignRewardModel
	{
		public enum SerialCodeCampaignRewardType
		{
			resource_box,
			area,
			action_set
		}

		internal readonly global::Sekai.ApiData.MasterSerialCodeCampaignReward _master;

		public int Id => _master.id;

		public int SerialCodeCampaignId => _master.serialCodeCampaignId;

		public int Requirement => _master.requirement;

		public int Seq => _master.seq;

		public SerialCodeCampaignRewardType RewardType { get; }

		public int ExternalId => _master.externalId;

		public string DisplayText => _master.displayText;

		public MasterSerialCodeCampaignRewardModel(global::Sekai.ApiData.MasterSerialCodeCampaignReward master)
		{
			if (master != null)
			{
				_master = master;
				RewardType = global::CP.TextUtility.StringToEnum(_master.serialCodeCampaignRewardType, SerialCodeCampaignRewardType.resource_box);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterSerialCodeCampaignRewardがnullです");
			}
		}
	}
}
