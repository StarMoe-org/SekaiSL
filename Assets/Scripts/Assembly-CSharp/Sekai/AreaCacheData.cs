using System;
using System.Collections;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaCacheData : IMapResourceCacheData
	{
		private string bundleName;

		private int areaId;

		private AssetBundleLoader loader;

		private global::UnityEngine.GameObject areaPrefab;

		private string areaPrefabName;

		private MasterArea master;

		public global::UnityEngine.GameObject AreaPrefab => areaPrefab;

		public AreaCacheData()
		{
			loader = null;
			areaPrefab = null;
		}

		public void Init(int id)
		{
			areaId = id;
			master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(areaId);
			if (SpecialSeasonUtility.ExistsSpecialSeasonArea(areaId, SpecialSeasonAreaUseType.area))
			{
				MasterSpecialSeasonArea specialSeasonArea = SpecialSeasonUtility.GetSpecialSeasonArea(areaId, SpecialSeasonAreaUseType.area);
				SetupBundleName(specialSeasonArea.assetbundleName, specialSeasonArea.fileName);
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(bundleName))
				{
					SetupDefaultBundleName();
				}
			}
			else
			{
				SetupDefaultBundleName();
			}
		}

		private void SetupDefaultBundleName()
		{
			MasterArea masterArea = master;
			string fileName = ((masterArea == null) ? string.Format("area/area" + areaId) : masterArea.assetbundleName);
			SetupBundleName(fileName, fileName);
		}

		private void SetupBundleName(string bundleName, string fileName)
		{
			this.bundleName = AssetBundleNames.GetAreaName(bundleName);
			areaPrefabName = fileName;
		}

		public void Init(string id)
		{
		}

		public bool LoadBundle()
		{
			if (loader == null)
			{
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(bundleName);
				AssetBundleLoader assetBundleLoader = loader;
				if (assetBundleLoader != null && assetBundleLoader.AssetBundleLoadState != AssetLoader.LoadState.Error)
				{
					return true;
				}
				object[] array = new object[1];
				string text = bundleName;
				if (text != null)
				{
					array[0] = text;
					global::CP.LogUtility.LogError("[AreaResourceCahce] LoadAssetBundle Error {0}", array);
					return false;
				}
				array[0] = text;
				global::CP.LogUtility.LogError("[AreaResourceCahce] LoadAssetBundle Error {0}", array);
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
				AssetBundleLoader assetBundleLoader = loader;
				if (assetBundleLoader == null || assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Error)
				{
					global::CP.LogUtility.LogError("[AreaResourceCahce] LoadAssetBundleAsync Error {0}", bundleName);
					onError();
				}
			}
		}

		public bool LoadResource()
		{
			if (areaPrefab == null)
			{
				UnityEngine.Object[] array = loader.AB.LoadAllAssets();
				areaPrefab = loader.LoadResource<global::UnityEngine.GameObject>(areaPrefabName);
				if (!(areaPrefab == null))
				{
					return true;
				}
				object[] array2 = new object[2] { bundleName, null };
				string text = areaPrefabName;
				if (text != null)
				{
					array2[1] = text;
					global::CP.LogUtility.LogError("[AreaResourceCahce] LoadResource Error {0}.{1}", array2);
					return false;
				}
				array2[1] = text;
				global::CP.LogUtility.LogError("[AreaResourceCahce] LoadResource Error {0}.{1}", array2);
				return false;
			}
			return true;
		}

		public global::System.Collections.IEnumerator LoadResourceAsync(global::UnityEngine.MonoBehaviour executor, global::System.Action onError)
		{
			if (areaPrefab == null)
			{
				yield return loader.AB.LoadAllAssetsAsync();
				loader.LoadResourceAsync<global::UnityEngine.GameObject>(areaPrefabName, executor, null);
				yield return executor.StartCoroutine(loader.WaitForLoadedResource());
				areaPrefab = loader.GetAsyncLoadedResource<global::UnityEngine.GameObject>();
				if (areaPrefab == null)
				{
					global::CP.LogUtility.LogError("[AreaResourceCahce] LoadResourceAsync Error {0}.{1}", bundleName, areaPrefabName);
					onError();
				}
			}
		}

		public void Destroy()
		{
			if (areaPrefab != null)
			{
				areaPrefab = null;
			}
			if (loader != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(loader, unloadLoadedAssets: false);
				}
				loader = null;
			}
		}
	}
}
