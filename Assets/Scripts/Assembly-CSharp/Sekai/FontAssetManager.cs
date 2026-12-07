using System;
using System.Collections.Generic;
using CP;
using TMPro;
using UnityEngine;

namespace Sekai
{
	public sealed class FontAssetManager : global::CP.SingletonMonoBehaviour<global::Sekai.FontAssetManager>
	{
		private global::TMPro.TMP_FontAsset _baseFontEB;

		private global::TMPro.TMP_FontAsset _builtInFontEB;

		private global::TMPro.TMP_FontAsset _dynamicFontEB;

		private global::TMPro.TMP_FontAsset _baseFontDB;

		private global::TMPro.TMP_FontAsset _builtInFontDB;

		private global::TMPro.TMP_FontAsset _dynamicFontDB;

		private bool _isOnDemandFontSetup;

		private readonly global::System.Collections.Generic.List<global::TMPro.TMP_FontAsset> _loadedOnDemandAssets = new global::System.Collections.Generic.List<global::TMPro.TMP_FontAsset>();

		public override void OnInitialize()
		{
			base.OnInitialize();
			_baseFontEB = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Base");
			ClearFallbackFontAsset(_baseFontEB);
			_dynamicFontEB = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Dynamic");
			_baseFontDB = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB SDF_Base");
			ClearFallbackFontAsset(_baseFontDB);
			_dynamicFontDB = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB SDF_Dynamic");
		}

		public override void OnFinalize()
		{
			base.OnFinalize();
			UnloadDynamicFontAsset();
			UnloadBaseFontAsset();
			UnloadOnDemandFontAsset();
		}

		public void SetupBuiltinFontAsset()
		{
			_builtInFontEB = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB-Builtin");
			ClearFallbackFontAsset(_baseFontEB);
			_baseFontEB.fallbackFontAssetTable.Add(_builtInFontEB);
			_baseFontEB.fallbackFontAssetTable.Add(_dynamicFontEB);
			_builtInFontDB = global::UnityEngine.Resources.Load<global::TMPro.TMP_FontAsset>("Font/FOT-RodinNTLGPro-DB-Builtin");
			ClearFallbackFontAsset(_baseFontDB);
			_baseFontDB.fallbackFontAssetTable.Add(_builtInFontDB);
			_baseFontDB.fallbackFontAssetTable.Add(_dynamicFontDB);
		}

		public void SetupOnDemandFontAsset()
		{
			if (!_isOnDemandFontSetup)
			{
				_isOnDemandFontSetup = true;
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("font/common");
				global::TMPro.TMP_FontAsset item = assetBundleLoader.LoadResource<global::TMPro.TMP_FontAsset>("FOT-RodinNTLGPro-EB-OnDemand.asset");
				_loadedOnDemandAssets.Add(item);
				ClearFallbackFontAsset(_baseFontEB);
				_baseFontEB.fallbackFontAssetTable.Add(item);
				_baseFontEB.fallbackFontAssetTable.Add(_dynamicFontEB);
				global::TMPro.TMP_FontAsset item2 = assetBundleLoader.LoadResource<global::TMPro.TMP_FontAsset>("FOT-RodinNTLGPro-DB-OnDemand.asset");
				_loadedOnDemandAssets.Add(item2);
				ClearFallbackFontAsset(_baseFontDB);
				_baseFontDB.fallbackFontAssetTable.Add(item2);
				_baseFontDB.fallbackFontAssetTable.Add(_dynamicFontDB);
				assetBundleLoader.Unload(unloadLoadedAssets: false);
				UnloadBuiltInFontAsset();
			}
		}

		private void ClearFallbackFontAsset(global::TMPro.TMP_FontAsset fontAsset)
		{
			global::System.Collections.Generic.List<global::TMPro.TMP_FontAsset> fallbackFontAssetTable = fontAsset.fallbackFontAssetTable;
			int count = fallbackFontAssetTable.Count;
			fallbackFontAssetTable.Clear();
		}

		private void UnloadBaseFontAsset()
		{
			if (_baseFontEB != null)
			{
				global::UnityEngine.Resources.UnloadAsset(_baseFontEB);
			}
			if (_baseFontDB != null)
			{
				global::UnityEngine.Resources.UnloadAsset(_baseFontDB);
			}
		}

		private void UnloadBuiltInFontAsset()
		{
			if (_builtInFontEB != null)
			{
				global::UnityEngine.Resources.UnloadAsset(_builtInFontEB);
			}
			if (_builtInFontDB != null)
			{
				global::UnityEngine.Resources.UnloadAsset(_builtInFontDB);
			}
		}

		private void UnloadDynamicFontAsset()
		{
			if (_dynamicFontEB != null)
			{
				_dynamicFontEB.ClearFontAssetData(setAtlasSizeToZero: true);
				global::UnityEngine.Resources.UnloadAsset(_dynamicFontEB);
			}
			if (_dynamicFontDB != null)
			{
				_dynamicFontDB.ClearFontAssetData(setAtlasSizeToZero: true);
				global::UnityEngine.Resources.UnloadAsset(_dynamicFontDB);
			}
		}

		private void UnloadOnDemandFontAsset()
		{
			global::System.Collections.Generic.List<global::TMPro.TMP_FontAsset> loadedOnDemandAssets = _loadedOnDemandAssets;
			int count = loadedOnDemandAssets.Count;
			bool flag = (uint)(count + -1) >> 31 != 0;
			int num = count + -1;
			bool flag2 = flag;
			while (!flag2)
			{
				if (loadedOnDemandAssets[num] != null)
				{
					global::UnityEngine.Resources.UnloadAsset(_loadedOnDemandAssets[num]);
					_loadedOnDemandAssets[num] = null;
				}
				loadedOnDemandAssets = _loadedOnDemandAssets;
				if (loadedOnDemandAssets == null)
				{
					throw new global::System.NullReferenceException();
				}
				bool flag3 = (uint)(num + -1) >> 31 != 0;
				num += -1;
				flag2 = flag3;
			}
			int count2 = loadedOnDemandAssets.Count;
			loadedOnDemandAssets.Clear();
		}

		private new void OnDestroy()
		{
			OnFinalize();
		}
	}
}
