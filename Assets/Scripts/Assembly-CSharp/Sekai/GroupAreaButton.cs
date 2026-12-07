using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class GroupAreaButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage image;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage lockImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh areaName;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject hereIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform shopIconRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject shopIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform balloonRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject balloonPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon lockBalloon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator releaseAnimator;

		private WorldMapBalloon balloon;

		private global::System.Collections.Generic.List<global::Sekai.MasterShop> masterShopList;

		private int balloonShowIndex;

		private global::System.Collections.Generic.List<global::Sekai.MasterActionSet> masterActionSetList;

		private global::System.Collections.Generic.Dictionary<int, bool> actionSetStatusDict;

		private global::System.Action<int> onClickButton;

		private float iconTimer;

		private bool isReleased;

		public int AreaId { get; set; }

		public bool IsPlayingAnimation { get; set; }

		public global::Sekai.UI.CustomButton Button => button;

		public global::UnityEngine.RectTransform ImageRectTransform => image.GetComponent<global::UnityEngine.RectTransform>();

		public void Setup(int areaId, int currentAreaId, AreaTimeType areaTimeType, global::System.Action<int> onClickGroupArea)
		{
			onClickButton = onClickGroupArea;
			AreaId = areaId;
			
			global::Sekai.UI.CustomRawImage customRawImage = image;
			lockImage.texture = (customRawImage.texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture2D>(AssetBundleNames.GetGroupAreaImageBundleName(areaId), AssetBundleNames.GetGroupAreaImageFileName(areaId)));
			SetUpShopIcons(areaId);
			hereIcon.SetActive(areaId == currentAreaId);
			MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId);
			areaName.text = masterArea.subName;
			
			button.RemoveAllAndAddListener(OnClickButton);
			bool flag = AreaUtility.CanExistArea(areaId, areaTimeType);
			global::UnityEngine.GameObject gameObject = lockObj;
			isReleased = flag;
			gameObject.SetActive(!flag);
			lockBalloon.Initialize();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayReleaseAnimationIfNeeded()
		{
			if (!isReleased)
			{
				return;
			}
			OneTimeBehaviorType? userOneTimeBehaviorAreaRelease = GetUserOneTimeBehaviorAreaRelease();
			if (userOneTimeBehaviorAreaRelease.HasValue)
			{
				UserOneTimeBehavior userOneTimeBehavior = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserOneTimeBehavior(userOneTimeBehaviorAreaRelease.Value);
				MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(AreaId);
				UserReleaseCondition releaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(masterArea.releaseConditionId2);
				if (userOneTimeBehavior == null && releaseCondition == null)
				{
					await PlayReleaseAnimation();
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteOneTimeBehaviourAPIAsync()
		{
			bool isWait = true;
			OneTimeBehaviorType? userOneTimeBehaviorAreaRelease = GetUserOneTimeBehaviorAreaRelease();
			if (!userOneTimeBehaviorAreaRelease.HasValue)
			{
				return;
			}
			PostUserOneTimeBehaviorApi caller = new PostUserOneTimeBehaviorApi(userOneTimeBehaviorAreaRelease.Value);
			APIExecutor.Instance.Execute(caller, (APICore<EmptyRequest, SuiteUserCommonResponse> x) =>
			{
				if (x.Result.State == APIState.SuccessComplete)
				{
					isWait = false;
				}
			}, null, APICoreParam.AfterErrorDetectionType.RetryCancel, APICoreParam.AfterInterruptionType.Restart);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !isWait);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayReleaseAnimation()
		{
			if (!IsPlayingAnimation)
			{
				global::UnityEngine.GameObject gameObject = lockObj;
				IsPlayingAnimation = true;
				gameObject.SetActive(value: true);
				ScreenManager.Instance.DisableTapScreen(this);
				await ExecuteOneTimeBehaviourAPIAsync();
				await global::CP.SystemUtility.WaitForSeconds(1f);
				lockImage.DOFade(0f, 0.5f).SetDelay(0.5f);
				await releaseAnimator.PlayAsync("Release");
				lockObj.SetActive(value: false);
				ScreenManager.Instance.EnableTapScreen(this);
				IsPlayingAnimation = false;
			}
		}

		private OneTimeBehaviorType? GetUserOneTimeBehaviorAreaRelease()
		{
			int num = AreaId;
			OneTimeBehaviorType? oneTimeBehaviorType;
			if ((uint)(num + -17) <= 4u)
			{
				OneTimeBehaviorType value = (num + -17) switch
				{
					4 => OneTimeBehaviorType.world_bloom_area_unlock_school_refusal, 
					3 => OneTimeBehaviorType.world_bloom_area_unlock_theme_park, 
					2 => OneTimeBehaviorType.world_bloom_area_unlock_street, 
					1 => OneTimeBehaviorType.world_bloom_area_unlock_idol, 
					_ => OneTimeBehaviorType.world_bloom_area_unlock_light_sound, 
				};
				oneTimeBehaviorType = null;
				oneTimeBehaviorType = value;
			}
			else
			{
				oneTimeBehaviorType = null;
			}
			return oneTimeBehaviorType;
		}

		public void OnClickButton()
		{
			if (IsPlayingAnimation)
			{
				return;
			}
			if (isReleased)
			{
				onClickButton?.Invoke(AreaId);
				return;
			}
			MasterArea masterArea = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(AreaId);
			global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData viewData = new global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterArea.releaseConditionId).sentence, () =>
			{
				int releaseConditionTypeId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterArea.releaseConditionId).releaseConditionTypeId;
				
				
				
				
				{
					
				}
			});
			lockBalloon.Setup(viewData);
		}

		private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
		{
			UIUtility.ShowDownloadErrorDialog(downloadInfo, () =>
			{
				ScreenManager.Instance.ReleaseLoadingScreen(this);
				ScreenManager.Instance.BackUIScreen();
			});
		}

		private void GotoEventStory(MasterEvent masterEvent)
		{
			ScreenManager.Instance.ReleaseLoadingScreen(this);
			bool flag = TimeUtility.IsPassedCurrentTime(masterEvent.closedAt);
			
			
			
			if (ScreenManager.Instance.IsActiveScreen(MenuScreenType.Worldmap))
			{
				ScreenManager.Instance.RemoveScreen(MenuScreenType.Worldmap);
			}
			
			lockBalloon.Hide();
		}

		private void SetupBalloon(UserArea userArea, AreaTimeType areaTImeType)
		{
			masterActionSetList = new global::System.Collections.Generic.List<global::Sekai.MasterActionSet>();
			actionSetStatusDict = new global::System.Collections.Generic.Dictionary<int, bool>();
			if (userArea != null && !userArea.actionSets.IsNullOrEmpty())
			{
				UserActionSet[] actionSets = userArea.actionSets;
				if (actionSets.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						UserActionSet userActionSet = actionSets[(nint)num];
						MasterActionSet masterActionSet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterActionSet(userActionSet.id);
						if (masterActionSet != null)
						{
							int[] characterIds = masterActionSet.characterIds;
							if (characterIds != null && characterIds.Length != 0 && (!(masterActionSet.actionSetType != "normal") || !(masterActionSet.actionSetType != "limited") || !(masterActionSet.actionSetType != "must_be_unique_in_area")) && !string.IsNullOrEmpty(masterActionSet.scenarioId) && AreaUtility.IsMatchAreaTimeType(masterActionSet, areaTImeType))
							{
								masterActionSetList.Add(masterActionSet);
								actionSetStatusDict.Add(masterActionSet.id, "unread" == userActionSet.status);
							}
						}
						if (num2 + 1 >= actionSets.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
			}
			int count = masterActionSetList.Count;
			if (count >= 1)
			{
				WorldMapBalloon worldMapBalloon = balloon;
				int num3 = balloonShowIndex;
				balloonShowIndex = ((num3 >= 0) ? ((num3 >= count) ? (count + -1) : num3) : 0);
				if (worldMapBalloon is null)
				{
					balloon = global::CP.GameObjectUtility.Instantiate<WorldMapBalloon>(balloonPrefab, balloonRoot);
					worldMapBalloon = balloon;
				}
				worldMapBalloon.gameObject.SetActive(value: true);
				global::System.Collections.Generic.List<global::Sekai.MasterActionSet> list = masterActionSetList;
				int index = balloonShowIndex;
				WorldMapBalloon worldMapBalloon2 = balloon;
				MasterActionSet masterActionSet2 = list[index];
				global::System.Collections.Generic.List<global::Sekai.MasterActionSet> list2 = masterActionSetList;
				int index2 = balloonShowIndex;
				worldMapBalloon2.Setup(masterActionSet2.characterIds, actionSetStatusDict[list2[index2].id]).Forget();
			}
			else if (balloon != null)
			{
				balloon.gameObject.SetActive(value: false);
			}
		}

		private void SetUpShopIcons(int areaId)
		{
			masterShopList = new global::System.Collections.Generic.List<global::Sekai.MasterShop>();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop> masterShopMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopMap();
			if (masterShopMap == null)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			global::CP.GameObjectUtility.DestroyInTransform(shopIconRoot);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterShop>.ValueCollection.Enumerator enumerator = masterShopMap.Values.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					MasterShop current = enumerator.Current;
					if (current.areaId != areaId)
					{
						continue;
					}
					if (!hashSet.Contains(current.shopType))
					{
						if (!AreaUtility.IsShopReleased(current))
						{
							continue;
						}
						bool flag = hashSet.Add(current.shopType);
						
						
						
						
						num++;
					}
					masterShopList.Add(current);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void Update()
		{
			float num = iconTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			iconTimer = num + deltaTime;
			if (num + deltaTime >= 2f)
			{
				SwitchBalloon();
				iconTimer = 0f;
			}
		}

		public void SwitchBalloon()
		{
			global::System.Collections.Generic.List<global::Sekai.MasterActionSet> list = masterActionSetList;
			if (list != null)
			{
				int count = list.Count;
				if (count >= 2)
				{
					int num = balloonShowIndex;
					WorldMapBalloon worldMapBalloon = balloon;
					int num2 = num + 1;
					int num3 = num + 1;
					int num4 = count;
					int num5 = num3;
					balloonShowIndex = num2 - num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					} * count;
					int num6 = num + 1;
					int num7 = num + 1;
					int num8 = count;
					int num9 = num7;
					MasterActionSet masterActionSet = list[num6 - num8 switch
					{
						0 => 0, 
						-1 => -num9, 
						_ => num9 / num8, 
					} * count];
					global::System.Collections.Generic.List<global::Sekai.MasterActionSet> list2 = masterActionSetList;
					int index = balloonShowIndex;
					worldMapBalloon.ChangeTo(masterActionSet.characterIds, actionSetStatusDict[list2[index].id]);
				}
			}
		}
	}
}
