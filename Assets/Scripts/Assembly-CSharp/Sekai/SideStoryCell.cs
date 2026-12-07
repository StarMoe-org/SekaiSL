using System;
using System.Collections.Generic;
using System.Text;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Service;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SideStoryCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData 
		{
			public MasterCard Card { get; }

			public MasterCardEpisode PlayMasterCardEpisode { get; }

			

			public string EpisodeImageBundleName { get; set; }

			public string ScenarioBundleName { get; set; }

			public string ScenarioVoiceBundleName { get; set; }

			public ViewData(MasterCard card)
			{
				Card = card;
			}
		}

		[global::System.SerializableAttribute]
		private enum ViewType
		{
			Default,
			Small
		}

		[global::UnityEngine.SerializeField]
		private UIPartsCardThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsEpisodeButton buttonStoryFirst;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsEpisodeButton buttonStoryLast;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh titleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton buttonLocked;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon releaseConditionsBalloon;

		[global::UnityEngine.SerializeField]
		private ViewType _viewType;

		private global::System.Action onFinishedSideStory;

		private global::System.Action onPlayStory;

		private MasterCardEpisodeModel playMasterCardEpisode;

		private bool isUnreadPlayEpisode;

		private MasterCard masterCard;

		private UserResource[] readedEpisodeRewards;

		

		private APICoreParam episodeApiParam;

		private UserCardModel userCard;

		private global::Sekai.Service.StoryDataService storyDataService;

		private CardThumbnailViewDataBase cachedData;

		private bool isStoryAssetDownloadError;

		private bool isLoadingEpisodeReadConfirmDialogCore;

		public bool IsLock => false;

		public global::System.Action<global::Sekai.SideStoryCell.ViewData> OnClickCell { get; set; }

		public ViewData Data { get; }

		public void Setup(MasterCard master, global::System.Action onFinishStory, global::System.Action onPlayStory)
		{
			masterCard = master;
			UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterCard.id);
			userCard = new UserCardModel(card);
			onFinishedSideStory = onFinishStory;
			this.onPlayStory = onPlayStory;
			string value = ((_viewType == ViewType.Default) ? GetFullTitle() : masterCard.prefix);
			titleText.SetText(value);
			global::System.Collections.Generic.List<global::Sekai.MasterCardEpisode> masterCardEpisodeByCardId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisodeByCardId(masterCard.id);
			MasterCardEpisodeModel masterCardEpisodeModel;
			if (masterCardEpisodeByCardId != null)
			{
				MasterCardEpisode masterCardEpisode = masterCardEpisodeByCardId.FirstOrDefault();
				masterCardEpisodeModel = ((masterCardEpisode != null) ? new MasterCardEpisodeModel(masterCardEpisode) : null);
			}
			else
			{
				masterCardEpisodeModel = null;
			}
			MasterCardEpisodeModel masterCardEpisodeFirst = masterCardEpisodeModel;
			global::System.Collections.Generic.List<global::Sekai.MasterCardEpisode> masterCardEpisodeByCardId2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisodeByCardId(masterCard.id);
			MasterCardEpisodeModel masterCardEpisodeModel2;
			if (masterCardEpisodeByCardId2 != null)
			{
				MasterCardEpisode masterCardEpisode2 = masterCardEpisodeByCardId2.LastOrDefault();
				masterCardEpisodeModel2 = ((masterCardEpisode2 != null) ? new MasterCardEpisodeModel(masterCardEpisode2) : null);
			}
			else
			{
				masterCardEpisodeModel2 = null;
			}
			MasterCardEpisodeModel masterCardEpisodeLast = masterCardEpisodeModel2;
			releaseConditionsBalloon.Initialize();
			buttonLocked.RemoveAllAndAddListener(() =>
			{
				global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData viewData5 = new global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData(string.Format(WordingManager.Get("MSG_SIDE_STORY_RELEASE_CONDITION"), GetFullTitle()));
				releaseConditionsBalloon.Setup(viewData5);
			});
			bool exists = userCard.Exists;
			global::UnityEngine.GameObject gameObject = lockObj;
			if (exists)
			{
				gameObject.SetActive(value: false);
				cachedData = new CardThumbnailViewDataBase(card);
				thumbnail.Setup(cachedData, (global::System.Action<global::Sekai.CardThumbnailViewDataBase>)null, (global::System.Action<global::Sekai.CardThumbnailViewDataBase>)OnLongPressThumbnail);
				thumbnail.VisibleInnerText = false;
				thumbnail.VisibleNew = false;
				storyDataService = new global::Sekai.Service.StoryDataService();
				UserCardEpisodeModel userCardEpisodeFirst = userCard.EpisodeFirst;
				UserCardEpisodeModel userCardEpisodeLast = userCard.EpisodeLast;
				UserCardEpisodeModel userCardEpisodeModel = userCardEpisodeFirst;
				bool IsLockEpisodeFirst = userCardEpisodeModel.IsLockedScenario;
				
				UserCardEpisodeModel userCardEpisodeModel2 = userCardEpisodeLast;
				
				bool isLockedScenario = userCardEpisodeModel2.IsLockedScenario;
				MasterCardEpisodeModel masterCardEpisodeModel3 = masterCardEpisodeFirst;
				bool IsLockEpisodeLast = isLockedScenario;
				
				
				
				
				
			}
			else
			{
				gameObject.SetActive(value: true);
				global::Sekai.UI.UIPartsEpisodeButton.ViewData viewData3 = new global::Sekai.UI.UIPartsEpisodeButton.ViewData(masterCardEpisodeFirst?.Title, isLocked: true, showsBalloon: false, showsBadge: false, isSkipped: false, null);
				buttonStoryFirst.Setup(viewData3);
				global::Sekai.UI.UIPartsEpisodeButton.ViewData viewData4 = new global::Sekai.UI.UIPartsEpisodeButton.ViewData(masterCardEpisodeLast?.Title, isLocked: true, showsBalloon: false, showsBadge: false, isSkipped: false, null);
				buttonStoryLast.Setup(viewData4);
				UserResource userResource = new UserResource();
				userResource.quantity = 1;
				int id = master.id;
				userResource.resourceLevel = 0;
				userResource.resourceId = id;
				userResource.resourceType = "card";
				thumbnail.Setup(userResource);
				thumbnail.VisibleInnerText = false;
				thumbnail.VisibleNew = false;
			}
		}

		private string GetPrefixTitle()
		{
			return masterCard.prefix;
		}

		private string GetFullTitle()
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(string.Format(WordingManager.Get("WORD_SIDE_STORY_CARD_TITLE"), masterCard.prefix));
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId).FullName);
			return stringBuilder.ToString();
		}

		public void DesableThumbnailLongTapCallback()
		{
			if (cachedData != null)
			{
				thumbnail.SetEnableLongPress(isEnable: false);
			}
		}

		public void EnableThumbnailLongTapCallback()
		{
			if (cachedData != null)
			{
				thumbnail.SetEnableLongPress(isEnable: true);
			}
		}

		private void OnLongPressThumbnail(CardViewDataBase data)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			
			
		}

		private void PlayEpisodeCheck(MasterCardEpisodeModel masterCardEpisode, UserCardEpisodeModel userCardEpisode, bool isLockEpisode, bool isUnreadEpisode)
		{
			playMasterCardEpisode = masterCardEpisode;
			isUnreadPlayEpisode = isUnreadEpisode;
			if (isLockEpisode)
			{
				try
				{
					MasterReleaseCondition masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterCardEpisode.ReleaseConditionId);
					if (masterReleaseCondition != null)
					{
						ScreenManager instance = ScreenManager.Instance;
						if (instance is null)
						{
							throw new global::System.NullReferenceException();
						}
						StoryUnlockConfirmDialog storyUnlockConfirmDialog = instance.Show2ButtonDialog<StoryUnlockConfirmDialog>(DialogType.StoryUnlockConfirmDialog, "WORD_EPISODE_UNLOCK", string.Empty, "WORD_UNLOCK", "WORD_CANCEL", null, null);
						
						
					}
					else
					{
						object[] array = new object[3] { masterCardEpisode.CardId, masterCardEpisode.Id, null };
						object obj = masterCardEpisode.ReleaseConditionId;
						if (obj != null)
						{
							array[2] = obj;
							global::CP.LogUtility.LogError("MasterReleaseConditionが見つかりませんでした。 cardId.{0} cardEpisodeId.{1} releaseConditionId.{2}", array);
						}
						else
						{
							array[2] = obj;
							global::CP.LogUtility.LogError("MasterReleaseConditionが見つかりませんでした。 cardId.{0} cardEpisodeId.{1} releaseConditionId.{2}", array);
						}
					}
					return;
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					return;
				}
			}
			if (!isLoadingEpisodeReadConfirmDialogCore)
			{
				ShowEpisodeReadConfirmDialogCore(justUnlock: false);
			}
		}

		private void OnClickOKEpisodeUnlockConfirmDialog(string releaseType)
		{
			ExecuteEpisodeCostAPI(releaseType);
		}

		private void ExecuteEpisodeCostAPI(string releaseType)
		{
			UserStoryRequest userStoryRequest = new UserStoryRequest();
			userStoryRequest.CardEpisodeReleaseCostType = releaseType;
			
			
		}

		private void OnFinishedEpisodeCostAPI(APICore<UserStoryRequest, UserStoryCostResponse> apiCore)
		{
			if (apiCore.CurrentState == APIState.SuccessComplete)
			{
				Setup(masterCard, onFinishedSideStory, onPlayStory);
				if (!isLoadingEpisodeReadConfirmDialogCore)
				{
					ShowEpisodeReadConfirmDialogCore(justUnlock: true);
				}
			}
		}

		private void ShowEpisodeReadConfirmDialog(bool justUnlock)
		{
			if (!isLoadingEpisodeReadConfirmDialogCore)
			{
				ShowEpisodeReadConfirmDialogCore(justUnlock);
			}
		}

		private async void ShowEpisodeReadConfirmDialogCore(bool justUnlock)
		{
			isLoadingEpisodeReadConfirmDialogCore = true;
			StoryReadConfirmDialog storyReadConfirmDialog = ScreenManager.Instance.Show1ButtonDialog<StoryReadConfirmDialog>(dialogType: DialogType.StoryReadConfirmDialog, titleKey: justUnlock ? "WORD_EPISODE_UNLOCK" : "WORD_EPISODE_READ", messageBodyKey: justUnlock ? "MSG_EPISODE_UNLOCK_N_READ_CONFIRM" : "MSG_EPISODE_READ_CONFIRM", okButtonLabelKey: "WORD_CANCEL", onClickOK: null);
			if (justUnlock)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_STORY_RELEASE");
			}
			switch (await storyReadConfirmDialog.SetupAsync(scenarioId: playMasterCardEpisode.ScenarioId, episodeId: playMasterCardEpisode.Id, scenarioBundleName: AssetBundleNames.GetCardStoryScenarioBundleName(masterCard.assetbundleName), voiceBundleName: AssetBundleNames.GetCardStoryVoiceBundleName(playMasterCardEpisode.ScenarioId), storyType: StoryType.card_story, isUseConsecutiveScenario: false))
			{
			case StoryReadConfirmDialog.ConfirmResult.WithVoice:
				OnClickEpisodeReadConfirmDialogPlayExistVoice();
				break;
			case StoryReadConfirmDialog.ConfirmResult.WithoutVoice:
				OnClickEpisodeReadConfirmDialogPlayNoneVoice();
				break;
			}
			isLoadingEpisodeReadConfirmDialogCore = false;
		}

		private void OnClickEpisodeReadConfirmDialogPlayNoneVoice()
		{
			readedEpisodeRewards = null;
			if (isUnreadPlayEpisode)
			{
				ExecuteEpisodeAPI();
			}
			PlayScenario(existsVoice: false);
		}

		private void OnClickEpisodeReadConfirmDialogPlayExistVoice()
		{
			readedEpisodeRewards = null;
			if (isUnreadPlayEpisode)
			{
				ExecuteEpisodeAPI();
			}
			PlayScenario(existsVoice: true);
		}

		private void ExecuteEpisodeAPI()
		{
			
			
		}

		private void PlayScenario(bool existsVoice)
		{
			MasterCard masterCard = this.masterCard;
			isStoryAssetDownloadError = false;
			
			onPlayStory?.Invoke();
			
		}

		private void OnEndLog(UserStoryLogSetting setting)
		{
			UserCardEpisode[] episodes = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterCard.id).episodes;
			if (episodes != null && episodes.Any((UserCardEpisode x) =>
			{
				MasterCardEpisodeModel masterCardEpisodeModel = playMasterCardEpisode;
				return x.cardEpisodeId == masterCardEpisodeModel.Id;
			}))
			{
				setting.EpisodeId = playMasterCardEpisode.Id;
				setting.Type = StoryType.card_story;
				setting.RegisterPlayedEpisodeBackgroundMusicMasters(playMasterCardEpisode.Id, StoryType.card_story);
				StoryEndLogCallBack(setting);
			}
		}

		private void StoryEndLogCallBack(UserStoryLogSetting setting)
		{
			storyDataService.SendLog(setting, (APICore<UserStoryLogRequest, UserStoryLogResponse> _) =>
			{
				
			}).Forget();
		}

		private void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
		{
			if (apiCore.CurrentState == APIState.SuccessComplete)
			{
				readedEpisodeRewards = apiCore.Response.obtainedResources;
			}
		}

		private void OnErrorEpisodeAPI()
		{
			onFinishedSideStory?.Invoke();
			HeaderUtility.ShowHeader();
		}

		private void OnExitStartScenario()
		{
			OnExitStartScenarioCore().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnExitStartScenarioCore()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (episodeApiParam != null) ? (!global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingAPI(episodeApiParam.ApiID) || episodeApiParam == null) : (null == null));
			APICoreParam aPICoreParam = episodeApiParam;
			if (aPICoreParam != null && aPICoreParam.CurrentState != APIState.SuccessComplete)
			{
				onFinishedSideStory?.Invoke();
				HeaderUtility.ShowHeader();
				return;
			}
			if (!isStoryAssetDownloadError)
			{
				HeaderUtility.HideHeader(isAnim: false);
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => storyDataService.IsFinishedAPI);
			UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterCard.id);
			userCard = new UserCardModel(card);
			UserCardEpisodeModel episodeFirst = userCard.EpisodeFirst;
			buttonStoryFirst.SetActiveSkipBalloon(episodeFirst.IsSkipped);
			UserCardEpisodeModel episodeLast = userCard.EpisodeLast;
			buttonStoryLast.SetActiveSkipBalloon(episodeLast.IsSkipped);
			APICoreParam aPICoreParam2 = episodeApiParam;
			if (aPICoreParam2 != null && aPICoreParam2.CurrentState == APIState.SuccessComplete)
			{
				Setup(masterCard, onFinishedSideStory, onPlayStory);
				if (playMasterCardEpisode.Power1BonusFixed >= 1 && playMasterCardEpisode.Power2BonusFixed >= 1 && playMasterCardEpisode.Power3BonusFixed >= 1)
				{
					ScreenManager.Instance.ShowSubWindowDialog<CardTotalPowerChangeSubWindowDialog>(null, OnFinishedCardTotalPowerBonusDialog, allowCloseExternal: true, DialogType.CardTotalPowerChangeSubWindowDialog).Setup(new CardThumbnailViewDataBase(card), CardUtility.GetTotalPower(masterCard, card) - CardUtility.GetEpisodeReadBonus(playMasterCardEpisode), CardUtility.GetTotalPower(masterCard, card));
				}
				else
				{
					ShowReadEpisodeRewardDialog();
				}
			}
			onFinishedSideStory?.Invoke();
			episodeApiParam = null;
		}

		private void OnFinishedCardTotalPowerBonusDialog()
		{
			ShowReadEpisodeRewardDialog();
		}

		private void OnExitedScenario()
		{
			OnExitedScenarioCore();
		}

		private async void OnExitedScenarioCore()
		{
			if (episodeApiParam != null)
			{
				while (global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingAPI(episodeApiParam.ApiID))
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
			}
			
		}

		private void ShowReadEpisodeRewardDialog()
		{
			ChainDialogPlayer chainDialogPlayer = UIUtility.ShowRewardDialog(readedEpisodeRewards, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(), () =>
			{
				OnExitedScenarioCore();
			});
			readedEpisodeRewards = null;
		}
	}
}
