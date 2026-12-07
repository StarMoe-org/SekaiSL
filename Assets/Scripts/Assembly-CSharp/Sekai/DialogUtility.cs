using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Mysekai;

using Sekai.Service;

namespace Sekai
{
	public static class DialogUtility
	{
		public static Common1ButtonDialog ShowApiError1ButtonDialog(string messageBodyKey = "", string okButtonLabelKey = "WORD_RETRY", global::System.Action onClickOK = null, DialogSize dialogSize = DialogSize.Manual)
		{
			return ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>((DialogType)(((dialogSize == DialogSize.Medium) ? 1 : 0) & 1), "WORD_API_ERROR", messageBodyKey, okButtonLabelKey, onClickOK, DisplayLayerType.Layer_Overlay, dialogSize, allowCloseExternal: false);
		}

		public static Common2ButtonDialog ShowApiError2ButtonDialog(string messageBodyKey = "", string okButtonLabelKey = "WORD_RETRY", global::System.Action onClickOK = null, global::System.Action onClickCancel = null, DialogSize dialogSize = DialogSize.Manual)
		{
			return ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_API_ERROR", messageBodyKey, okButtonLabelKey, "WORD_CANCEL", onClickOK, onClickCancel, DisplayLayerType.Layer_Overlay, dialogSize, allowCloseExternal: false);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowGetCostumeDialog(global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource>> userResourcesList)
		{
			foreach (global::System.Collections.Generic.IEnumerable<global::Sekai.UserResource> userResources in userResourcesList)
			{
				bool isClosed = false;
				ScreenManager.Instance.ShowSubWindowDialog<CommonRewardSubWindowDialog>(null, () =>
				{
					isClosed = true;
				}, allowCloseExternal: true, DialogType.GetCostumeDialog).Setup(userResources.ToArray(), 0, DialogBase.OpenSE.Default, (!userResources.Any((UserResource resource) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(resource.resourceId).CostumePartType == CostumePartType.hair)) ? "MSG_RECEIVED_LIVE_COSTUME" : "MSG_RECEIVED_HAIRSTYLE");
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isClosed);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowGetCostumeDialog(UserResource[] userResourcesList, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			bool isClosed = false;
			ScreenManager.Instance.ShowSubWindowDialog<CommonRewardSubWindowDialog>(null, () =>
			{
				isClosed = true;
			}, allowCloseExternal: true, DialogType.GetCostumeDialog).Setup(userResourcesList.ToArray(), 0, DialogBase.OpenSE.Reward, (!userResourcesList.Any((UserResource resource) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(resource.resourceId).CostumePartType == CostumePartType.hair)) ? "MSG_RECEIVED_LIVE_COSTUME" : "MSG_RECEIVED_HAIRSTYLE");
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isClosed, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowGetResourceDialogAsync(UserResource[] userResourcesList, string mainText, DialogBase.OpenSE se = DialogBase.OpenSE.Default, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			bool isClosed = false;
			CommonRewardSubWindowDialog commonRewardSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<CommonRewardSubWindowDialog>(null, () =>
			{
				isClosed = true;
			}, allowCloseExternal: true, DialogType.CommonRewardSubWindowDialog);
			commonRewardSubWindowDialog.Setup(userResourcesList.ToArray(), 0, se, "");
			commonRewardSubWindowDialog.UpdateMessageText(mainText);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isClosed, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowGetResourceScrollDialogAsync(UserResource[] userResources, string mainText, global::System.Collections.Generic.HashSet<int> cautionMusicVocalIds = null, string cautionText = null, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			bool isClosed = false;
			
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isClosed, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowChallengeLivePlayDayRewardDialogIfNeeded()
		{
			UserChallengeLivePlayDay challengeLivePlayDay = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetChallengeLivePlayDay();
			if (challengeLivePlayDay == null || challengeLivePlayDay.challengeLivePlayDayRewardStatus != "select")
			{
				return;
			}
			MasterChallengeLivePlayDayRewardPeriod currentMasterChallengeLivePlayDayRewardPeriod = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCurrentMasterChallengeLivePlayDayRewardPeriod(challengeLivePlayDay.lastPlayStartAt);
			if (currentMasterChallengeLivePlayDayRewardPeriod == null)
			{
				return;
			}
			MasterChallengeLivePlayDayReward masterChallengeLivePlayDayReward = await ShowRewardSelectDialog(currentMasterChallengeLivePlayDayRewardPeriod);
			global::Sekai.Service.ChallengeLiveDataService service = new global::Sekai.Service.ChallengeLiveDataService();
			try
			{
				await service.SelectReward(masterChallengeLivePlayDayReward.id);
				APICore<EmptyRequest, UserChallengeLiveReceiveSelectRewardResponse> param = service.Param;
				if (param.CurrentState == APIState.SuccessComplete)
				{
					UIUtility.ShowRewardDialog(param.Response.obtainRewards, null, null);
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.MasterChallengeLivePlayDayReward> ShowRewardSelectDialog(MasterChallengeLivePlayDayRewardPeriod currentChallengeLivePlayDayRewardPeriod)
		{
			int maxPlayDay = currentChallengeLivePlayDayRewardPeriod.challengeLivePlayDayRewards.Max((MasterChallengeLivePlayDayReward x) => x.playDays);
			MasterChallengeLivePlayDayReward[] array = currentChallengeLivePlayDayRewardPeriod.challengeLivePlayDayRewards.Where((MasterChallengeLivePlayDayReward x) => x.playDays == maxPlayDay).ToArray();
			int stampNeedCount = currentChallengeLivePlayDayRewardPeriod.challengeLivePlayDayRewards.Select((MasterChallengeLivePlayDayReward x) => x.playDays).Distinct().Count();
			MasterChallengeLivePlayDayReward selectReward = null;
			bool isComplete = false;
			
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isComplete);
			
			return selectReward;
		}

		public static void ShowMenu()
		{
			ScreenManager.Instance.ShowSubWindowDialog<MenuDialog>(null, null, allowCloseExternal: true, DialogType.MenuDialog).Setup();
		}

		public static void ShowToTitleDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "MSG_TO_TITLE", "WORD_OK", () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}, DisplayLayerType.Layer_Overlay);
		}

		public static void ShowReturnToTitleDialogByDayChange()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_CHANGE_DAY", "MSG_CHANGE_DAY", "WORD_OK", () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}, DisplayLayerType.Layer_Overlay);
		}

		public static void ShowLiveResultEventMaintenanceDialog()
		{
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_LIVE_RESULT_EVENT_MAINTENANCE"), null, allowCloseExternal: true, DialogType.SubWindowDialog, DisplayLayerType.Layer_Overlay);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask CheckRankUp(int characterId, int beforeRank, int currentRank)
		{
			if (currentRank > beforeRank)
			{
				await CharacterRankUpSubWindowDialog.ShowRankUpDialog(characterId, beforeRank, currentRank);
				
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowRewardDialogs(int characterId, int beforeRank, int currentRank, UserCharacterMissionV2Status[] prevStatusMissions)
		{
			bool waiting = true;
			ShowRewardDialog(characterId, beforeRank, currentRank, () =>
			{
				waiting = false;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => waiting);
			
			waiting = true;
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => waiting);
			waiting = true;
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => waiting);
		}

		private static void ShowRewardDialog(int characterId, int beforeRank, int currentRank, global::System.Action onFinish)
		{
			global::System.Collections.Generic.List<int> masterChallengeLiveSlotReleaseLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveSlotReleaseLevels(characterId);
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			MasterCharacterRank[] array = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRanks().Where((MasterCharacterRank x) =>
				{
					if (x.characterId == characterId)
					{
						int num3 = beforeRank;
						int characterRank = x.characterRank;
						if (num3 >= characterRank)
						{
							return false;
						}
						int num4 = currentRank;
						return characterRank != 1 && characterRank <= num4;
					}
					return false;
				})
				orderby x.characterRank
				select x).ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterCharacterRank masterCharacterRank = array[(nint)num];
					UserResource[] rewardResources;
					if (masterChallengeLiveSlotReleaseLevels.Contains(masterCharacterRank.characterRank))
					{
						list.Add(new UserResource(0, global::Sekai.Constants.ResourceType.challenge_slot, 1, 0));
						rewardResources = GetRewardResources(masterCharacterRank.rewardResourceBoxIds);
					}
					else
					{
						rewardResources = GetRewardResources(masterCharacterRank.rewardResourceBoxIds);
					}
					list.AddRange(rewardResources);
					list.AddRange(masterCharacterRank.characterRankAchieveResources.SelectMany((CharacterRankAchieveResource achieveResources) => achieveResources.resources).ToArray());
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				UIUtility.ShowRewardDialog(list.ToArray(), null, onFinish);
			}
			else
			{
				UIUtility.ShowRewardDialog(list.ToArray(), null, onFinish);
			}
		}

		private static UserResource[] GetRewardResources(int[] rewardResourceBoxIds)
		{
			return (from id in rewardResourceBoxIds
				select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("character_rank_reward", id) into resourceBox
				where resourceBox?.IsExistDetails() ?? false
				select resourceBox).SelectMany((MasterResourceBox resourceBox) => resourceBox.details.Select((ResourceBoxDetail detail) => new UserResource(detail))).ToArray();
		}

		private static void ShowMissionRewardDialog(UserCharacterMissionV2Status[] missionV2Statuses, global::System.Action onComplete)
		{
			
			{
				
			}
		}

		private static void ShowReceivedMissionDialog(global::System.Action onFinish, UserCharacterMissionV2Status[] reportedMissions)
		{
			if (reportedMissions.IsNullOrEmpty())
			{
				onFinish?.Invoke();
			}
			else
			{
				
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowMysekaiMenu(global::System.Action onChangeSite = null)
		{
			
			
			
			
			
			{
				
				
				
				
				
				
			}
		}

		public static void ShowCommon1ButtonDialog(string messageBodyKey, string okButtonLabelKey = "WORD_OK", global::System.Action onClickOK = null, DialogSize dialogSize = DialogSize.Manual)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>((DialogType)(((dialogSize == DialogSize.Medium) ? 1 : 0) & 1), messageBodyKey, okButtonLabelKey, onClickOK);
		}

		public static void ShowCommon2ButtonDialog(string messageBodyKey, string okButtonLabelKey = "WORD_OK", string cancelButtonLabelKey = "WORD_CANCEL", global::System.Action onClickOk = null, global::System.Action onClickCancel = null, DialogSize dialogSize = DialogSize.Manual)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>((dialogSize == DialogSize.Medium) ? DialogType.Common2ButtonMediumDialog : DialogType.Common2ButtonDialog, messageBodyKey, okButtonLabelKey, cancelButtonLabelKey, onClickOk, onClickCancel);
		}

		public static void ShowCommonSubWindowDialog(string messageBody, global::System.Action onClose = null)
		{
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(messageBody, onClose);
		}
	}
}
