using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ShowStampCardLayerButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _uiTextureLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject badge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject inSessionIcon;

		[global::UnityEngine.SerializeField]
		private TweenRotation inSessionIconTweenRotation;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newIcon;

		[global::UnityEngine.SerializeField]
		private TweenRotation newIconTweenRotation;

		private AssetBundleLoader buttonIconAssetBundleLoader;

		private AssetBundleLoader assetBundleLoader;

		private MasterPanelMissionCampaign inSeasonData;

		public void Setup(global::System.Action callBack)
		{
			{
				MasterPanelMissionCampaign masterPanelMissionInSession = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMissionInSession();
				if (masterPanelMissionInSession == null)
				{
					button.gameObject.SetActive(value: false);
					return;
				}
				MasterPanelMissionCampaign masterPanelMissionCampaign = inSeasonData;
				if (masterPanelMissionCampaign != null && masterPanelMissionInSession.id == masterPanelMissionCampaign.id)
				{
					UpdateAccessoryView();
					button.gameObject.SetActive(value: true);
					return;
				}
				button.gameObject.SetActive(value: false);
				inSeasonData = masterPanelMissionInSession;
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(() =>
				{
					callBack();
					ShowStampMissionScreen();
				});
				UpdateAccessoryView();
				LoadButtonIconAsync(OnLoadButtonIconFinished, this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		private void OnLoadButtonIconFinished()
		{
			button.gameObject.SetActive(value: true);
		}

		private void UpdateAccessoryView()
		{
			bool hasReceiveReward = HasReceiveReward();
			ShowAttentionBadgeIfNeeded(hasReceiveReward);
			ShowStampMissionIcon(hasReceiveReward);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid LoadButtonIconAsync(global::System.Action onLoadFinished, global::System.Threading.CancellationToken cancellationToken)
		{
			string stampMissionButtonIconBundleName = AssetBundleNames.GetStampMissionButtonIconBundleName();
			string stampMissionButtonIconPath = AssetBundleNames.GetStampMissionButtonIconPath(inSeasonData.id);
			await _uiTextureLoader.LoadAsync(stampMissionButtonIconBundleName, stampMissionButtonIconPath, null, cancellationToken);
			if (_uiTextureLoader.RawImage == null)
			{
				global::UnityEngine.Debug.LogError($"not found stamp mission icon. inSeasonData.id: {inSeasonData.id}");
				return;
			}
			_uiTextureLoader.RawImage.SetNativeSize();
			onLoadFinished?.Invoke();
		}

		private void ShowStampMissionScreen()
		{
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				inSeasonData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMissionInSession();
				if (inSeasonData != null)
				{
					ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
					MasterPanelMissionCampaign masterPanelMissionCampaign = inSeasonData;
					applicationLocalSettings.StampMissionPanelCheckStatusDictionary[masterPanelMissionCampaign.id] = true;
					applicationLocalSettings.SaveToStorage();
					string stampMissionAssetName = AssetBundleNames.GetStampMissionAssetName(inSeasonData);
					string stampMissionSoundAssetName = AssetBundleNames.GetStampMissionSoundAssetName(inSeasonData);
					global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
					list.Add(stampMissionAssetName);
					list.Add(stampMissionSoundAssetName);
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(list) >= 1)
					{
						ScreenLayerNetworkIndicator screenLayerNetworkIndicator = ScreenManager.Instance.ShowNetworkIndicatorScreen(this);
						ScreenManager.Instance.DisableTapScreen(this);
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(list, null, OnDownloadFinished, OnDownloadError, 4);
					}
					else
					{
						ShowStampMissionLayer();
					}
				}
				else
				{
					Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_NOTICE", "MSG_STAMP_MISSION_EVENT_END", "WORD_OK", () =>
					{
						
						global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
					});
				}
			}
			else
			{
				ShowNetworkErrorDialog();
			}
		}

		private async void OnDownloadFinished(AssetBundleManager.DownloadInfo info)
		{
			if (info.ResultCode == AssetBundleManager.DownloadResultCode.Success)
			{
				string stampMissionAssetName = AssetBundleNames.GetStampMissionAssetName(inSeasonData);
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(stampMissionAssetName, (AssetBundleLoader loader) =>
				{
					assetBundleLoader = loader;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => assetBundleLoader == null);
				ScreenManager.Instance.ReleaseNetworkIndicatorScreen(this);
				ScreenManager.Instance.EnableTapScreen(this);
				ShowStampMissionLayer();
			}
		}

		private void ShowNetworkErrorDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_API_ERROR", "MSG_STAMP_MISSION_INTERNET_NOT_REACHABLE", "WORD_CLOSE", null);
		}

		private void ShowStampMissionLayer()
		{
			if (ScreenManager.Instance.BootArgObject != null)
			{
				ScreenManager.Instance.BootArgObject = null;
			}
			ScreenManager.Instance.PushUIScreen(MenuScreenType.StampMission);
			
		}

		private void OnDownloadError(AssetBundleManager.DownloadInfo info)
		{
			UIUtility.ShowDownloadErrorDialog(info, () =>
			{
			});
		}

		private void ShowAttentionBadgeIfNeeded(bool hasReceiveReward)
		{
			badge.gameObject.SetActive(hasReceiveReward);
		}

		private void ShowStampMissionIcon(bool hasReceiveReward)
		{
			bool flag = IsClearAllMission();
			bool flag2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.IsStampMissionProgressInSession();
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			bool flag3 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault(dictionary: applicationLocalSettings.StampMissionPanelCheckStatusDictionary, key: inSeasonData.id, defaultValue: false);
			global::UnityEngine.GameObject gameObject = newIcon;
			if (gameObject is null)
			{
				throw new global::System.NullReferenceException();
			}
			gameObject.SetActive(flag2 && !(flag || hasReceiveReward) && !flag3);
			global::UnityEngine.GameObject gameObject2 = inSessionIcon;
			if (gameObject2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			gameObject2.SetActive(flag2 && !(flag || hasReceiveReward) && flag3);
			if (flag2 && !(flag || hasReceiveReward))
			{
				if (flag3)
				{
					inSessionIconTweenRotation.Restart();
				}
				else
				{
					newIconTweenRotation.Restart();
				}
			}
		}

		private bool IsClearAllMission()
		{
			UserPanelMissionCampaign panelMissionCampaign = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetPanelMissionCampaign(inSeasonData.id);
			if (panelMissionCampaign == null)
			{
				return false;
			}
			UserPanelMissionSheet[] userPanelMissionSheets = panelMissionCampaign.userPanelMissionSheets;
			if (userPanelMissionSheets.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserPanelMissionSheet userPanelMissionSheet = userPanelMissionSheets[(nint)num];
					if (userPanelMissionSheet == null)
					{
						break;
					}
					
					
					
					if (num2 + 1 < userPanelMissionSheets.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		private bool HasReceiveReward()
		{
			UserPanelMissionCampaign panelMissionCampaign = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetPanelMissionCampaign(inSeasonData.id);
			bool result;
			if (panelMissionCampaign != null)
			{
				if (panelMissionCampaign.userPanelMissionSheets.IsNullOrEmpty())
				{
					result = false;
				}
				else
				{
					UserDataManager userDataManager = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					UserPanelMissionSheet[] userPanelMissionSheets = panelMissionCampaign.userPanelMissionSheets;
					int num = userPanelMissionSheets.Length;
					if (num < 1)
					{
						result = false;
					}
					else
					{
						result = num > 0;
						long num2 = 0L;
						while (true)
						{
							UserPanelMissionSheet userPanelMissionSheet = userPanelMissionSheets[(nint)num2];
							if (userPanelMissionSheet != null)
							{
								MasterPanelMissionSheet masterPanelMissionSheetInSession = instance.GetMasterPanelMissionSheetInSession(userPanelMissionSheet.panelMissionSheetId);
								UserPanelMission[] array = (from x in masterPanelMissionSheetInSession.panelMissions
									select userDataManager.GetUserPanelMission(x.id) into x
									where x != null
									select x).ToArray();
								int num5;
								if (array.Length >= 1)
								{
									long num3 = 0L;
									int num4 = 0;
									num5 = 0;
									while (true)
									{
										UserPanelMission userPanelMission = array[(nint)num3];
										
										
										if (num4 + 1 >= array.Length)
										{
											
										}
										num3 = (uint)(num4 + 1);
										num4++;
									}
									result = true;
									break;
								}
								num5 = 0;
								
								break;
							}
							IL_044b:
							int num6 = userPanelMissionSheets.Length;
							if (num2 + 1L < num6)
							{
								long num7 = num2 + 1L;
								result = num2 + 1L < num6;
								num2 = num7;
								continue;
							}
							result = false;
							break;
						}
					}
				}
			}
			else
			{
				result = false;
			}
			return result;
		}
	}
}
