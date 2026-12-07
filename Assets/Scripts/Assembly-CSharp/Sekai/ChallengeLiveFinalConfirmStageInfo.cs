using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveFinalConfirmStageInfo : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private ChallengeLiveStageGauge stageGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh highScoreText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform rewardTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nextRewardScoreText;

		private int characterId;

		private UIPartsThumbnail createdThumbnail;

		public void Setup(int characterId)
		{
			ChallengeLiveStageGauge challengeLiveStageGauge = stageGauge;
			this.characterId = characterId;
			challengeLiveStageGauge.Setup(characterId);
			UserChallengeLiveSoloStage currentChallengeLiveSoloStages = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCurrentChallengeLiveSoloStages(characterId);
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveStage> masterChallengeLiveStages = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveStages(characterId);
			global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward> masterChallengeLiveHighScoreRewards = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveHighScoreRewards(characterId);
			int highScore = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetChallengeLiveSoloResult(characterId).highScore;
			int num;
			int? num2;
			bool flag;
			using (global::System.Collections.Generic.List<global::Sekai.MasterChallengeLiveHighScoreReward>.Enumerator enumerator = masterChallengeLiveHighScoreRewards.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						num2 = null;
						flag = false;
						break;
					}
					MasterChallengeLiveHighScoreReward current = enumerator.Current;
					if (current.highScore <= highScore)
					{
						continue;
					}
					int resourceBoxId = current.resourceBoxId;
					num2 = null;
					num2 = resourceBoxId;
					num = current.highScore;
					flag = num2.HasValue;
					break;
				}
			}
			UserResource userResource;
			if (flag)
			{
				MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("challenge_live_high_score", num2.Value);
				userResource = (masterResourceBox.IsExistDetails() ? ((!(masterResourceBox.resourceBoxType == "expand")) ? new UserResource(masterResourceBox.id, masterResourceBox.resourceBoxType, 0, 0) : new UserResource(masterResourceBox.details[0])) : null);
			}
			else
			{
				userResource = null;
			}
			if (createdThumbnail != null)
			{
				global::UnityEngine.Object.Destroy(createdThumbnail.gameObject);
			}
			if (userResource != null)
			{
				createdThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, rewardTransform, UIPartsThumbnail.Size.Manual);
				createdThumbnail.transform.localScale = new global::UnityEngine.Vector3
				{
					x = 0.5f,
					y = 0.5f,
					z = 0.5f
				};
			}
			nextRewardScoreText.text = num.ToString();
			highScoreText.text = highScore.ToString();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickReward()
		{
			ScreenManager.Instance.Show1ButtonDialog<ChallengeLiveRewardConfirmDialog>(DialogType.ChallengeLiveRewardConfirmDialog, null).Setup(characterId);
		}
	}
}
