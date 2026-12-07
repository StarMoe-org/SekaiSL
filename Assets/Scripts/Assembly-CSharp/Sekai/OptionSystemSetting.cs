using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;

using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class OptionSystemSetting : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup defaultMusic;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup screenFixed;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup showNoteSpeed;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup showLoginStatus;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton voiceBulkDownload;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton mvBulkDownload;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton musicBulkDownload;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton _mvSaveNumSettingButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton _musicSaveNumSettingButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup notifyLiveBonusMax;

		private ApplicationLocalSettings settings;

		private global::System.Collections.Generic.List<string> userMusicMVAssetBundleNameList = new global::System.Collections.Generic.List<string>();

		private global::System.Collections.Generic.List<string> userMusicLongMusicAssetBundleList = new global::System.Collections.Generic.List<string>();

		public global::System.Action OnTransitionTitle;

		private bool initialized;

		private OptionSystemSettingModel _optionSystemSettingModel;

		private CacheMusicVocalAssetDeleter _cacheMusicVocalAssetDeleter;

		public void Setup(ApplicationLocalSettings settings, bool canAssetsSetting)
		{
			_optionSystemSettingModel = new OptionSystemSettingModel();
			this.settings = settings;
			scrollRect.content.anchoredPosition = global::UnityEngine.Vector2.zero;
			if (settings.MVCacheSettingDataConfig == null)
			{
				settings.MVCacheSettingDataConfig = settings.SetupMVCacheSettingData();
			}
			bool isAdditionalVoice = settings.IsAdditionalVoice;
			bool flag;
			sbyte b2;
			if (ScreenManager.Instance.GetCurrentUIScreenType() == MenuScreenType.RankLiveMatching)
			{
				
				
				
				
			}
			else
			{
				b2 = 1;
				flag = true;
			}
			
			voiceBulkDownload.CustomButton.RemoveAllAndAddListener(OnClickVoiceBulkDownload);
			voiceBulkDownload.SetWordingKey(settings.IsAdditionalVoice ? "WORD_DOWNLOADED" : "WORD_BULK_DOWNLOAD");
			userMusicMVAssetBundleNameList = GetUserMusicMVAssetBundleNameList();
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(userMusicMVAssetBundleNameList);
			
			mvBulkDownload.CustomButton.RemoveAllAndAddListener(OnClickMVBulkDownload);
			mvBulkDownload.SetWordingKey((num != 0) ? "WORD_BULK_DOWNLOAD" : "WORD_DOWNLOADED");
			userMusicLongMusicAssetBundleList = GetUserMusicLongMusicAssetBundleNameList();
			bool flag2 = IsDownloadedAllMusicVocalAssetBundle();
			global::Sekai.UI.CustomButton customButton = musicBulkDownload.CustomButton;
			if (customButton is null)
			{
				throw new global::System.NullReferenceException();
			}
			
			musicBulkDownload.CustomButton.RemoveAllAndAddListener(OnClickMusicBulkDownload);
			musicBulkDownload.SetWordingKey((!flag2) ? "WORD_BULK_DOWNLOAD" : "WORD_DOWNLOADED");
			InitializeSaveNumSettingButtons(canAssetsSetting);
			defaultMusic.InitializeSelectIndex(settings.DefaultMusicVer);
			SetupObject(screenFixed, settings.ScreenFixed, OnSelectedScreenFixed);
			SetupObject(showNoteSpeed, settings.ShowNoteSpeedDialog);
			SetupObject(notifyLiveBonusMax, settings.NotifyLiveBonusMax);
			global::Sekai.UI.CustomIndexToggleGroup toggleGroup = showLoginStatus;
			UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			UserConfig userConfig = instance.UserConfig;
			this.SetupObject(toggleGroup, userConfig != null && userConfig.isDisplayLoginStatus, (global::System.Action<int>)null);
			_cacheMusicVocalAssetDeleter = CreateCacheMusicVocalAssetDeleter();
			initialized = true;
		}

		private void InitializeSaveNumSettingButtons(bool canAssetsSetting)
		{
			_mvSaveNumSettingButton.RemoveAllAndAddListener(OnClickMVSaveNumSettingButton);
			_musicSaveNumSettingButton.RemoveAllAndAddListener(OnClickMusicSaveNumSettingButton);
			global::Sekai.UI.UIPartsCommonButton mvSaveNumSettingButton = _mvSaveNumSettingButton;
			if (canAssetsSetting)
			{
				mvSaveNumSettingButton.Enable();
				_musicSaveNumSettingButton.Enable();
			}
			else
			{
				mvSaveNumSettingButton.Disable();
				_musicSaveNumSettingButton.Disable();
			}
		}

		private void SetupObject(global::Sekai.UI.CustomIndexToggleGroup toggleGroup, bool value, global::System.Action<int> OnSelected = null)
		{
			toggleGroup.OnSelectedIndexChanged = OnSelected;
			toggleGroup.InitializeSelectIndex(((!value) ? 1 : 0) & 1);
		}

		private void SetupObject(global::Sekai.UI.CustomIndexToggleGroup toggleGroup, int value)
		{
			toggleGroup.InitializeSelectIndex(value);
		}

		private void OnSelectedScreenFixed(int index)
		{
			global::Sekai.Utility.DisplayUtility.ActivateFixedScreenOrientation(index == 0);
		}

		private int InitVoiceBundleList()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(AssetBundleCategory.AdditionalVoice.ToString());
			return global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitCategoryDownloadInfo(list);
		}

		private void OnClickVoiceBulkDownload()
		{
			int num = InitVoiceBundleList();
			ScreenManager.Instance.Show2ButtonDialog<AdditionalDownloadConfirmDialog>(DialogType.AdditionalDownloadConfirmDialog, OnDownloadOK, null).Setup(global::System.Math.Round(global::System.Math.Ceiling((double)global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero).ToString(), "MSG_DOWNLOAD_CONFIRM_SIZE");
		}

		private void OnClickMVBulkDownload()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(userMusicMVAssetBundleNameList) < 1)
			{
				return;
			}
			UIUtility.ShowAllMVDownloadConfirmDialog(global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize, "MSG_DOWNLOAD_CONFIRM_SIZE", () =>
			{
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				global::System.Collections.Generic.List<int> before3DMVIds = applicationLocalSettings.MVCacheSettingDataConfig.Cache3DMVIds;
				global::System.Collections.Generic.List<int> before2DMVIds = applicationLocalSettings.MVCacheSettingDataConfig.Cache2DMVIds;
				global::System.Collections.Generic.List<global::Sekai.MVCacheEntry> before2DMVEntries = applicationLocalSettings.MVCacheSettingDataConfig.GetOrCreateCache2DMVEntries();
				global::System.Collections.Generic.List<int> beforeOriginalMVIds = applicationLocalSettings.MVCacheSettingDataConfig.CacheOriginalMVIds;
				applicationLocalSettings.MVCacheSettingDataConfig = null;
				ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
				
				ScreenManager.Instance.BackKeyChecker.EnableQuit = false;
				
				
			}, null);
		}

		private void OnClickMusicBulkDownload()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(userMusicLongMusicAssetBundleList) < 1)
			{
				return;
			}
			UIUtility.ShowDownloadConfirmDialog(global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize, "MSG_DOWNLOAD_CONFIRM_SIZE", () =>
			{
				
				ScreenManager.Instance.BackKeyChecker.EnableQuit = false;
				
				
			}, null);
		}

		private global::System.Collections.Generic.List<string> GetUserMusicMVAssetBundleNameList()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			int masterMusicShopId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicShopId();
			long currentTimestamp = TimeUtility.GetCurrentTimestamp();
			UserShopItem[] userShopItems = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ShopMap[masterMusicShopId].userShopItems;
			if (userShopItems.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserShopItem userShopItem = userShopItems[(nint)num];
					MasterShopItem masterShopItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopItem(masterMusicShopId, userShopItem.shopItemId);
					if (TimeUtility.IsWithinTime(currentTimestamp, masterShopItem.startAt, masterShopItem.endAt))
					{
						MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("shop_item", masterShopItem.resourceBoxId);
						if (masterResourceBox.IsExistDetails())
						{
							ResourceBoxDetail resourceBoxDetail = masterResourceBox.details[0];
							list.AddRange(GetMVBundleNameList(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(resourceBoxDetail.resourceId)));
						}
					}
					if (num2 + 1 >= userShopItems.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			foreach (UserPresentData item in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.PresentList.Where((UserPresentData i) => i.resourceType == "music"))
			{
				list.AddRange(GetMVBundleNameList(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(item.resourceId)));
			}
			UserMusic[] userMusics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics;
			global::System.Collections.Generic.List<global::Sekai.MasterMusicAll> source = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap().Values.ToList();
			if (userMusics.Length >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					if ((uint)num3 >= (uint)userMusics.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					UserMusic userMusic = userMusics[(nint)num3];
					list.AddRange(GetMVBundleNameList(source.FirstOrDefault((MasterMusicAll music) =>
					{
						MasterMusic music2 = music.music;
						UserMusic userMusic2 = userMusic;
						return music2.id == userMusic2.musicId;
					})));
					if (num3 + 1L >= userMusics.Length)
					{
						break;
					}
					num3++;
				}
				return list.Distinct().ToList();
			}
			return list.Distinct().ToList();
			static global::System.Collections.Generic.List<string> GetMVBundleNameList(MasterMusicAll masterMusicAll)
			{
				global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
				masterMusicAll.music.Categories.ForEach((MusicCategory category, int i) =>
				{
					MasterMusicAll masterMusicAll2 = masterMusicAll;
					if (category == MusicCategory.mv_2d)
					{
						MasterMusicVocal[] musicVocals = masterMusicAll2.musicVocals;
						if (musicVocals.Length >= 1)
						{
							long num4 = 0L;
							int num5 = 0;
							while (true)
							{
								MasterMusicVocal masterMusicVocal = musicVocals[(nint)num4];
								if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAssetVariant(masterMusicVocal.id, MusicAssetType.mv) == null)
								{
									AssetBundleManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
									MasterMusic musicLocal2 = masterMusicAll.music;
									if (musicLocal2 == null)
									{
										throw new global::System.NullReferenceException();
									}
									if (instance.ExistsBundleFile(AssetBundleNames.Get2DModeSekaiMVAssetBundleName(musicLocal2.id.ToString("0000"))))
									{
										MasterMusic music2 = masterMusicAll.music;
										if (music2 == null)
										{
											throw new global::System.NullReferenceException();
										}
										list2.Add(AssetBundleNames.Get2DModeSekaiMVAssetBundleName(music2.id.ToString("0000")));
									}
								}
								if (num5 + 1 >= musicVocals.Length)
								{
									break;
								}
								num4 = (uint)(num5 + 1);
								num5++;
							}
						}
					}
					else
					{
						global::System.Collections.Generic.List<string> mVBundleNameList = MVSaveSettingUtility.GetMVBundleNameList(category, masterMusicAll2.music.id);
						if (mVBundleNameList.All((string bundleName) => global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(bundleName)))
						{
							list2.AddRange(mVBundleNameList);
						}
					}
				});
				return list2;
			}
		}

		private global::System.Collections.Generic.List<string> GetUserMusicLongMusicAssetBundleNameList()
		{
			global::System.Collections.Generic.List<string> assetBundleList = new global::System.Collections.Generic.List<string>();
			int masterMusicShopId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicShopId();
			long currentTimestamp = TimeUtility.GetCurrentTimestamp();
			UserShopItem[] userShopItems = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ShopMap[masterMusicShopId].userShopItems;
			if (userShopItems.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				global::System.Action<global::Sekai.MasterMusicVocal, int> action2 = default;
				while (true)
				{
					UserShopItem userShopItem = userShopItems[(nint)num];
					MasterShopItem masterShopItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterShopItem(masterMusicShopId, userShopItem.shopItemId);
					if (TimeUtility.IsWithinTime(currentTimestamp, masterShopItem.startAt, masterShopItem.endAt))
					{
						MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("shop_item", masterShopItem.resourceBoxId);
						if (masterResourceBox.IsExistDetails())
						{
							ResourceBoxDetail resourceBoxDetail = masterResourceBox.details[0];
							MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(resourceBoxDetail.resourceId);
							global::System.Action<global::Sekai.MasterMusicVocal, int> action = action2;
							MasterMusicVocal[] musicVocals = masterMusicAll.musicVocals;
							if (action == null)
							{
								action = (action2 = (MasterMusicVocal vocal, int i) =>
								{
									if (vocal.MusicVocalType != MusicVocalType.another_vocal)
									{
										assetBundleList.Add(AssetBundleNames.GetLiveMusicName(vocal.assetbundleName));
									}
								});
							}
							musicVocals.ForEach(action);
						}
					}
					if (num2 + 1 >= userShopItems.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::System.Action<global::Sekai.MasterMusicVocal, int> action4 = default;
			foreach (UserPresentData item in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.PresentList.Where((UserPresentData i) => i.resourceType == "music"))
			{
				MasterMusicAll masterMusicAll2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(item.resourceId);
				global::System.Action<global::Sekai.MasterMusicVocal, int> action3 = action4;
				MasterMusicVocal[] musicVocals2 = masterMusicAll2.musicVocals;
				if (action3 == null)
				{
					action3 = (action4 = (MasterMusicVocal vocal, int i) =>
					{
						if (vocal.MusicVocalType != MusicVocalType.another_vocal)
						{
							assetBundleList.Add(AssetBundleNames.GetLiveMusicName(vocal.assetbundleName));
						}
					});
				}
				musicVocals2.ForEach(action3);
			}
			UserMusic[] userMusics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics;
			global::System.Collections.Generic.List<global::Sekai.MasterMusicAll> source = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap().Values.ToList();
			if (userMusics.Length >= 1)
			{
				long num3 = 0L;
				global::System.Action<global::Sekai.MasterMusicVocal, int> action6 = default;
				while (true)
				{
					if ((uint)num3 >= (uint)userMusics.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					UserMusic userMusic = userMusics[(nint)num3];
					MasterMusicAll masterMusicAll3 = source.FirstOrDefault((MasterMusicAll music) =>
					{
						MasterMusic music2 = music.music;
						UserMusic userMusic2 = userMusic;
						return music2.id == userMusic2.musicId;
					});
					global::System.Action<global::Sekai.MasterMusicVocal, int> action5 = action6;
					MasterMusicVocal[] musicVocals3 = masterMusicAll3.musicVocals;
					if (action5 == null)
					{
						action5 = (action6 = (MasterMusicVocal vocal, int i) =>
						{
							if (vocal.MusicVocalType != MusicVocalType.another_vocal)
							{
								assetBundleList.Add(AssetBundleNames.GetLiveMusicName(vocal.assetbundleName));
							}
						});
					}
					musicVocals3.ForEach(action5);
					if (num3 + 1L >= userMusics.Length)
					{
						break;
					}
					num3++;
				}
				return assetBundleList.Distinct().ToList();
			}
			return assetBundleList.Distinct().ToList();
		}

		private void OnDownloadOK()
		{
			settings.IsAdditionalVoice = true;
			global::CP.SystemUtility.SafeCallback(OnTransitionTitle);
			global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
		}

		private void OnClickMVSaveNumSettingButton()
		{
			MVSaveSettingDialog mVSaveSettingDialog = ScreenManager.Instance.Show2ButtonDialog<MVSaveSettingDialog>(DialogType.MVSaveSettingDialog, "WORD_MV_SIZE_MANAGEMENT", null, "WORD_DECIDE", "WORD_CANCEL", null, null);
			MVCacheSettingData mVCacheSettingDataConfig = settings.MVCacheSettingDataConfig;
			mVSaveSettingDialog.Setup(toggleIndexBy3DMV: mVCacheSettingDataConfig.MVCacheSettingToggleIndexBy3D, toggleIndexBy2DMV: mVCacheSettingDataConfig.MVCacheSettingToggleIndexBy2D, toggleIndexByOriginalMV: mVCacheSettingDataConfig.MVCacheSettingToggleIndexByOriginal, onOk: ShowMVSaveNumSettingConfirmDialog);
		}

		private void ShowMVSaveNumSettingConfirmDialog(int cacheSettingToggleIndexBy3DMV, int cacheSettingToggleIndexBy2DMV, int cacheSettingToggleIndexByOriginalMV, double deleteTotalMVSize)
		{
			ScreenManager.Instance.Show2ButtonDialog<MVSaveSettingConfirmDialog>(DialogType.MVSaveSettingConfirmDialog, "WORD_MV_SIZE_MANAGEMENT", null, "WORD_DECIDE", "WORD_CANCEL", () =>
			{
				OptionSystemSetting optionSystemSetting = this;
				optionSystemSetting.StartCoroutine(optionSystemSetting.UpdateMVToggleIndexLocalData(cacheSettingToggleIndexBy3DMV, cacheSettingToggleIndexBy2DMV, cacheSettingToggleIndexByOriginalMV));
			}, OnClickMVSaveNumSettingButton).Setup(cacheSettingToggleIndexBy3DMV, cacheSettingToggleIndexBy2DMV, cacheSettingToggleIndexByOriginalMV, deleteTotalMVSize);
		}

		private global::System.Collections.IEnumerator UpdateMVToggleIndexLocalData(int cacheSettingToggleIndexBy3DMV, int cacheSettingToggleIndexBy2DMV, int cacheSettingToggleIndexByOriginalMV)
		{
			ApplicationLocalSettings applicationLocalSettings = settings;
			MVCacheSettingData mVCacheSettingDataConfig = applicationLocalSettings.MVCacheSettingDataConfig;
			mVCacheSettingDataConfig.MVCacheSettingToggleIndexBy3D = cacheSettingToggleIndexBy3DMV;
			mVCacheSettingDataConfig.MVCacheSettingToggleIndexBy2D = cacheSettingToggleIndexBy2DMV;
			mVCacheSettingDataConfig.MVCacheSettingToggleIndexByOriginal = cacheSettingToggleIndexByOriginalMV;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			ScreenLayerNetworkIndicator indicator = ShowNetworkIndicator();
			MVCacheSettingData mVCacheSettingDataConfig2 = settings.MVCacheSettingDataConfig;
			bool initializedMVCache = mVCacheSettingDataConfig2 != null;
			yield return MVSaveSettingUtility.UpdateMVCache(MusicCategory.mv, mVCacheSettingDataConfig2 != null);
			yield return MVSaveSettingUtility.UpdateMVCache(MusicCategory.mv_2d, initializedMVCache);
			yield return MVSaveSettingUtility.UpdateMVCache(MusicCategory.original, initializedMVCache);
			HideNetworkIndicator(indicator);
			ApplicationLocalSettings applicationLocalSettings2 = ApplicationLocalSettings.LoadFromStorage();
			settings.MVCacheSettingDataConfig = applicationLocalSettings2.MVCacheSettingDataConfig;
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(userMusicMVAssetBundleNameList);
			mvBulkDownload.SetWordingKey((num != 0) ? "WORD_BULK_DOWNLOAD" : "WORD_DOWNLOADED");
			mvBulkDownload.CustomButton.enabled = num > 0;
		}

		private ScreenLayerNetworkIndicator ShowNetworkIndicator()
		{
			ScreenLayerNetworkIndicator screenLayerNetworkIndicator = ScreenManager.Instance.ShowNetworkIndicatorScreen(this);
			screenLayerNetworkIndicator.Dispose();
			screenLayerNetworkIndicator.ShowCover();
			return screenLayerNetworkIndicator;
		}

		private void HideNetworkIndicator(ScreenLayerNetworkIndicator indicator)
		{
			indicator.HideCover();
			ScreenManager.Instance.ReleaseNetworkIndicatorScreen(this);
		}

		private void OnClickMusicSaveNumSettingButton()
		{
			ShowMusicSaveNumSettingDialog();
		}

		private void ShowMusicSaveNumSettingDialog()
		{
			MusicSaveNumSettingDialog dialog = ScreenManager.Instance.Show2ButtonDialog<MusicSaveNumSettingDialog>(DialogType.MusicSaveNumSettingDialog, "", null, "WORD_DECIDE", "WORD_CANCEL", null, () =>
			{
				OptionSystemSetting optionSystemSetting = this;
				MusicCacheSettingDataModel musicCacheSetting2 = optionSystemSetting._optionSystemSettingModel.MusicCacheSetting;
				optionSystemSetting._cacheMusicVocalAssetDeleter.SetCacheNumType(musicCacheSetting2.CacheNumType);
			});
			MusicCacheSettingDataModel musicCacheSetting = _optionSystemSettingModel.MusicCacheSetting;
			MusicSaveNumSettingDialog musicSaveNumSettingDialog = dialog;
			MusicCacheNumType cacheNumType = musicCacheSetting.CacheNumType;
			CacheMusicVocalAssetDeleter cacheMusicVocalAssetDeleter = _cacheMusicVocalAssetDeleter;
			musicSaveNumSettingDialog.Setup(cacheNumType, cacheMusicVocalAssetDeleter.TotalDeleteAssetBundleSize, _optionSystemSettingModel.ClientConfigMusicCacheNumModel.MusicCacheNumTexts, ShowMusicSaveNumSettingConfirmDialog, (MusicCacheNumType musicCacheNumType) =>
			{
				_cacheMusicVocalAssetDeleter.SetCacheNumType(musicCacheNumType);
				CacheMusicVocalAssetDeleter cacheMusicVocalAssetDeleter2 = _cacheMusicVocalAssetDeleter;
				dialog.UpdateTotalDeleteSizeText(cacheMusicVocalAssetDeleter2.TotalDeleteAssetBundleSize);
			});
		}

		private void ShowMusicSaveNumSettingConfirmDialog(MusicCacheNumType cacheNumType)
		{
			ScreenManager.Instance.Show2ButtonDialog<MusicSaveNumSettingConfirmDialog>(DialogType.MusicSaveNumSettingConfirmDialog, "", null, "WORD_DECIDE", "WORD_CANCEL", () =>
			{
				DeleteExtraMusicVocalAssetBundle(cacheNumType).Forget();
			}, () =>
			{
				OptionSystemSetting optionSystemSetting = this;
				MusicCacheSettingDataModel musicCacheSetting = optionSystemSetting._optionSystemSettingModel.MusicCacheSetting;
				optionSystemSetting._cacheMusicVocalAssetDeleter.SetCacheNumType(musicCacheSetting.CacheNumType);
				ShowMusicSaveNumSettingDialog();
			}).Setup(_optionSystemSettingModel.ClientConfigMusicCacheNumModel.MusicCacheNumTexts[cacheNumType], _cacheMusicVocalAssetDeleter.TotalDeleteAssetBundleSize);
		}

		private void OnDecidedMusicSaveNum(MusicCacheNumType musicCacheNumType)
		{
			DeleteExtraMusicVocalAssetBundle(musicCacheNumType).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask DeleteExtraMusicVocalAssetBundle(MusicCacheNumType musicCacheNumType)
		{
			ScreenLayerNetworkIndicator indicator = ShowNetworkIndicator();
			_cacheMusicVocalAssetDeleter.SetCacheNumType(musicCacheNumType);
			await _cacheMusicVocalAssetDeleter.DeleteExtraMusicVocalAssetBundle(this.GetCancellationTokenOnDestroy(), null);
			CacheMusicVocalAssetDeleter cacheMusicVocalAssetDeleter = _cacheMusicVocalAssetDeleter;
			_optionSystemSettingModel.SaveMusicCacheSettingData(musicCacheNumType, cacheMusicVocalAssetDeleter.CacheTargetMusicVocalIds);
			OptionSystemSettingModel optionSystemSettingModel = _optionSystemSettingModel;
			_cacheMusicVocalAssetDeleter.SetMusicCacheSetting(optionSystemSettingModel.MusicCacheSetting);
			HideNetworkIndicator(indicator);
			UpdateMusicBulkDownloadButton();
		}

		private void UpdateMusicBulkDownloadButton()
		{
			bool flag = IsDownloadedAllMusicVocalAssetBundle();
			musicBulkDownload.SetWordingKey((!flag) ? "WORD_BULK_DOWNLOAD" : "WORD_DOWNLOADED");
			global::Sekai.UI.UIPartsCommonButton uIPartsCommonButton = musicBulkDownload;
			if (flag)
			{
				uIPartsCommonButton.Disable();
			}
			else
			{
				uIPartsCommonButton.Enable();
			}
		}

		private bool IsDownloadedAllMusicVocalAssetBundle()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(userMusicLongMusicAssetBundleList) == 0;
		}

		public void UpdateLoacalData()
		{
			ApplicationLocalSettings applicationLocalSettings = settings;
			if (applicationLocalSettings != null)
			{
				applicationLocalSettings.DefaultMusicVer = defaultMusic.SelectedIndex;
				global::Sekai.UI.CustomIndexToggleGroup customIndexToggleGroup = screenFixed;
				settings.ScreenFixed = customIndexToggleGroup.SelectedIndex == 0;
				global::Sekai.UI.CustomIndexToggleGroup customIndexToggleGroup2 = showNoteSpeed;
				settings.ShowNoteSpeedDialog = customIndexToggleGroup2.SelectedIndex == 0;
				global::Sekai.UI.CustomIndexToggleGroup customIndexToggleGroup3 = notifyLiveBonusMax;
				settings.NotifyLiveBonusMax = customIndexToggleGroup3.SelectedIndex == 0;
			}
		}

		private bool GetObjectValueBool(global::Sekai.UI.CustomIndexToggleGroup toggleGroup)
		{
			return toggleGroup.SelectedIndex == 0;
		}

		private int GetObjectValueInt(global::Sekai.UI.CustomIndexToggleGroup toggleGroup)
		{
			return toggleGroup.SelectedIndex;
		}

		public bool IsDisplayLoginStatus()
		{
			int selectedIndex = showLoginStatus.SelectedIndex;
			if (initialized)
			{
				return selectedIndex == 0;
			}
			UserConfig userConfig = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserConfig;
			if (userConfig != null)
			{
				return userConfig.isDisplayLoginStatus;
			}
			return false;
		}

		private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
		{
			UnityEngine.Object hold = this;
			UIUtility.ShowDownloadErrorDialog(downloadInfo, async () =>
			{
				downloadInfo.ErrorAction = AssetBundleManager.DownloadErrorAction.Cancel;
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StopDownloadCoroutine();
				await MVSaveSettingUtility.UpdateMVCache(MusicCategory.mv).ToUniTask();
				await MVSaveSettingUtility.UpdateMVCache(MusicCategory.mv_2d).ToUniTask();
				await MVSaveSettingUtility.UpdateMVCache(MusicCategory.original).ToUniTask();
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				settings.MVCacheSettingDataConfig = applicationLocalSettings.MVCacheSettingDataConfig;
				OptionSystemSetting optionSystemSetting = this;
				OptionSystemSettingModel optionSystemSettingModel = optionSystemSetting._optionSystemSettingModel;
				optionSystemSetting._cacheMusicVocalAssetDeleter.SetMusicCacheSetting(optionSystemSettingModel.MusicCacheSetting);
				OptionSystemSetting optionSystemSetting2 = this;
				await optionSystemSetting2._cacheMusicVocalAssetDeleter.DeleteExtraMusicVocalAssetBundle(optionSystemSetting2.GetCancellationTokenOnDestroy(), null);
				_cacheMusicVocalAssetDeleter.UpdateCachedMusicVocalAssets();
				ScreenManager.Instance.ReleaseLoadingScreen(hold);
				ScreenManager.Instance.BackUIScreen();
				BackKeyChecker backKeyChecker = ScreenManager.Instance.BackKeyChecker;
				if (backKeyChecker == null)
				{
					throw new global::System.NullReferenceException();
				}
				backKeyChecker.EnableQuit = true;
			});
		}

		private CacheMusicVocalAssetDeleter CreateCacheMusicVocalAssetDeleter()
		{
			return new CacheMusicVocalAssetDeleter(new MusicCacheSettingDataModel(), _optionSystemSettingModel.ClientConfigMusicCacheNumModel);
		}
	}
}
