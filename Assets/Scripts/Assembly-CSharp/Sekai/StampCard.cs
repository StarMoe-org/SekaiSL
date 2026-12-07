using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StampCard : global::Sekai.UI.PageChangerCell
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform contentNode;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton selectButton;

		[global::UnityEngine.SerializeField]
		private BaseStampCardContent contentPrefab;

		[global::UnityEngine.SerializeField]
		private BaseStampCardContent notDataContentPrefab;

		private StampCardData contentData;

		private BaseStampCardContent content;

		public void Setup(StampCardData data, AssetBundleLoader loader, global::System.Action onClick, global::System.Action onClickChangeCard)
		{
			if (!global::CP.GameObjectUtility.IsNull(content))
			{
				UnityEngine.Object.Destroy(content.gameObject);
				content = null;
			}
			{
				MasterPanelMissionCampaign masterPanelMission = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMission(data.CampaignId);
				bool flag = TimeUtility.IsWithinCurrentTime(masterPanelMission.startAt, masterPanelMission.progressEndAt);
				selectButton.enabled = flag;
				selectButton.onClick.RemoveAllListeners();
				selectButton.onClick.AddListener(onClick.Invoke);
				NotDataStampCardContent notDataStampCardContent = (NotDataStampCardContent)(content = global::CP.GameObjectUtility.Instantiate<NotDataStampCardContent>(notDataContentPrefab.gameObject, contentNode));
				BaseStampCardContent baseStampCardContent = content;
				notDataStampCardContent.Setup(data);
			}
		}
	}
}
