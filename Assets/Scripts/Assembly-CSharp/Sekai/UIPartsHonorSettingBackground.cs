using System;
using System.Collections;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsHonorSettingBackground : UIPartsHonorSettingCellBase<UIPartsHonorSettingBackground>
	{
		private const string BACKGROUND_IMAGE_MAIN = "degree_main.png";

		private const string BACKGROUND_IMAGE_SUB = "degree_sub.png";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage backgroundImage;

		public global::Sekai.ApiData.MasterHonorBackground honorBackground;

		

		

		protected override void ApplyLockColorToContent(bool isLock)
		{
			backgroundImage.color = PaletteUtility.GetColor((!isLock) ? global::uPalette.Generated.ColorEntry.base_wh : global::uPalette.Generated.ColorEntry.text_dgr_a50);
		}

		protected override void ShowReleaseInfoDialog()
		{
			
		}

		private global::System.Collections.IEnumerator LoadAsync()
		{
			
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(AssetBundleNames.GetHonorBackgroundAssetBundleName(honorBackground.assetbundleName), null);
			if (loader != null)
			{
				try
				{
					yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loader.WaitForLoadedAssetBundle());
					AssetBundleLoader assetBundleLoader = loader;
					if (assetBundleLoader.AssetBundleResource != null)
					{
						{
							string[] allAssetNames = loader.AssetBundleResource.Bundle.GetAllAssetNames();
							if (this is null)
							{
								throw new global::System.NullReferenceException();
							}
							AssetBundleResource assetBundleResource = loader.AssetBundleResource;
							if (assetBundleResource == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (allAssetNames.Length == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.AssetBundle bundle = assetBundleResource.Bundle;
							if (bundle is null)
							{
								throw new global::System.NullReferenceException();
							}
							backgroundImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
						}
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
	}
}
