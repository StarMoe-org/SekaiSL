using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class CollaborationModeToggle : global::UnityEngine.MonoBehaviour
	{
		internal enum LoadState
		{
			Executing,
			Succeeded,
			Failed
		}

		[global::UnityEngine.SerializeField]
		private UIPartsToggle _toggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage _backgorundImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage _iconOnImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage _iconOffImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Button _toggleButton;

		private MasterCollaborationModeModel _collaborationModeModel;

		private CollaborationModeToggleResourceLoadResult _loadResult;

		private global::System.Threading.CancellationToken _setupCancellationToken;

		public void Setup(MasterMusicAllModel musicAll)
		{
			_setupCancellationToken = gameObject.GetCancellationTokenOnDestroy();
			if (musicAll.ExistsCollaborationMode)
			{
				_collaborationModeModel = musicAll.CollaborationMode;
				SetupToggle();
				HideAssetBundleImage();
				Show();
				SetupCoreAsync().Forget();
			}
			else
			{
				Hide();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupCoreAsync()
		{
			Dispose();
			_loadResult = await LoadResourcesAsync();
			ApplyResourcesDownloadResult();
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.CollaborationModeToggleResourceLoadResult> LoadResourcesAsync()
		{
			LoadState loadState = LoadState.Executing;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.CheckNeedsDownload(_collaborationModeModel.OutGameAssetBundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundle(_collaborationModeModel.OutGameAssetBundleName, showDLIndicator: false, (AssetManager.BundleElement element) =>
				{
					loadState = ((element != null) ? LoadState.Succeeded : LoadState.Failed);
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => loadState == LoadState.Executing, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _setupCancellationToken);
			}
			else
			{
				loadState = LoadState.Succeeded;
			}
			CollaborationModeToggleResourceLoadResult result;
			if (loadState == LoadState.Failed)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "アセットバンドルのダウンロードに失敗 > asset bundle name : " + _collaborationModeModel.OutGameAssetBundleName);
				result = CollaborationModeToggleResourceLoadResult.CreateFailedResult();
			}
			else if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(_collaborationModeModel.OutGameAssetBundleName, unloadAssetLoader: false))
			{
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(_collaborationModeModel.OutGameAssetBundleName);
				if (assetBundleLoader != null)
				{
					global::UnityEngine.Texture texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture>("music_collabo_toggle_background");
					if (texture == null)
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "背景画像の読み込みに失敗");
						result = CollaborationModeToggleResourceLoadResult.CreateFailedResult();
					}
					else
					{
						global::UnityEngine.Texture texture2 = assetBundleLoader.LoadResource<global::UnityEngine.Texture>("music_collabo_toggle_icon_on");
						if (texture2 == null)
						{
							global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "ONアイコン画像の読み込みに失敗");
							result = CollaborationModeToggleResourceLoadResult.CreateFailedResult();
						}
						else
						{
							global::UnityEngine.Texture texture3 = assetBundleLoader.LoadResource<global::UnityEngine.Texture>("music_collabo_toggle_icon_off");
							if (texture3 == null)
							{
								global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "OFFアイコン画像の読み込みに失敗");
								result = CollaborationModeToggleResourceLoadResult.CreateFailedResult();
							}
							else
							{
								result = new CollaborationModeToggleResourceLoadResult(isSucceeded: true, texture, texture2, texture3);
							}
						}
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "画像読み込み用のAssetBundleLoaderの取得に失敗 > asset bundle name : " + _collaborationModeModel.OutGameAssetBundleName);
					result = CollaborationModeToggleResourceLoadResult.CreateFailedResult();
				}
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "ボタンのSE読み込みに失敗 > Asset");
				result = CollaborationModeToggleResourceLoadResult.CreateFailedResult();
			}
			return result;
		}

		private void SetupToggle()
		{
			MusicCollaborationModeCacheData musicCollaborationModeCacheData = MusicCollaborationModeCacheData.LoadFromStorage();
			_toggle.Setup((musicCollaborationModeCacheData.collaborationModeState != LiveMusicData.CollaborationModeState.On) ? UIPartsToggleBase.State.Off : UIPartsToggleBase.State.On);
			_toggle.OnToggleOn = OnToggleOn;
			_toggle.OnToggleOff = OnToggleOff;
		}

		private void ApplyResourcesDownloadResult()
		{
			CollaborationModeToggleResourceLoadResult loadResult = _loadResult;
			if (loadResult.IsSucceeded)
			{
				_backgorundImage.texture = loadResult.TextureBackground;
				_backgorundImage.SetNativeSize();
				CollaborationModeToggleResourceLoadResult loadResult2 = _loadResult;
				_iconOnImage.texture = loadResult2.TextureOn;
				_iconOnImage.SetNativeSize();
				CollaborationModeToggleResourceLoadResult loadResult3 = _loadResult;
				_iconOffImage.texture = loadResult3.TextureOff;
				_iconOffImage.SetNativeSize();
				ShowAssetBundleImage();
			}
			else
			{
				HideAssetBundleImage();
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			CollaborationModeToggleResourceLoadResult loadResult = _loadResult;
			if (loadResult != null)
			{
				loadResult.Clear();
				_loadResult = null;
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundleRefCount(_collaborationModeModel.OutGameAssetBundleName);
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_collaborationModeModel.OutGameAssetBundleName);
			}
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void OnToggleOn()
		{
			if (_loadResult == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(_loadResult.IsSucceeded ? "se_collabo_mode_on" : "SE_DECIDE1");
			MusicCollaborationModeCacheData musicCollaborationModeCacheData = MusicCollaborationModeCacheData.LoadFromStorage();
			musicCollaborationModeCacheData.collaborationModeState = LiveMusicData.CollaborationModeState.On;
			MusicCollaborationModeCacheData.SaveToStorage(musicCollaborationModeCacheData);
		}

		private void OnToggleOff()
		{
			MusicCollaborationModeCacheData musicCollaborationModeCacheData = MusicCollaborationModeCacheData.LoadFromStorage();
			musicCollaborationModeCacheData.collaborationModeState = LiveMusicData.CollaborationModeState.Off;
			MusicCollaborationModeCacheData.SaveToStorage(musicCollaborationModeCacheData);
		}

		private void ShowAssetBundleImage()
		{
			_backgorundImage.gameObject.SetActive(value: true);
			_iconOnImage.gameObject.SetActive(value: true);
			_iconOffImage.gameObject.SetActive(value: true);
		}

		private void HideAssetBundleImage()
		{
			_backgorundImage.gameObject.SetActive(value: false);
			_iconOnImage.gameObject.SetActive(value: false);
			_iconOffImage.gameObject.SetActive(value: false);
		}

		public void SwitchIsTouchable(bool isTouchable)
		{
			_toggleButton.interactable = isTouchable;
		}
	}
}
