using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BaseStampCardContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _stampCardText;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _currentCardNumber;

		protected StampCardData cardData;

		public void Setup(StampCardData data)
		{
			cardData = data;
			SetupContent();
		}

		public virtual void SetupContent()
		{
		}

		public void SetupCardNumber()
		{
			MasterPanelMissionCampaign masterPanelMission = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMission(cardData.CampaignId);
			int cardId = cardData.CardId;
			int selectableLimit = masterPanelMission.selectableLimit;
			_currentCardNumber.SetText(cardId + "/" + selectableLimit);
			_currentCardNumber.SetDefaultFontDB();
			_stampCardText.SetDefaultFontDB();
		}

		protected virtual void SetupCover()
		{
		}
	}
}
