using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsHonorMedal : global::UnityEngine.MonoBehaviour
	{
		private const int LEVEL_PER_TIER = 10;

		private const int TIER_COUNT = 10;

		private const string MEDAL_TEXTURE_NAME_FORMAT = "icon_degree_medal{0}.png";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage medalImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mainSlotSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 subSlotSize;

		public bool Active
		{
			get
			{
				return gameObject.activeSelf;
			}
			set
			{
				gameObject.SetActive(value);
			}
		}

		public global::UnityEngine.Color Color
		{
			get
			{
				if (medalImage != null)
				{
					return medalImage.color;
				}
				return new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
			}
			set
			{
				if (medalImage != null)
				{
					medalImage.color = value;
				}
			}
		}

		

		public global::System.Collections.IEnumerator LoadAsync(int level)
		{
			gameObject.SetActive(value: false);
			if (medalImage == null)
			{
				yield break;
			}
			int tierNumber = (((int)(((long)((ulong)((level + -1) * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)((level + -1) * 1717986919L) >> 63) >= 9) ? 9 : ((int)(((long)((ulong)((level + -1) * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)((level + -1) * 1717986919L) >> 63)));
			if (level + -1 < 10)
			{
				yield break;
			}
			string honorMedalAssetBundleName = AssetBundleNames.GetHonorMedalAssetBundleName();
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(honorMedalAssetBundleName, null);
			yield return loader.WaitForLoadedAssetBundle();
			if (loader.AssetBundleResource == null)
			{
				yield break;
			}
			if (medalImage == null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(loader);
				yield break;
			}
			global::UnityEngine.Texture texture = loader.LoadResource<global::UnityEngine.Texture>($"icon_degree_medal{tierNumber.ToString()}.png");
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(loader);
			if (!(texture == null))
			{
				medalImage.texture = texture;
				gameObject.SetActive(value: true);
			}
		}

		private void OnDestroy()
		{
			if (medalImage != null)
			{
				medalImage.texture = null;
			}
		}

		public UIPartsHonorMedal()
		{
			mainSlotSize.x = 64f;
			mainSlotSize.y = 72f;
			subSlotSize.x = 52f;
			subSlotSize.y = 58f;
		}
	}
}
