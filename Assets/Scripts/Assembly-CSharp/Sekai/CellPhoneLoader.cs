using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CellPhoneLoader : global::UnityEngine.MonoBehaviour
	{
		public enum ImageType
		{
			img_smartphone,
			img_smartphone_you,
			img_smartphone_rival
		}

		public enum MaskImageType
		{
			mask_smartphone,
			mask_smartphone_jacket
		}

		[global::UnityEngine.SerializeField]
		private ImageType imageType;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage bodyImage;

		[global::UnityEngine.SerializeField]
		private MaskImageType maskImageType;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage maskImage;

		private void Awake()
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("ui/smartphone");
			if (bodyImage != null)
			{
				bodyImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(imageType.ToString());
			}
			if (maskImage != null)
			{
				maskImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(maskImageType.ToString());
			}
		}

		private void OnDestroy()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("ui/smartphone");
		}
	}
}
