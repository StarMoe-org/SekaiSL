using System;
using System.Collections;
using CP;
using UnityEngine;

namespace Sekai
{
	public class WorldTreeCacheData : IMapResourceCacheData
	{
		private string bundleName;

		private int worldTreeId;

		private AssetBundleLoader loader;

		private global::UnityEngine.GameObject treePrefab;

		private MasterAreaSpiritWorldTree master;

		public global::UnityEngine.GameObject ItemPrefab => treePrefab;

		public int WorldTreeId => worldTreeId;

		public WorldTreeCacheData()
		{
			loader = null;
			treePrefab = null;
		}

		public void Init(int id)
		{
			worldTreeId = id;
			master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaSpiritWorldTree(worldTreeId);
			bundleName = AssetBundleNames.GetWorldTreeAssetBundleName(master.displayAssetbundleName);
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
			if (treePrefab == null)
			{
				MasterAreaSpiritWorldTree masterAreaSpiritWorldTree = master;
				AssetBundleLoader assetBundleLoader = loader;
				string displayAssetbundleName = masterAreaSpiritWorldTree.displayAssetbundleName;
				treePrefab = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(displayAssetbundleName);
				if (!(treePrefab == null))
				{
					return true;
				}
				object[] array = new object[2] { bundleName, null };
				if (displayAssetbundleName != null)
				{
					array[1] = displayAssetbundleName;
					global::CP.LogUtility.LogError("[AreaItemCacheData] LoadResource Error {0}.{1}", array);
					return false;
				}
				array[1] = displayAssetbundleName;
				global::CP.LogUtility.LogError("[AreaItemCacheData] LoadResource Error {0}.{1}", array);
				return false;
			}
			return true;
		}

		public global::System.Collections.IEnumerator LoadResourceAsync(global::UnityEngine.MonoBehaviour executor, global::System.Action onError)
		{
			if (treePrefab == null)
			{
				string fileName = master.displayAssetbundleName;
				loader.LoadResourceAsync<global::UnityEngine.GameObject>(fileName, executor, null);
				yield return executor.StartCoroutine(loader.WaitForLoadedResource());
				treePrefab = loader.GetAsyncLoadedResource<global::UnityEngine.GameObject>();
				if (treePrefab == null)
				{
					global::CP.LogUtility.LogError("[AreaItemCacheData] LoadResourceAsync Error {0}.{1}", bundleName, fileName);
					onError();
				}
			}
		}

		public void Destroy()
		{
			if (treePrefab != null)
			{
				treePrefab = null;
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
