using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StampCardContent : BaseStampCardContent
	{
		[global::UnityEngine.SerializeField]
		private StampCardBoard cardBg;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform buttonRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform animationRoot;

		

		

		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton allReceiveButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cover;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton changeCardButton;

		

		private UIPartsFillCover uiCover;

		private global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> receiveItemList;

		

		

		private global::System.Collections.Generic.List<global::Sekai.UserCharacter> beforeUserCharacters;

		private AssetBundleLoader assetBundleLoader;

		public void Setup(StampCardData data, AssetBundleLoader loader, global::System.Action onClickChangeCard)
		{
			
			assetBundleLoader = loader;
			cardData = data;
			SetupContent();
			if (cardData != null)
			{
				ShowChangeCardButtonIfNeeded(onClickChangeCard);
			}
		}

		public override void SetupContent()
		{
			
			
			
			
			StampCardData stampCardData = cardData;
			cardBg.Setup(assetBundleLoader, stampCardData.CardAssetBundleName);
			SetupAllReceiveButton();
			
			
			bool active;
			{
				
				active = true;
			}
			animationRoot.gameObject.SetActive(active);
			receiveItemList = new global::System.Collections.Generic.List<global::Sekai.MasterResourceBox>();
			SetupCardNumber();
			SetupCover();
		}

		protected override void SetupCover()
		{
			
			
			
		}

		private void SetupAllReceiveButton()
		{
			allReceiveButton.gameObject.SetActive(!cardData.IsDummy);
			UpdateAllReceiveButton();
			allReceiveButton.CustomButton.RemoveAllAndAddListener(OnClickAllReceiveButton);
			allReceiveButton.SetDefaultFontDB();
		}

		private void UpdateAllReceiveButton()
		{
			
		}

		private void UpdateCompleteMissionButtunStatus()
		{
			
			
			
		}

		private void ShowChangeCardButtonIfNeeded(global::System.Action onClickChangeCard)
		{
			if (cardData.IsDummy)
			{
				changeCardButton.gameObject.SetActive(value: true);
				changeCardButton.CustomButton.RemoveAllAndAddListener(onClickChangeCard.Invoke);
				MasterPanelMissionSheet sheetMaster = cardData.SheetMaster;
				int num = ((sheetMaster != null && sheetMaster.isInitialSelected) ? 1 : 0);
				global::Sekai.UI.CustomButton customButton = changeCardButton.CustomButton;
				bool flag = IsProgress();
				customButton.enabled = num == 0 && flag;
			}
		}

		

		

		private async void ShowCharacterRankExpRewardDialogIfNeeded()
		{
			global::System.Collections.Generic.List<global::Sekai.UserCharacter> list = beforeUserCharacters;
			if (list == null)
			{
				return;
			}
			bool waiting = false;
			global::System.Collections.Generic.List<global::Sekai.UserCharacter>.Enumerator enumerator = list.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					UserCharacter before = ((global::System.Collections.Generic.List<global::Sekai.UserCharacter>.Enumerator)enumerator).Current;
					waiting = true;
					UserCharacter target = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(before.characterId);
					CharacterRankExpRewardDialog characterRankExpRewardDialog = ScreenManager.Instance.Show1ButtonDialog<CharacterRankExpRewardDialog>(DialogType.CharacterRankExpRewardDialog, OnFinished);
					UserCharacter userCharacter = before;
					characterRankExpRewardDialog.Setup(userCharacter.characterId, userCharacter.totalExp, target.totalExp);
					await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => waiting);
					UserCharacter userCharacter2 = before;
					UserCharacter userCharacter3 = target;
					if (userCharacter2.characterRank < userCharacter3.characterRank)
					{
						waiting = true;
						ShowCharacterRankUpAnimation(userCharacter2, userCharacter3, OnFinished);
						await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => waiting);
						waiting = true;
						UserCharacter userCharacter4 = target;
						UserCharacter userCharacter5 = before;
						ShowRewardDialog(userCharacter4.characterId, userCharacter5.characterRank, userCharacter4.characterRank, OnFinished);
						await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => waiting);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			beforeUserCharacters = null;
			void OnFinished()
			{
				waiting = false;
			}
		}

		private void ShowCharacterRankUpAnimation(UserCharacter before, UserCharacter after, global::System.Action onFinished)
		{
			MasterCharacterRank masterCharacterRank = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRank(after.characterId, after.characterRank);
			ScreenManager.Instance.AddScreen(MenuScreenType.CharacterRankUp);
			
			
			
			
			
			
			int characterRank = before.characterRank;
			
			
			
		}

		private void ShowRewardDialog(int characterId, int before, int after, global::System.Action onFinish)
		{
			global::System.Collections.Generic.List<int> masterChallengeLiveSlotReleaseLevels = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterChallengeLiveSlotReleaseLevels(characterId);
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			foreach (MasterCharacterRank item in from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterRanks().Where((MasterCharacterRank x) =>
				{
					if (x.characterId == characterId)
					{
						int num9 = before;
						int characterRank2 = x.characterRank;
						if (num9 >= characterRank2)
						{
							return false;
						}
						return characterRank2 <= after;
					}
					return false;
				}).ToArray()
				orderby x.characterRank
				select x)
			{
				int characterRank = item.characterRank;
				if (characterRank == 1)
				{
					continue;
				}
				if (masterChallengeLiveSlotReleaseLevels.Contains(characterRank))
				{
					list.Add(new UserResource(0, "challenge_slot", 1, 0));
				}
				int[] rewardResourceBoxIds = item.rewardResourceBoxIds;
				if (rewardResourceBoxIds.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						int id = rewardResourceBoxIds[(nint)num];
						MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("character_rank_reward", id);
						if (masterResourceBox.IsExistDetails())
						{
							ResourceBoxDetail[] details = masterResourceBox.details;
							if (details.Length >= 1)
							{
								long num2 = 0L;
								while (true)
								{
									list.Add(new UserResource(details[(nint)num2]));
									if (num2 + 1L >= details.Length)
									{
										break;
									}
									num2++;
								}
							}
						}
						if (num + 1L >= rewardResourceBoxIds.Length)
						{
							break;
						}
						num++;
					}
				}
				CharacterRankAchieveResource[] characterRankAchieveResources = item.characterRankAchieveResources;
				if (characterRankAchieveResources.Length < 1)
				{
					continue;
				}
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					UserResource[] resources = characterRankAchieveResources[(nint)num3].resources;
					int num5 = resources.Length;
					if (num5 >= 1)
					{
						long num6 = 0L;
						uint num7 = (uint)num5;
						while (true)
						{
							if ((uint)num6 >= num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							list.Add(resources[(nint)num6]);
							int num8 = resources.Length;
							if (num6 + 1L >= num8)
							{
								break;
							}
							num6++;
							num7 = (uint)num8;
						}
					}
					if (num4 + 1 >= characterRankAchieveResources.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			UIUtility.ShowRewardDialog(list.ToArray(), null, onFinish);
		}

		private void OnClickAllReceiveButton()
		{
			
			global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask> tasks;
			if (IsInSeason())
			{
				
				tasks = new global::System.Collections.Generic.List<global::Cysharp.Threading.Tasks.UniTask>();
				
				
				ShowUICover();
				
			}
			else
			{
				ShowReceiveErrorDialog();
			}
			void OnReceived()
			{
				
				UpdateCompleteMissionButtunStatus();
				UpdateAllReceiveButton();
			}
			async void onAPICallBack(APICore<UserMissionReceiveRequest, UserMissionReceiveResponse> param)
			{
				if (param.CurrentState == APIState.SuccessComplete)
				{
					
					await global::Cysharp.Threading.Tasks.UniTask.WhenAll(tasks);
					global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
					
					HideUICover();
					UIUtility.ShowRewardDialog(list.ToArray(), global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(), OnReceived);
				}
				else
				{
					HideUICover();
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayCompleteAnimation()
		{
			cover.gameObject.SetActive(value: true);
			animationRoot.gameObject.SetActive(value: false);
			
		}

		

		

		

		private bool IsInSeason()
		{
			MasterPanelMissionCampaign masterPanelMission = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMission(cardData.CampaignId);
			return TimeUtility.IsWithinCurrentTime(masterPanelMission.startAt, masterPanelMission.closedAt);
		}

		private void ShowReceiveErrorDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_NOTICE", "MSG_STAMP_MISSION_EVENT_END", "WORD_OK", () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
			});
		}

		private bool IsProgress()
		{
			MasterPanelMissionCampaign masterPanelMission = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMission(cardData.CampaignId);
			if (masterPanelMission != null)
			{
				return TimeUtility.IsWithinCurrentTime(masterPanelMission.startAt, masterPanelMission.progressEndAt);
			}
			return false;
		}

		public void ShowUICover()
		{
			if (uiCover == null)
			{
				uiCover = global::CP.GameObjectUtility.Instantiate<UIPartsFillCover>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsFillCover"), ScreenManager.Instance.GetLayerObject(DisplayLayerType.Layer_Overlay).transform);
				uiCover.FillColor = default;
			}
		}

		public void HideUICover()
		{
			if (uiCover != null)
			{
				UnityEngine.Object.Destroy(uiCover.gameObject);
				uiCover = null;
			}
		}
	}
}
