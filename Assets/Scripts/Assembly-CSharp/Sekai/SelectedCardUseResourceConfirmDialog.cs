using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class SelectedCardUseResourceConfirmDialog : SelectedUseResourceConfirmDialogBase
	{
		

		protected override bool GetIsReachSelectedBonusWithoutPaidOption()
		{
			
		 return default; }

		protected override bool GetIsSelected()
		{
			return LocalSettings.GetRecollectionGachaSelectedCardId(masterGacha.id) != -1;
		}

		protected override bool GetEnableExecuteGachaBehavior(bool useJewel)
		{
			
			
		 return default; }

		protected override string GetAppealText(int gachaBonusBorderPoint)
		{
			object[] array = new object[1];
			object obj = gachaBonusBorderPoint;
			if (obj != null)
			{
				array[0] = obj;
				return WordingManager.GetFormat("MSG_RECOLLECTION_APPEAL_SELECT_CARD", array);
			}
			array[0] = obj;
			return WordingManager.GetFormat("MSG_RECOLLECTION_APPEAL_SELECT_CARD", array);
		}

		protected override global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup GetNextGachaBonusReward()
		{
			
		 return default; }

		protected override void SetupSelectedThumbnail()
		{
			int recollectionGachaSelectedCardId = LocalSettings.GetRecollectionGachaSelectedCardId(masterGacha.id);
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(recollectionGachaSelectedCardId);
			
			UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(recollectionGachaSelectedCardId);
			
		}
	}
}
