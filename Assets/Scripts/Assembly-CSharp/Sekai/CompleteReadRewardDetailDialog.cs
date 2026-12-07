using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CompleteReadRewardDetailDialog : CommonPhaseRewardDetailDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _obtaindedStampCountText;

		public void Setup()
		{
			int obtainedStoryMissionCount = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetObtainedStoryMissionCount();
			_obtaindedStampCountText.text = $"{obtainedStoryMissionCount}";
			foreach (MasterStoryMission item in from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStoryMissions()
				orderby x.requirement
				select x)
			{
				UIPartsRewardListCell uIPartsRewardListCell = global::CP.GameObjectUtility.Instantiate<UIPartsRewardListCell>(_rankCellPrefab.gameObject, _listViewContentsRoot);
				uIPartsRewardListCell.CreateCell("story_mission", item.resourceBoxId, $"{item.requirement}", item.requirement <= obtainedStoryMissionCount);
				_rewardCells.Add(uIPartsRewardListCell);
			}
			_rankCellPrefab.gameObject.SetActive(value: false);
			SetFocusCell();
		}
	}
}
