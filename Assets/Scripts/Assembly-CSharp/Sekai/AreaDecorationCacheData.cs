using System;
using System.Collections;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class AreaDecorationCacheData : IMapResourceCacheData
	{
		private string bundleName;

		private int decorationId;

		private AssetBundleLoader loader;

		private global::UnityEngine.GameObject decorationPrefab;

		private global::Sekai.ApiData.MasterAreaDecoration master;

		public global::UnityEngine.GameObject DecorationPrefab => decorationPrefab;

		public int DecorationId => decorationId;

		public AreaDecorationCacheData()
		{
			loader = null;
			decorationPrefab = null;
		}

		public void Init(int id)
		{
			decorationId = id;
			master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaDecoration(decorationId);
			global::Sekai.ApiData.MasterAreaDecoration masterAreaDecoration = master;
			if (masterAreaDecoration != null)
			{
				bundleName = AssetBundleNames.GetAreaDecorationName(masterAreaDecoration.assetbundleName);
				return;
			}
			object[] array = new object[1];
			object obj = decorationId;
			if (obj != null)
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("[AreaDecorationCacheData] MasterAreaDecoration not found: id={0}", array);
			}
			else
			{
				array[0] = obj;
				global::CP.LogUtility.LogError("[AreaDecorationCacheData] MasterAreaDecoration not found: id={0}", array);
			}
		}

		public void Init(string id)
		{
		}

		public bool LoadBundle()
		{
			if (!string.IsNullOrEmpty(bundleName))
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
						global::CP.LogUtility.LogError("[AreaDecorationCacheData] LoadAssetBundle Error {0}", array);
						return false;
					}
					array[0] = text;
					global::CP.LogUtility.LogError("[AreaDecorationCacheData] LoadAssetBundle Error {0}", array);
					return false;
				}
				return true;
			}
			return false;
		}

		public global::System.Collections.IEnumerator LoadBundleAsync(global::UnityEngine.MonoBehaviour executor, global::System.Action onError)
		{
			if (!string.IsNullOrEmpty(bundleName))
			{
				if (loader != null)
				{
					yield break;
				}
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, null);
				yield return executor.StartCoroutine(loader.WaitForLoadedAssetBundle());
				if (loader.AssetBundleLoadState != AssetLoader.LoadState.Error)
				{
					yield break;
				}
				global::CP.LogUtility.LogError("[AreaDecorationCacheData] LoadBundleAsync Error {0}", bundleName);
			}
			onError();
		}

		public bool LoadResource()
		{
			if (master != null)
			{
				if (loader == null)
				{
					return false;
				}
				if (decorationPrefab == null)
				{
					global::Sekai.ApiData.MasterAreaDecoration masterAreaDecoration = master;
					AssetBundleLoader assetBundleLoader = loader;
					string assetbundleName = masterAreaDecoration.assetbundleName;
					decorationPrefab = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(assetbundleName);
					if (!(decorationPrefab == null))
					{
						return true;
					}
					object[] array = new object[2] { bundleName, null };
					if (assetbundleName != null)
					{
						array[1] = assetbundleName;
						global::CP.LogUtility.LogError("[AreaDecorationCacheData] LoadResource Error {0}.{1}", array);
						return false;
					}
					array[1] = assetbundleName;
					global::CP.LogUtility.LogError("[AreaDecorationCacheData] LoadResource Error {0}.{1}", array);
					return false;
				}
				return true;
			}
			return false;
		}

		public global::System.Collections.IEnumerator LoadResourceAsync(global::UnityEngine.MonoBehaviour executor, global::System.Action onError)
		{
			if (master != null && loader != null)
			{
				if (decorationPrefab == null)
				{
					string fileName = master.assetbundleName;
					loader.LoadResourceAsync<global::UnityEngine.GameObject>(fileName, executor, null);
					yield return executor.StartCoroutine(loader.WaitForLoadedResource());
					decorationPrefab = loader.GetAsyncLoadedResource<global::UnityEngine.GameObject>();
					if (decorationPrefab == null)
					{
						global::CP.LogUtility.LogError("[AreaDecorationCacheData] LoadResourceAsync Error {0}.{1}", bundleName, fileName);
						onError();
					}
				}
			}
			else
			{
				onError();
			}
		}

		public void Destroy()
		{
			if (decorationPrefab != null)
			{
				decorationPrefab = null;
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
