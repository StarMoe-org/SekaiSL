using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai.UI
{
	public class UIAtlasImageLoader : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.AtlasImage _atlasImage;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject _loadingObject;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject _notFoundObject;

		[global::UnityEngine.SerializeField]
		protected bool _doCache = true;

		[global::UnityEngine.SerializeField]
		protected bool _showIndicator = true;

		[global::UnityEngine.SerializeField]
		protected bool _onDisableUnload;

		private string _bundleName;

		private string _imageName;

		private global::Sekai.AssetManager.BundleElementLoadStatus _loadStatus;

		private bool _reserved;

		private string _reserveBundleName;

		private string _reserveAtlasName;

		private string _reserveImageName;

		private global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> _reserveLruCache;

		private global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object> _lruCacheHandle;

		private global::System.Action<global::Sekai.AssetManager.BundleElement> _onSuccess;

		private global::System.Action<global::Sekai.AssetManager.BundleElement> _onError;

		public global::System.Func<global::Sekai.AssetManager.BundleElement, bool> OnPreUpdate { get; set; }

		public global::Sekai.AtlasImage AtlasImage => _atlasImage;

		public void Load(string assetBundleName, string atlasName, string imageName, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null, global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> lruCache = null)
		{
			if (_atlasImage == null)
			{
				_atlasImage = GetComponent<global::Sekai.AtlasImage>();
				if (_atlasImage == null)
				{
					global::Sekai.AssetManager.BundleElement bundleElement = new global::Sekai.AssetManager.BundleElement(global::Sekai.AssetManager.BundleElementLoadMode.AllLoad, assetBundleName, atlasName, _doCache, _showIndicator, OnLoadFinished);
					bundleElement.LoadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Error;
					_loadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Error;
					onError?.Invoke(bundleElement);
					return;
				}
			}
			_onSuccess = onSuccess;
			_onError = onError;
			global::Sekai.AssetManager.BundleElementLoadStatus loadStatus = _loadStatus;
			_reserved = loadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.ResourceLoading;
			if (loadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.ResourceLoading)
			{
				_reserveBundleName = assetBundleName;
				_reserveAtlasName = atlasName;
				_reserveImageName = imageName;
				_reserveLruCache = lruCache;
			}
			else
			{
				Load(assetBundleName, atlasName, imageName, lruCache);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<(bool isSuccess, global::Sekai.AssetManager.BundleElement element)> LoadAsync(string assetBundleName, string atlasName, string fileName, global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> lruCache = null, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			ct.ThrowIfCancellationRequested();
			if (_atlasImage != null)
			{
				_atlasImage.enabled = false;
			}
			SetActiveLoadingObject(isActive: true);
			SetActiveNotFoundObject(isActive: false);
			global::Sekai.AssetManager.BundleElement asset = null;
			bool isFinished = false;
			bool isSuccess = false;
			Load(assetBundleName, atlasName, fileName, (global::Sekai.AssetManager.BundleElement elem) =>
			{
				if (!ct.IsCancellationRequested)
				{
					asset = elem;
					isFinished = true;
					isSuccess = true;
				}
			}, (global::Sekai.AssetManager.BundleElement elem) =>
			{
				if (!ct.IsCancellationRequested)
				{
					asset = elem;
					isFinished = true;
				}
			}, lruCache);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			SetActiveLoadingObject(isActive: false);
			SetActiveNotFoundObject(isActive: false);
			if (_atlasImage != null)
			{
				_atlasImage.enabled = true;
			}
			return (!ct.IsCancellationRequested) ? (isSuccess, asset) : (false, null);
		}

		public void Unload()
		{
			if (_lruCacheHandle.IsValid())
			{
				_lruCacheHandle.Dispose();
				_bundleName = string.Empty;
			}
			else if (!string.IsNullOrEmpty(_bundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_bundleName);
				_bundleName = string.Empty;
			}
		}

		public void ResetLoadingObject()
		{
			SetActiveLoadingObject(isActive: false);
			SetActiveNotFoundObject(isActive: false);
		}

		public void SetActiveLoadingObject(bool isActive)
		{
			if (_loadingObject != null)
			{
				_loadingObject.SetActive(isActive);
			}
		}

		public void SetActiveNotFoundObject(bool isActive)
		{
			if (_notFoundObject != null)
			{
				_notFoundObject.SetActive(isActive);
			}
		}

		public void SetupSize(global::UnityEngine.Vector2 size)
		{
			_atlasImage.rectTransform.sizeDelta = size;
		}

		public void HideTargetGraphic()
		{
			if (!global::CP.GameObjectUtility.IsNull(_atlasImage))
			{
				_atlasImage.gameObject.SetActive(value: false);
			}
		}

		private void Load(string assetBundleName, string atlasName, string imageName, global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> lruCache = null)
		{
			_bundleName = assetBundleName;
			_imageName = imageName;
			if (_atlasImage != null)
			{
				_atlasImage.enabled = false;
			}
			SetActiveLoadingObject(isActive: true);
			SetActiveNotFoundObject(isActive: false);
			global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object> lruCacheHandle = _lruCacheHandle;
			_loadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.ResourceLoading;
			if (lruCache != null)
			{
				LoadWithLruCache(assetBundleName, atlasName, lruCache).Forget();
			}
			else
			{
				global::Sekai.AssetManager.BundleElement bundleElement = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAndDownload(assetBundleName, atlasName, _doCache, _showIndicator, OnLoadFinished);
			}
			lruCacheHandle.Dispose();
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadWithLruCache(string assetBundleName, string fileName, global::Sekai.LruAssetCacheGeneral<global::UnityEngine.Object> lruCache)
		{
			_lruCacheHandle = lruCache.GetHandle((assetBundleName, fileName));
			global::Sekai.AssetManager.BundleElement resultElement = new global::Sekai.AssetManager.BundleElement(global::Sekai.AssetManager.BundleElementLoadMode.AllLoad, assetBundleName, fileName, _doCache, _showIndicator, null);
			global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object>.Result result = await _lruCacheHandle.GetResultAsync();
			bool isError = result.isError;
			UnityEngine.Object loadedObjectWhenSucceeded = result.loadedObjectWhenSucceeded;
			bool flag = isError;
			global::Sekai.AssetManager.BundleElement bundleElement = resultElement;
			if (!flag)
			{
				bundleElement.LoadedResource = loadedObjectWhenSucceeded;
				bundleElement.LoadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Success;
			}
			else
			{
				bundleElement.LoadStatus = global::Sekai.AssetManager.BundleElementLoadStatus.Error;
			}
			global::CP.SystemUtility.SafeCallback(OnLoadFinished, resultElement);
		}

		private void OnLoadFinished(global::Sekai.AssetManager.BundleElement element)
		{
			if (_reserved)
			{
				_reserved = false;
				Load(_reserveBundleName, _reserveAtlasName, _reserveImageName, _reserveLruCache);
				_reserveLruCache = null;
				return;
			}
			_loadStatus = element.LoadStatus;
			SetActiveLoadingObject(isActive: false);
			if (element.LoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.Success)
			{
				if (_atlasImage != null)
				{
					_atlasImage.enabled = true;
				}
				global::System.Func<global::Sekai.AssetManager.BundleElement, bool> func = OnPreUpdate;
				if (func == null || func(element))
				{
					global::Sekai.AtlasImage atlasImage = _atlasImage;
					UnityEngine.Object loadedResource = element.LoadedResource;
					atlasImage.Atlas = ((loadedResource is null) ? null : (loadedResource as global::UnityEngine.U2D.SpriteAtlas));
					_atlasImage.SpriteName = _imageName;
					if (!(_atlasImage.sprite == null))
					{
						SetActiveNotFoundObject(isActive: false);
						global::CP.SystemUtility.SafeCallback(_onSuccess, element);
					}
					else
					{
						global::CP.SystemUtility.SafeCallback(_onError, element);
						SetActiveNotFoundObject(isActive: true);
					}
				}
				else
				{
					SetActiveNotFoundObject(isActive: false);
					global::CP.SystemUtility.SafeCallback(_onSuccess, element);
				}
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(_onError, element);
				SetActiveNotFoundObject(isActive: true);
			}
		}

		private void OnDisable()
		{
			if (_onDisableUnload)
			{
				Unload();
			}
		}
	}
}
