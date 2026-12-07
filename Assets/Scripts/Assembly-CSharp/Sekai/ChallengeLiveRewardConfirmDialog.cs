using System;
using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public class ChallengeLiveRewardConfirmDialog : CommonPhaseRewardDetailDialog
	{
		private MasterGameCharacter gameCharacter;

		public new void Setup(int charaId)
		{
			try
			{
				gameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(charaId);
				if (currentState == DialogState.Show)
				{
					CreateListReachedBonus(isForce: false);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void CreateListReachedBonus(bool isForce)
		{
			try
			{
				if (!isForce && _listViewContentsRoot.childCount >= 1)
				{
					return;
				}
				global::CP.GameObjectUtility.DestroyInTransform(_listViewContentsRoot);
				global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward> masterChallengeLiveHighScoreRewards = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveHighScoreRewards(gameCharacter.id);
				global::System.Collections.Generic.List<global::Sekai.UserChallengeLiveHighScoreReward> challengeLiveSoloHighScoreRewards = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetChallengeLiveSoloHighScoreRewards(gameCharacter.id);
				int num = ((challengeLiveSoloHighScoreRewards != null) ? (((challengeLiveSoloHighScoreRewards.Count != 0) ? 1 : 0) & 1) : 0);
				string text = WordingManager.Get("WORD_HIGH_SCORE") + " ";
				foreach (MasterChallengeLiveHighScoreReward masterHighScoreReward in masterChallengeLiveHighScoreRewards.OrderBy((MasterChallengeLiveHighScoreReward x) => x.highScore))
				{
					UIPartsRewardListCell uIPartsRewardListCell = global::CP.GameObjectUtility.Instantiate<UIPartsRewardListCell>(_rankCellPrefab.gameObject, _listViewContentsRoot);
					uIPartsRewardListCell.CreateCell(title: text + masterHighScoreReward.highScore, isShowGetIcon: num != 0 && challengeLiveSoloHighScoreRewards.Any((UserChallengeLiveHighScoreReward t) =>
					{
						MasterChallengeLiveHighScoreReward masterChallengeLiveHighScoreReward = masterHighScoreReward;
						return t.challengeLiveHighScoreRewardId == masterChallengeLiveHighScoreReward.id;
					}), purpose: "challenge_live_high_score", resourceBoxId: masterHighScoreReward.resourceBoxId);
					_rewardCells.Add(uIPartsRewardListCell);
				}
				SetFocusCell();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			CreateListReachedBonus(isForce: true);
		}
	}
}
