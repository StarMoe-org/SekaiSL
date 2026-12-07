using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class LruAssetCacheDownload<TAsset> : LruAssetCacheGeneral<TAsset> where TAsset : UnityEngine.Object
	{
		public LruAssetCacheDownload(int maxCachedAssetCount, string logName)
			: base(maxCachedAssetCount, logName)
		{
		}

		protected override async global::Cysharp.Threading.Tasks.UniTask<TAsset> LoadAsync((string assetBundleName, string fileName) key)
		{
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(key.assetBundleName, null);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => loader.AssetBundleLoadState != AssetLoader.LoadState.Loading);
			AssetBundleLoader assetBundleLoader = loader;
			TAsset val2;
			if (assetBundleLoader.AssetBundleLoadState != AssetLoader.LoadState.Error && assetBundleLoader.LoadResource<UnityEngine.Object>(key.fileName) is TAsset val)
			{
				val2 = val;
				if (val2 is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			return val2;
		}

		protected override global::Cysharp.Threading.Tasks.UniTask UnloadAsync((string assetBundleName, string fileName) key)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(key.assetBundleName);
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}
	}
}
