using System;
using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsHonorSettingWord : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage background;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage wordImage;

		private global::System.Collections.IEnumerator loadHandle;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject currentObject;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		public MasterBondsHonorWord bondsHonorWord;

		private int rarity;

		

		public bool IsLock
		{
			get
			{
				return lockObject.activeSelf;
			}
			private set
			{
				lockObject.SetActive(value);
				global::Sekai.UI.CustomImage customImage = background;
				if (value)
				{
					customImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.disable_a50);
					wordImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_dgr_a50);
					frameImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.disable_a50);
				}
				else
				{
					customImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_empty1);
					wordImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_wh);
					frameImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_empty1);
				}
			}
		}

		public bool IsSelected
		{
			get
			{
				return currentObject.activeSelf;
			}
			set
			{
				currentObject.SetActive(value);
			}
		}

		public global::System.Action<global::Sekai.UIPartsHonorSettingWord> OnClick { get; set; }

		

		private void OnLongPress()
		{
			
		}

		private void OnClickCell()
		{
			if (lockObject.activeSelf)
			{
				
				return;
			}
			OnClick?.Invoke(this);
		}

		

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
			int loadCount = 1;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(AssetBundleNames.GetBondsHonorWordAssetBundleName(bondsHonorWord.assetbundleName, rarity), (AssetBundleLoader _loader) =>
			{
				if (_loader != null)
				{
					AssetBundleResource assetBundleResource = _loader.AssetBundleResource;
					if (assetBundleResource == null)
					{
						loadCount += -1;
						return;
					}
					string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
					UIPartsHonorSettingWord uIPartsHonorSettingWord = this;
					if (uIPartsHonorSettingWord is null)
					{
						throw new global::System.NullReferenceException();
					}
					AssetBundleResource assetBundleResource2 = _loader.AssetBundleResource;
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
					uIPartsHonorSettingWord.wordImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(_loader);
				}
				loadCount += -1;
			});
			while (loadCount > 0)
			{
				yield return null;
			}
			gameObject.SetActive(value: true);
			loadHandle = null;
		}

		public void ChangeRarity(int rarity)
		{
			this.rarity = rarity;
			KillIfLoading();
			loadHandle = LoadAsync();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
		}
	}
}
