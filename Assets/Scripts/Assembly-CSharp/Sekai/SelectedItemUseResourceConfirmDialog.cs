using CP;
using Sekai.ApiData;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class SelectedItemUseResourceConfirmDialog : SelectedUseResourceConfirmDialogBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _thumbnailRoot;

		protected override bool GetIsReachSelectedBonusWithoutPaidOption()
		{
			
		 return default; }

		protected override bool GetIsSelected()
		{
			return LocalSettings.GetGachaBonusSelectedItemId(masterGacha.id) != 0;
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
				return WordingManager.GetFormat("MSG_RECOLLECTION_APPEAL_SELECT_ITEM", array);
			}
			array[0] = obj;
			return WordingManager.GetFormat("MSG_RECOLLECTION_APPEAL_SELECT_ITEM", array);
		}

		protected override global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup GetNextGachaBonusReward()
		{
			
		 return default; }

		protected override void SetupSelectedThumbnail()
		{
			int selectItemId = LocalSettings.GetGachaBonusSelectedItemId(masterGacha.id);
			global::Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup nextGachaBonusReward = GetNextGachaBonusReward();
			global::Sekai.ApiData.MasterGachaBonusRewardItemGroup masterGachaBonusRewardItemGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGachaBonusRewardItemGroupsByGroupId(nextGachaBonusReward.gachaBonusRewardItemGroupId).First((global::Sekai.ApiData.MasterGachaBonusRewardItemGroup x) => x.id == selectItemId);
			MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("gacha_bonus_item_receivable_reward", masterGachaBonusRewardItemGroup.resourceBoxId);
			if (masterResourceBox.IsExistDetails())
			{
				UIPartsThumbnail uIPartsThumbnail;
				if (!(masterResourceBox.resourceBoxType == "expand"))
				{
					uIPartsThumbnail = null;
				}
				else
				{
					ResourceBoxDetail[] details = masterResourceBox.details;
					uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(details[0], _thumbnailRoot.transform);
				}
				if (uIPartsThumbnail != null)
				{
					uIPartsThumbnail.Stretch();
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"resourceBoxId:{masterResourceBox.id} is not exist details");
			}
		}
	}
}
