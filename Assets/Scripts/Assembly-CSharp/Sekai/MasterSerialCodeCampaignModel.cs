using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class MasterSerialCodeCampaignModel
	{
		private readonly global::Sekai.ApiData.MasterSerialCodeCampaign _master;

		public int Id => _master.id;

		

		public int ExternalId => _master.externalId;

		public int UseCountLimit => _master.useCountLimit;

		public long StartAt => _master.startAt;

		public long ClosedAt => _master.closedAt;

		public long DistributionEndAt => _master.distributionEndAt;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterSerialCodeCampaignRewardModel> Rewards { get; }

		public string AssetBundleName { get; }

		public MasterSerialCodeCampaignModel(global::Sekai.ApiData.MasterSerialCodeCampaign master)
		{
			if (master != null)
			{
				_master = master;
				
				global::Sekai.ApiData.MasterSerialCodeCampaign master2 = _master;
				
				Rewards = (from masterReward in master2.serialCodeCampaignRewards
					select new MasterSerialCodeCampaignRewardModel(masterReward) into reward
					orderby reward._master.requirement, reward._master.seq
					select reward).ToArray();
				
			}
			else
			{
				global::CP.LogUtility.LogError("MasterSerialCodeCampaignがnullです");
			}
		}
	}
}
