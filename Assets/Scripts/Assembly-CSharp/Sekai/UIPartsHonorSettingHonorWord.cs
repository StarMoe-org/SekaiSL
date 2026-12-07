using System;
using System.Collections;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsHonorSettingHonorWord : UIPartsHonorSettingCellBase<UIPartsHonorSettingHonorWord>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage wordImage;

		public global::Sekai.ApiData.MasterHonorWord honorWord;

		private int rarity;

		

		protected override void ApplyLockColorToContent(bool isLock)
		{
			wordImage.color = PaletteUtility.GetColor((!isLock) ? global::uPalette.Generated.ColorEntry.base_wh : global::uPalette.Generated.ColorEntry.text_dgr_a50);
		}

		protected override void ShowReleaseInfoDialog()
		{
			
		}

		private global::System.Collections.IEnumerator LoadAsync()
		{
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(AssetBundleNames.GetHonorWordAssetBundleName(honorWord.assetbundleName, rarity), null);
			if (loader != null)
			{
				try
				{
					yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loader.WaitForLoadedAssetBundle());
					AssetBundleResource assetBundleResource = loader.AssetBundleResource;
					if (assetBundleResource != null)
					{
						string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
						if (this is null)
						{
							throw new global::System.NullReferenceException();
						}
						AssetBundleResource assetBundleResource2 = loader.AssetBundleResource;
						if (assetBundleResource2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (allAssetNames.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.AssetBundle bundle = assetBundleResource2.Bundle;
						if (bundle is null)
						{
							throw new global::System.NullReferenceException();
						}
						wordImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
					}
				}
				finally
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(loader);
				}
				gameObject.SetActive(value: true);
				FinishLoad();
			}
			else
			{
				gameObject.SetActive(value: true);
				FinishLoad();
			}
		}

		public void ChangeRarity(int rarity)
		{
			this.rarity = rarity;
			StartLoad(LoadAsync());
		}
	}
}
