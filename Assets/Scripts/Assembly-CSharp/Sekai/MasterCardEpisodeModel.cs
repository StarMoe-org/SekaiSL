using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterCardEpisodeModel
	{
		private MasterCardEpisode master;

		public int Id => master.id;

		public int CardId => master.cardId;

		public string Title => master.title;

		public string ScenarioId => master.scenarioId;

		public string AssetbundleName => master.assetbundleName;

		public int ReleaseConditionId => master.releaseConditionId;

		public int Power1BonusFixed => master.power1BonusFixed;

		public int Power2BonusFixed => master.power2BonusFixed;

		public int Power3BonusFixed => master.power3BonusFixed;

		public int[] RewardResourceBoxIds => master.rewardResourceBoxIds;

		public UserResource[] Costs => master.costs;

		

		public MasterCardEpisodeModel(MasterCardEpisode master)
		{
			if (master != null)
			{
				this.master = master;
			}
			else
			{
				global::UnityEngine.Debug.LogError("MasterCardEpisodeがnullです");
			}
		}

		public MasterCardEpisodeModel(int cardEpisodeId)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisode(cardEpisodeId))
		{
		}
	}
}
