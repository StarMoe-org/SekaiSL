using System;
using System.Collections;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsBondsHonorWordImage : global::UnityEngine.MonoBehaviour
	{
		private enum Mode
		{
			BondsHonorWord,
			HonorWord,
			HonorBackground
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage wordImage;

		private global::System.Collections.IEnumerator loadHandle;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		public MasterBondsHonorWord bondsHonorWord;

		public global::Sekai.ApiData.MasterHonorWord honorWord;

		public global::Sekai.ApiData.MasterHonorBackground honorBackground;

		private int rarity;

		private Mode mode;

		

		

		

		

		public void KillIfLoading()
		{
			if (loadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadHandle);
			}
			loadHandle = null;
		}

		

		public void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.Transform transform = base.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			
			
		}

		public void Release()
		{
			KillIfLoading();
			UnityEngine.Object.Destroy(gameObject);
		}

		private global::System.Collections.IEnumerator LoadAsync()
		{
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(AssetBundleNames.GetBondsHonorWordAssetBundleName(bondsHonorWord.assetbundleName, rarity), null);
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
				loadHandle = null;
			}
			else
			{
				gameObject.SetActive(value: true);
				loadHandle = null;
			}
		}

		private global::System.Collections.IEnumerator LoadHonorWordAsync()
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
				loadHandle = null;
			}
			else
			{
				gameObject.SetActive(value: true);
				loadHandle = null;
			}
		}

		

		public void ChangeRarity(int rarity)
		{
			if (mode != Mode.HonorBackground)
			{
				this.rarity = rarity;
				KillIfLoading();
				loadHandle = ((mode != Mode.HonorWord) ? LoadAsync() : LoadHonorWordAsync());
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
			}
		}
	}
}
