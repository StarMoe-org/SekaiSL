using CP;
using UnityEngine;

namespace Sekai
{
	public class NotDataStampCardContent : BaseStampCardContent
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cover;

		public override void SetupContent()
		{
			SetupCardNumber();
			SetupCover();
		}

		protected override void SetupCover()
		{
			MasterPanelMissionCampaign masterPanelMission = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMission(cardData.CampaignId);
			bool flag = TimeUtility.IsWithinCurrentTime(masterPanelMission.startAt, masterPanelMission.progressEndAt);
			cover.gameObject.SetActive(!flag);
		}
	}
}
