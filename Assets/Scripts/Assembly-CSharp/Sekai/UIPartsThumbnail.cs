using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsThumbnail : global::UnityEngine.MonoBehaviour
	{
		public enum Size
		{
			S,
			M,
			MM,
			ML,
			L,
			LM,
			LL,
			XL,
			Manual
		}

		public enum LabelType
		{
			None,
			Limited,
			Fes
		}

		private const float SIZE_S = 0.3f;

		private const float SIZE_M = 0.66f;

		private const float SIZE_MM = 0.8f;

		private const float SIZE_ML = 0.85f;

		private const float SIZE_L = 1f;

		private const float SIZE_LM = 1.083f;

		private const float SIZE_LL = 1.2f;

		private const float SIZE_XL = 1.5f;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomRawImage thumbnailImage;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UITextureLoader textureLoader;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh innerText;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.CanvasGroup thumbnailCanvasGroup;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject disableCover;

		[global::UnityEngine.SerializeField]
		private bool preserveAspect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage labelImage;

		private global::System.Action<global::Sekai.AssetManager.BundleElement> onLoadSuccessEvent;

		protected UserResource userResource;

		public global::Sekai.UI.CustomRawImage ThumbnailImage => thumbnailImage;

		public UserResource UserResource => userResource;

		public global::Sekai.UI.CustomTextMesh InterText => innerText;

		public bool VisibleInnerText
		{
			get
			{
				if (innerText == null)
				{
					return false;
				}
				return innerText.gameObject.activeSelf;
			}
			set
			{
				if (!(innerText == null))
				{
					innerText.gameObject.SetActive(value);
				}
			}
		}

		public bool Enabled
		{
			get
			{
				if (disableCover == null)
				{
					return true;
				}
				return !disableCover.activeSelf;
			}
			set
			{
				if (!(disableCover == null))
				{
					disableCover.SetActive(!value);
				}
			}
		}

		public bool PreserveAspect
		{
			get
			{
				return preserveAspect;
			}
			set
			{
				preserveAspect = value;
			}
		}

		public AssetManager.BundleElementLoadStatus LoadStatus => textureLoader.LoadStatus;

		public LruAssetCacheLoadingState LruCacheState => textureLoader.LruCacheState;

		public int ItemQuantity { get; private set; }

		public void SetSize(Size size)
		{
			if ((uint)size <= 7u)
			{
				global::UnityEngine.Transform transform;
				float num;
				float y;
				float z;
				switch (size)
				{
				case Size.XL:
					transform = base.transform;
					num = 1.5f;
					y = 1.5f;
					z = 1.5f;
					break;
				case Size.LL:
					transform = base.transform;
					num = 1.2f;
					y = num;
					z = 1f;
					break;
				case Size.LM:
					transform = base.transform;
					num = 1.083f;
					y = num;
					z = 1f;
					break;
				case Size.L:
					transform = base.transform;
					num = 1f;
					y = 1f;
					z = 1f;
					break;
				case Size.ML:
					transform = base.transform;
					num = 0.85f;
					y = num;
					z = 1f;
					break;
				case Size.MM:
					transform = base.transform;
					num = 0.8f;
					y = num;
					z = 1f;
					break;
				case Size.M:
					transform = base.transform;
					num = 0.66f;
					y = num;
					z = 1f;
					break;
				default:
					transform = base.transform;
					num = 0.3f;
					y = num;
					z = 1f;
					break;
				}
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = num,
					y = y,
					z = z
				};
			}
		}

		private float GetSize()
		{
			return transform.localScale.x;
		}

		public void SetAlpha(float alpha)
		{
			thumbnailCanvasGroup.alpha = alpha;
		}

		public void Show()
		{
			thumbnailCanvasGroup.alpha = 1f;
			thumbnailCanvasGroup.interactable = true;
			thumbnailCanvasGroup.blocksRaycasts = true;
		}

		public void Hide()
		{
			thumbnailCanvasGroup.alpha = 0f;
			thumbnailCanvasGroup.interactable = false;
			thumbnailCanvasGroup.blocksRaycasts = false;
		}

		public global::DG.Tweening.Sequence ShowThumbnailWithEase(float duration, float delay, float startSizeMultiply = 1.2f, Size size = Size.L, global::System.Action onFinished = null)
		{
			if (thumbnailCanvasGroup == null)
			{
				return null;
			}
			float size2 = GetSize();
			thumbnailCanvasGroup.alpha = 0f;
			return global::DG.Tweening.DOTween.Sequence().Append(global::DG.Tweening.DOVirtual.Float(size2 * startSizeMultiply, size2, duration, (float num) =>
			{
				global::UnityEngine.Transform transform = this.transform;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				float x = global::UnityEngine.Vector3.one.x;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = x * num,
					y = y * num,
					z = z * num
				};
			}).SetEase(global::DG.Tweening.Ease.OutBack)).Join(thumbnailCanvasGroup.DOFade(1f, duration).SetEase(global::DG.Tweening.Ease.OutQuad))
				.SetDelay(delay)
				.OnComplete(() =>
				{
					onFinished?.Invoke();
				});
		}

		public void SetSizeDelta(global::UnityEngine.Vector2 size)
		{
			(transform as global::UnityEngine.RectTransform).sizeDelta = size;
		}

		public virtual void Load(string bundleName, string fileName, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null, LruAssetCacheGeneral<UnityEngine.Object> lruCache = null)
		{
			onLoadSuccessEvent = onSuccess;
			textureLoader.Load(bundleName, fileName, OnLoadSuccess, onError, lruCache);
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask LoadAsync(string bundleName, string fileName, global::System.Threading.CancellationToken ct, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null, LruAssetCacheGeneral<UnityEngine.Object> lruCache = null)
		{
			onLoadSuccessEvent = onSuccess;
			(bool, AssetManager.BundleElement) tuple = await textureLoader.LoadAsync(bundleName, fileName, lruCache, ct);
			if (!tuple.Item1)
			{
				AssetManager.BundleElement item = tuple.Item2;
				onError?.Invoke(item);
			}
			else
			{
				AssetManager.BundleElement item2 = tuple.Item2;
				OnLoadSuccess(item2);
				onSuccess?.Invoke(item2);
			}
		}

		protected void OnLoadSuccess(AssetManager.BundleElement element)
		{
			if (element.LoadStatus == AssetManager.BundleElementLoadStatus.Success)
			{
				if (!preserveAspect)
				{
					global::CP.SystemUtility.SafeCallback(onLoadSuccessEvent, element);
					return;
				}
				UnityEngine.Object loadedResource = element.LoadedResource;
				global::UnityEngine.Texture2D texture2D = ((loadedResource is null) ? null : (loadedResource as global::UnityEngine.Texture2D));
				if (texture2D == null)
				{
					global::CP.LogUtility.LogError("textureを読み込めていない");
					return;
				}
				global::UnityEngine.Transform transform = thumbnailImage.transform;
				global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
				global::UnityEngine.Transform transform2 = thumbnailImage.transform;
				global::UnityEngine.Rect rect = rectTransform.rect;
				global::UnityEngine.Rect rect2 = rectTransform.rect;
				int width = texture2D.width;
				int height = texture2D.height;
				global::UnityEngine.Vector2 holdedAspectScaleSize = UIUtility.GetHoldedAspectScaleSize(new global::UnityEngine.Vector2
				{
					x = rect.width,
					y = rect2.height
				}, new global::UnityEngine.Vector2
				{
					x = width,
					y = height
				});
				transform2.localScale = new global::UnityEngine.Vector3
				{
					x = holdedAspectScaleSize.x,
					y = holdedAspectScaleSize.y
				};
			}
			global::CP.SystemUtility.SafeCallback(onLoadSuccessEvent, element);
		}

		public void SetQuantity(int num)
		{
			ItemQuantity = num;
			innerText.text = $"×{num}";
		}

		public void SetQuantityWithColor(int quantity, global::UnityEngine.Color numberColor)
		{
			ItemQuantity = quantity;
			string arg = UnityEngine.ColorUtility.ToHtmlStringRGB(numberColor);
			innerText.text = $"×<color=#{arg}>{quantity}</color>";
		}

		public void SetLabelType(LabelType labelType)
		{
			if (!(labelImage == null))
			{
				global::UnityEngine.GameObject gameObject;
				bool active;
				switch (labelType)
				{
				case LabelType.Limited:
					labelImage.SpriteName = "label_mark_limited_S_pk";
					gameObject = labelImage.gameObject;
					active = true;
					break;
				default:
					gameObject = labelImage.gameObject;
					active = false;
					break;
				case LabelType.Fes:
					labelImage.SpriteName = "label_mark_fesLimited_S_pk";
					gameObject = labelImage.gameObject;
					active = true;
					break;
				}
				gameObject.SetActive(active);
			}
		}

		public void SetNativeSize()
		{
			thumbnailImage.SetNativeSize();
		}

		public void Unload()
		{
			textureLoader.Unload();
		}

		public void ClearTexture()
		{
			textureLoader.ClearTexture();
		}

		public void Stretch()
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null && transform is global::UnityEngine.RectTransform)
			{
				(transform as global::UnityEngine.RectTransform).Stretch();
			}
		}

		public void ResetLoadingObject()
		{
			textureLoader.ResetLoadingObject();
		}

		public void SetDisableCover(bool value)
		{
			if (!(disableCover == null))
			{
				disableCover.SetActive(value);
			}
		}
	}
}
