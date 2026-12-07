using System;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class PlayerFrameSinglePartsView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _frameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsTopLeftImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsTopRightImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsTopCenterImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsBottomLeftImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsBottomRightImage;

		private AssetBundleLoader _assetBundleLoader;

		private global::Sekai.UI.CustomImage[] _allImages;

		public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type)
		{
			string assetBundleName = model.GetAssetBundleName(type);
			AssetBundleLoader assetBundleLoader = _assetBundleLoader;
			global::Sekai.UI.CustomImage frameImage;
			global::UnityEngine.Sprite sprite;
			if (assetBundleLoader != null)
			{
				if (assetBundleLoader.BundleName != assetBundleName)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_assetBundleLoader);
					_assetBundleLoader = null;
				}
				AssetBundleLoader assetBundleLoader2 = _assetBundleLoader;
				if (assetBundleLoader2 != null)
				{
					frameImage = _frameImage;
					sprite = assetBundleLoader2.LoadResource<global::UnityEngine.Sprite>("frame_base");
					goto IL_013d;
				}
			}
			_assetBundleLoader = LoadFrameAssetBundle(assetBundleName);
			AssetBundleLoader assetBundleLoader3 = _assetBundleLoader;
			if (assetBundleLoader3 != null)
			{
				frameImage = _frameImage;
				sprite = assetBundleLoader3.LoadResource<global::UnityEngine.Sprite>("frame_base");
			}
			else
			{
				ClearSprites();
				return;
			}
			IL_013d:
			frameImage.sprite = sprite;
			_frameImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			AssetBundleLoader assetBundleLoader4 = _assetBundleLoader;
			_framePartsTopLeftImage.sprite = assetBundleLoader4.LoadResource<global::UnityEngine.Sprite>("frame_lefttop");
			AssetBundleLoader assetBundleLoader5 = _assetBundleLoader;
			_framePartsTopRightImage.sprite = assetBundleLoader5.LoadResource<global::UnityEngine.Sprite>("frame_righttop");
			AssetBundleLoader assetBundleLoader6 = _assetBundleLoader;
			_framePartsTopCenterImage.sprite = assetBundleLoader6.LoadResource<global::UnityEngine.Sprite>("frame_centertop");
			AssetBundleLoader assetBundleLoader7 = _assetBundleLoader;
			_framePartsBottomLeftImage.sprite = assetBundleLoader7.LoadResource<global::UnityEngine.Sprite>("frame_leftbottom");
			AssetBundleLoader assetBundleLoader8 = _assetBundleLoader;
			_framePartsBottomRightImage.sprite = assetBundleLoader8.LoadResource<global::UnityEngine.Sprite>("frame_rightbottom");
			PlayerFrameUtility.RefreshImagesVisibility(GetAllImages());
			_framePartsTopLeftImage.SetNativeSize();
			_framePartsTopRightImage.SetNativeSize();
			_framePartsTopCenterImage.SetNativeSize();
			_framePartsBottomLeftImage.SetNativeSize();
			_framePartsBottomRightImage.SetNativeSize();
		}

		private static AssetBundleLoader LoadFrameAssetBundle(string assetBundleName)
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
			while (true)
			{
				if (assetBundleLoader != null)
				{
					if (assetBundleLoader.AssetBundleLoadState != AssetLoader.LoadState.Done)
					{
						assetBundleLoader = null;
						continue;
					}
					break;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
				assetBundleLoader = null;
				break;
			}
			return assetBundleLoader;
		}

		private global::Sekai.UI.CustomImage[] GetAllImages()
		{
			global::Sekai.UI.CustomImage[] array = _allImages;
			if (array == null)
			{
				array = new global::Sekai.UI.CustomImage[6];
				global::Sekai.UI.CustomImage frameImage = _frameImage;
				if (frameImage is not null && !(frameImage is global::Sekai.UI.CustomImage))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = frameImage;
				global::Sekai.UI.CustomImage framePartsTopLeftImage = _framePartsTopLeftImage;
				if (framePartsTopLeftImage is not null && !(framePartsTopLeftImage is global::Sekai.UI.CustomImage))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[1] = framePartsTopLeftImage;
				global::Sekai.UI.CustomImage framePartsTopRightImage = _framePartsTopRightImage;
				if (framePartsTopRightImage is not null && !(framePartsTopRightImage is global::Sekai.UI.CustomImage))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[2] = framePartsTopRightImage;
				global::Sekai.UI.CustomImage framePartsTopCenterImage = _framePartsTopCenterImage;
				if (framePartsTopCenterImage is not null && !(framePartsTopCenterImage is global::Sekai.UI.CustomImage))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[3] = framePartsTopCenterImage;
				global::Sekai.UI.CustomImage framePartsBottomLeftImage = _framePartsBottomLeftImage;
				if (framePartsBottomLeftImage is not null && !(framePartsBottomLeftImage is global::Sekai.UI.CustomImage))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[4] = framePartsBottomLeftImage;
				global::Sekai.UI.CustomImage framePartsBottomRightImage = _framePartsBottomRightImage;
				if (framePartsBottomRightImage is not null)
				{
					if (!(framePartsBottomRightImage is global::Sekai.UI.CustomImage))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[5] = framePartsBottomRightImage;
					_allImages = array;
				}
				else
				{
					array[5] = framePartsBottomRightImage;
					_allImages = array;
				}
			}
			return array;
		}

		public void ClearSprites()
		{
			_frameImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			PlayerFrameUtility.ClearImages(GetAllImages());
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void HideTopCenterImage()
		{
			if (!(_framePartsTopCenterImage == null))
			{
				_framePartsTopCenterImage.gameObject.SetActive(value: false);
			}
		}

		public void SetTopCenterImageX(float x)
		{
			global::UnityEngine.RectTransform component = _framePartsTopCenterImage.GetComponent<global::UnityEngine.RectTransform>();
			if (!(component == null))
			{
				global::UnityEngine.Vector2 anchoredPosition = component.anchoredPosition;
				component.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x,
					y = anchoredPosition.y
				};
			}
		}

		public void Dispose()
		{
			if (_assetBundleLoader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_assetBundleLoader);
				_assetBundleLoader = null;
				ClearSprites();
			}
		}

		private void OnDestroy()
		{
			Dispose();
		}
	}
}
