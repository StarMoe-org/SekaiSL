using System;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class PlayerFrameCombination6PartsView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _frameBaseImage;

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

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsTopLeftImage_2;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsTopRightImage_2;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsBottomLeftImage_2;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _framePartsBottomRightImage_2;

		private PlayerFrameCombinationLoader _combinationLoader;

		private global::Sekai.UI.CustomImage[] _partImages;

		private global::Sekai.UI.CustomImage[] _allImages;

		public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type)
		{
			PlayerFrameUtility.ClearImages(GetAllImages());
			PlayerFrameCombinationLoader combinationLoader = _combinationLoader;
			if (combinationLoader == null)
			{
				_combinationLoader = new PlayerFrameCombinationLoader();
				combinationLoader = _combinationLoader;
			}
			combinationLoader.Load(model, type, (PlayerFramePartPosition partPosition, AssetBundleLoader partLoader) =>
			{
				LoadPartSprites(partPosition, partLoader, type);
			});
			PlayerFrameUtility.RefreshImagesVisibility(GetAllImages());
			global::Sekai.UI.CustomImage[] partImages = GetPartImages();
			if (partImages.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::Sekai.UI.CustomImage customImage = partImages[(nint)num];
				if (!(customImage == null) && !(customImage.sprite == null))
				{
					customImage.SetNativeSize();
				}
				if (num + 1L >= partImages.Length)
				{
					break;
				}
				num++;
			}
		}

		private void LoadPartSprites(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader, PlayerFrameModel.PlayerFrameCellType type)
		{
			if (type != PlayerFrameModel.PlayerFrameCellType.horizontal)
			{
				LoadPartSpritesVertical(partPosition, partLoader);
			}
			else
			{
				LoadPartSpritesHorizontal(partPosition, partLoader);
			}
		}

		private void LoadPartSpritesVertical(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader)
		{
			if ((uint)partPosition <= 5u)
			{
				global::Sekai.UI.CustomImage customImage;
				global::UnityEngine.Sprite sprite;
				switch (partPosition)
				{
				case PlayerFramePartPosition.part6:
					_framePartsBottomLeftImage.sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts6_left");
					customImage = _framePartsBottomRightImage;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts6_right");
					break;
				case PlayerFramePartPosition.part5:
					customImage = _framePartsBottomRightImage_2;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts5_right");
					break;
				case PlayerFramePartPosition.part4:
					customImage = _framePartsBottomLeftImage_2;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts4_left");
					break;
				case PlayerFramePartPosition.part3:
					customImage = _framePartsTopRightImage_2;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts3_right");
					break;
				case PlayerFramePartPosition.part2:
					customImage = _framePartsTopLeftImage_2;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts2_left");
					break;
				default:
					_frameBaseImage.sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_base");
					_frameBaseImage.type = global::UnityEngine.UI.Image.Type.Sliced;
					_framePartsTopLeftImage.sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts1_left");
					_framePartsTopRightImage.sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts1_right");
					customImage = _framePartsTopCenterImage;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts1_center");
					break;
				}
				customImage.sprite = sprite;
			}
		}

		private void LoadPartSpritesHorizontal(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader)
		{
			if ((uint)partPosition <= 5u)
			{
				global::Sekai.UI.CustomImage customImage;
				global::UnityEngine.Sprite sprite;
				switch (partPosition)
				{
				case PlayerFramePartPosition.part6:
					_framePartsTopRightImage.sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts6_top");
					customImage = _framePartsBottomRightImage;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts6_bottom");
					break;
				case PlayerFramePartPosition.part5:
					customImage = _framePartsBottomRightImage_2;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts5_bottom");
					break;
				case PlayerFramePartPosition.part4:
					customImage = _framePartsTopRightImage_2;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts4_top");
					break;
				case PlayerFramePartPosition.part3:
					customImage = _framePartsBottomLeftImage_2;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts3_bottom");
					break;
				case PlayerFramePartPosition.part2:
					customImage = _framePartsTopLeftImage_2;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts2_top");
					break;
				default:
					_frameBaseImage.sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_base");
					_frameBaseImage.type = global::UnityEngine.UI.Image.Type.Sliced;
					_framePartsTopLeftImage.sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts1_top");
					_framePartsBottomLeftImage.sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts1_bottom");
					customImage = _framePartsTopCenterImage;
					sprite = partLoader.LoadResource<global::UnityEngine.Sprite>("frame_parts1_center");
					break;
				}
				customImage.sprite = sprite;
			}
		}

		private global::Sekai.UI.CustomImage[] GetPartImages()
		{
			global::Sekai.UI.CustomImage[] array = _partImages;
			if (array != null)
			{
				return array;
			}
			array = new global::Sekai.UI.CustomImage[9];
			global::Sekai.UI.CustomImage framePartsTopLeftImage = _framePartsTopLeftImage;
			if (framePartsTopLeftImage is null || framePartsTopLeftImage is global::Sekai.UI.CustomImage)
			{
				array[0] = framePartsTopLeftImage;
				global::Sekai.UI.CustomImage framePartsTopRightImage = _framePartsTopRightImage;
				if (framePartsTopRightImage is null || framePartsTopRightImage is global::Sekai.UI.CustomImage)
				{
					array[1] = framePartsTopRightImage;
					global::Sekai.UI.CustomImage framePartsTopCenterImage = _framePartsTopCenterImage;
					if (framePartsTopCenterImage is null || framePartsTopCenterImage is global::Sekai.UI.CustomImage)
					{
						array[2] = framePartsTopCenterImage;
						global::Sekai.UI.CustomImage framePartsBottomLeftImage = _framePartsBottomLeftImage;
						if (framePartsBottomLeftImage is null || framePartsBottomLeftImage is global::Sekai.UI.CustomImage)
						{
							array[3] = framePartsBottomLeftImage;
							global::Sekai.UI.CustomImage framePartsBottomRightImage = _framePartsBottomRightImage;
							if (framePartsBottomRightImage is null || framePartsBottomRightImage is global::Sekai.UI.CustomImage)
							{
								array[4] = framePartsBottomRightImage;
								global::Sekai.UI.CustomImage framePartsTopLeftImage_ = _framePartsTopLeftImage_2;
								if (framePartsTopLeftImage_ is null || framePartsTopLeftImage_ is global::Sekai.UI.CustomImage)
								{
									array[5] = framePartsTopLeftImage_;
									global::Sekai.UI.CustomImage framePartsTopRightImage_ = _framePartsTopRightImage_2;
									if (framePartsTopRightImage_ is null || framePartsTopRightImage_ is global::Sekai.UI.CustomImage)
									{
										array[6] = framePartsTopRightImage_;
										global::Sekai.UI.CustomImage framePartsBottomLeftImage_ = _framePartsBottomLeftImage_2;
										if (framePartsBottomLeftImage_ is null || framePartsBottomLeftImage_ is global::Sekai.UI.CustomImage)
										{
											array[7] = framePartsBottomLeftImage_;
											global::Sekai.UI.CustomImage framePartsBottomRightImage_ = _framePartsBottomRightImage_2;
											if (framePartsBottomRightImage_ is not null)
											{
												if (!(framePartsBottomRightImage_ is global::Sekai.UI.CustomImage))
												{
													throw new global::System.ArrayTypeMismatchException();
												}
												array[8] = framePartsBottomRightImage_;
												_partImages = array;
											}
											else
											{
												array[8] = framePartsBottomRightImage_;
												_partImages = array;
											}
											return array;
										}
									}
								}
							}
						}
					}
				}
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		internal global::Sekai.UI.CustomImage[] GetAllImages()
		{
			global::Sekai.UI.CustomImage[] allImages = _allImages;
			if (allImages == null)
			{
				global::Sekai.UI.CustomImage[] partImages = GetPartImages();
				_allImages = new global::Sekai.UI.CustomImage[partImages.Length + 1];
				global::Sekai.UI.CustomImage[] allImages2 = _allImages;
				if (allImages2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.UI.CustomImage frameBaseImage = _frameBaseImage;
				if (frameBaseImage is not null)
				{
					object obj = frameBaseImage;
					if (((!allImages2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				allImages2[0] = frameBaseImage;
				partImages.CopyTo(_allImages, 1);
				allImages = _allImages;
			}
			return allImages;
		}

		public void ClearSprites()
		{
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
			_combinationLoader?.Dispose();
			PlayerFrameUtility.ClearImages(GetAllImages());
		}

		private void OnDestroy()
		{
			Dispose();
		}
	}
}
