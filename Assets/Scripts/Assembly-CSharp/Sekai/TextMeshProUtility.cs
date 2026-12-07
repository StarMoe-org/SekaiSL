using System.Collections.Generic;
using CP;
using TMPro;
using UnityEngine;

namespace Sekai
{
	public static class TextMeshProUtility
	{
		public static void SetupBuiltinFontAsset()
		{
			global::TMPro.TMP_FontAsset tMP_FontAsset = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Base");
			global::TMPro.TMP_FontAsset item = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB-Builtin");
			global::TMPro.TMP_FontAsset item2 = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Dynamic");
			global::System.Collections.Generic.List<global::TMPro.TMP_FontAsset> fallbackFontAssetTable = tMP_FontAsset.fallbackFontAssetTable;
			int count = fallbackFontAssetTable.Count;
			fallbackFontAssetTable.Clear();
			if (count > 0)
			{
				fallbackFontAssetTable = tMP_FontAsset.fallbackFontAssetTable;
			}
			fallbackFontAssetTable.Add(item);
			tMP_FontAsset.fallbackFontAssetTable.Add(item2);
			global::TMPro.TMP_FontAsset tMP_FontAsset2 = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB SDF_Base");
			global::TMPro.TMP_FontAsset item3 = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB-Builtin");
			global::TMPro.TMP_FontAsset item4 = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB SDF_Dynamic");
			global::System.Collections.Generic.List<global::TMPro.TMP_FontAsset> fallbackFontAssetTable2 = tMP_FontAsset2.fallbackFontAssetTable;
			int count2 = fallbackFontAssetTable2.Count;
			fallbackFontAssetTable2.Clear();
			if (count2 > 0)
			{
				fallbackFontAssetTable2 = tMP_FontAsset2.fallbackFontAssetTable;
			}
			fallbackFontAssetTable2.Add(item3);
			tMP_FontAsset2.fallbackFontAssetTable.Add(item4);
		}

		public static void SetupOnDemandFontAsset()
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("font/common");
			global::TMPro.TMP_FontAsset tMP_FontAsset = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Base");
			if (assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Ready)
			{
				assetBundleLoader.LoadAssetBundle("font/common");
			}
			global::TMPro.TMP_FontAsset tMP_FontAsset2 = assetBundleLoader.LoadResource<global::TMPro.TMP_FontAsset>("FOT-RodinNTLGPro-EB-OnDemand.asset");
			global::TMPro.TMP_FontAsset item = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Dynamic");
			if (tMP_FontAsset2 == null)
			{
				global::CP.LogUtility.LogError("fontAssetが読み込めないためスキップします");
				return;
			}
			foreach (global::TMPro.TMP_FontAsset item4 in tMP_FontAsset.fallbackFontAssetTable)
			{
				global::UnityEngine.Resources.UnloadAsset(item4);
			}
			global::System.Collections.Generic.List<global::TMPro.TMP_FontAsset> fallbackFontAssetTable = tMP_FontAsset.fallbackFontAssetTable;
			int count = fallbackFontAssetTable.Count;
			fallbackFontAssetTable.Clear();
			if (count > 0)
			{
				fallbackFontAssetTable = tMP_FontAsset.fallbackFontAssetTable;
			}
			fallbackFontAssetTable.Add(tMP_FontAsset2);
			tMP_FontAsset.fallbackFontAssetTable.Add(item);
			global::TMPro.TMP_FontAsset tMP_FontAsset3 = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB SDF_Base");
			global::TMPro.TMP_FontAsset item2 = assetBundleLoader.LoadResource<global::TMPro.TMP_FontAsset>("FOT-RodinNTLGPro-DB-OnDemand.asset");
			global::TMPro.TMP_FontAsset item3 = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB SDF_Dynamic");
			foreach (global::TMPro.TMP_FontAsset item5 in tMP_FontAsset3.fallbackFontAssetTable)
			{
				global::UnityEngine.Resources.UnloadAsset(item5);
			}
			global::System.Collections.Generic.List<global::TMPro.TMP_FontAsset> fallbackFontAssetTable2 = tMP_FontAsset3.fallbackFontAssetTable;
			int count2 = fallbackFontAssetTable2.Count;
			fallbackFontAssetTable2.Clear();
			if (count2 > 0)
			{
				fallbackFontAssetTable2 = tMP_FontAsset3.fallbackFontAssetTable;
			}
			fallbackFontAssetTable2.Add(item2);
			tMP_FontAsset3.fallbackFontAssetTable.Add(item3);
			assetBundleLoader.Unload(unloadLoadedAssets: false);
		}
	}
}
