using System;
using System.Collections;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaItemCacheData : IMapResourceCacheData
	{
		private string bundleName;

		private int areaItemId;

		private AssetBundleLoader loader;

		private global::UnityEngine.GameObject itemPrefab;

		private MasterAreaItem master;

		public global::UnityEngine.GameObject ItemPrefab => itemPrefab;

		public int AreaItemId => areaItemId;

		public AreaItemCacheData()
		{
			loader = null;
			itemPrefab = null;
		}

		public void Init(int id)
		{
			areaItemId = id;
			master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItem(areaItemId);
			bundleName = AssetBundleNames.GetAreaItemName(master.assetbundleName);
		}

		public void Init(string id)
		{
		}

		public bool LoadBundle()
		{
			if (loader == null)
			{
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
				if (loader.AssetBundleLoadState != AssetLoader.LoadState.Error)
				{
					return true;
				}
				object[] array = new object[1];
				string text = bundleName;
				if (text != null)
				{
					array[0] = text;
					global::CP.LogUtility.LogError("[AreaItemCacheData] LoadAssetBundle Error {0}", array);
					return false;
				}
				array[0] = text;
				global::CP.LogUtility.LogError("[AreaItemCacheData] LoadAssetBundle Error {0}", array);
				return false;
			}
			return true;
		}

		public global::System.Collections.IEnumerator LoadBundleAsync(global::UnityEngine.MonoBehaviour executor, global::System.Action onError)
		{
			if (loader == null)
			{
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, null);
				yield return executor.StartCoroutine(loader.WaitForLoadedAssetBundle());
				if (loader.AssetBundleLoadState == AssetLoader.LoadState.Error)
				{
					global::CP.LogUtility.LogError("[AreaItemCacheData] LoadBundleAsync Error {0}", bundleName);
					onError();
				}
			}
		}

		public bool LoadResource()
		{
			if (itemPrefab == null)
			{
				string text = $"{master.assetbundleName}";
				itemPrefab = loader.LoadResource<global::UnityEngine.GameObject>(text);
				if (!(itemPrefab == null))
				{
					return true;
				}
				object[] array = new object[2] { bundleName, null };
				if (text != null)
				{
					array[1] = text;
					global::CP.LogUtility.LogError("[AreaItemCacheData] LoadResource Error {0}.{1}", array);
					return false;
				}
				array[1] = text;
				global::CP.LogUtility.LogError("[AreaItemCacheData] LoadResource Error {0}.{1}", array);
				return false;
			}
			return true;
		}

		public global::System.Collections.IEnumerator LoadResourceAsync(global::UnityEngine.MonoBehaviour executor, global::System.Action onError)
		{
			if (itemPrefab == null)
			{
				string fileName = $"{master.assetbundleName}";
				loader.LoadResourceAsync<global::UnityEngine.GameObject>(fileName, executor, null);
				yield return executor.StartCoroutine(loader.WaitForLoadedResource());
				itemPrefab = loader.GetAsyncLoadedResource<global::UnityEngine.GameObject>();
				if (itemPrefab == null)
				{
					global::CP.LogUtility.LogError("[AreaItemCacheData] LoadResourceAsync Error {0}.{1}", bundleName, fileName);
					onError();
				}
			}
		}

		public void Destroy()
		{
			if (itemPrefab != null)
			{
				itemPrefab = null;
			}
			if (loader != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(loader);
				}
				loader = null;
			}
		}
	}
}
