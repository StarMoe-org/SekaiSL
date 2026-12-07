using System;
using CP;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	public class UIPartsCardSmallStill : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsThumbnail cardThumbnail;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("cardView")]
		private UIPartsCardInfoView cardInfoView;

		public void Setup(CardViewDataBase viewData)
		{
			Setup(viewData, !viewData.ShouldShowAfterTrainingView);
		}

		public void Setup(CardViewDataBase viewData, bool beforeSpecialTraining)
		{
			MasterCard masterCard = viewData.MasterCard;
			cardThumbnail.Load(AssetBundleNames.GetMemberSmallName(masterCard.assetbundleName), (!beforeSpecialTraining) ? "card_after_training" : "card_normal");
			UIPartsCardInfoView uIPartsCardInfoView = cardInfoView;
			if (uIPartsCardInfoView is null)
			{
				throw new global::System.NullReferenceException();
			}
			uIPartsCardInfoView.Refresh(masterLvValue: viewData.MasterLv, masterCardInfo: viewData.MasterCard, isSpecialTraining: !beforeSpecialTraining, masterLvViewSize: UIPartsMasterLevel.Size.L);
			UpdateMasterLevel(viewData.MasterLv);
		}

		public void Setup(UserCard leaderCardData, bool beforeSpecialTraining)
		{
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(leaderCardData.cardId);
			cardThumbnail.Load(AssetBundleNames.GetMemberSmallName(masterCard.assetbundleName), (!beforeSpecialTraining) ? "card_after_training" : "card_normal");
			cardInfoView.Refresh(masterCard, !beforeSpecialTraining, UIPartsMasterLevel.Size.L, leaderCardData.masterRank);
			UpdateMasterLevel(leaderCardData.masterRank);
		}

		public void Setup(AnotherUserCard leaderCardData, bool beforeSpecialTraining)
		{
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(leaderCardData.cardId);
			cardThumbnail.Load(AssetBundleNames.GetMemberSmallName(masterCard.assetbundleName), (!beforeSpecialTraining) ? "card_after_training" : "card_normal");
			cardInfoView.Refresh(masterCard, !beforeSpecialTraining, UIPartsMasterLevel.Size.L, leaderCardData.masterRank);
			UpdateMasterLevel(leaderCardData.masterRank);
		}

		public void SetActiveFrame(bool active)
		{
			cardInfoView.SetActiveFrame(active);
		}

		public void SetActiveRarity(bool active, CardRarityType rarity, bool isSpecialTrainig)
		{
			cardInfoView.SetActiveRarity(active);
			if (active)
			{
				cardInfoView.RefreshRarity(rarity, isSpecialTrainig);
			}
		}

		public void SetActiveAttribute(bool active)
		{
			cardInfoView.SetActiveAttribute(active);
		}

		public void SetActiveMasterLv(bool active)
		{
			cardInfoView.SetActiveMasterLv(active);
		}

		public void UpdateMasterLevel(CardViewDataBase viewData)
		{
			UpdateMasterLevel(viewData.MasterLv);
		}

		public void UpdateMasterLevel(int masterRank)
		{
			cardInfoView.RefreshMasterLv(UIPartsMasterLevel.Size.L, masterRank);
		}

		public void Unload()
		{
			cardThumbnail.Unload();
		}
	}
}
