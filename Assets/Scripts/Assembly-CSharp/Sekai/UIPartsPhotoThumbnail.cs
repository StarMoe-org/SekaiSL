using System;
using System.Threading;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	public sealed class UIPartsPhotoThumbnail : global::UnityEngine.MonoBehaviour
	{
		public sealed class ViewData
		{
			public readonly int PhotoSeq;

			public readonly string PhotoThumbnailImagePath;

			public readonly string FrameAssetBundleName;

			public readonly string FrameAssetBundleFileName;

			public bool InSetting { get; private set; }

			public ViewData(int photoSeq, string photoThumbnailImagePath, string frameAssetBundleName, string frameAssetBundleFileName)
			{
				PhotoSeq = photoSeq;
				PhotoThumbnailImagePath = photoThumbnailImagePath;
				FrameAssetBundleName = frameAssetBundleName;
				FrameAssetBundleFileName = frameAssetBundleFileName;
			}
		}

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("button")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _frameLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _rootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _settingCanvasGroup;

		private ViewData _viewData;

		private global::UnityEngine.Texture2D _photoTexture;

		private global::System.Threading.CancellationTokenSource _loadPhotoCts;

		private global::System.Threading.CancellationTokenSource _loadFrameCts;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(ViewData viewData, global::System.Action<global::Sekai.UIPartsPhotoThumbnail.ViewData> onClick = null)
		{
			try
			{
				_viewData = viewData;
				_button.RemoveAllAndAddListener(() =>
				{
					onClick?.Invoke(_viewData);
				});
				ReleasePhotoTextureIfNeeded();
				global::Cysharp.Threading.Tasks.UniTask uniTask = SetupFrameAsync(viewData.FrameAssetBundleName, viewData.FrameAssetBundleFileName);
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = SetupPhotoAsync(viewData.PhotoThumbnailImagePath);
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ReloadPhotoAsync()
		{
			if (_viewData != null)
			{
				ReleasePhotoTextureIfNeeded();
				await SetupPhotoAsync(_viewData.PhotoThumbnailImagePath);
			}
			else
			{
				global::CP.LogUtility.LogError("表示データが存在しません");
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupPhotoAsync(string photoThumbnailImagePath)
		{
			_photoRawImage.texture = null;
			_photoRawImage.enabled = false;
			try
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _loadPhotoCts);
				global::UnityEngine.Rect rect = _photoRawImage.rectTransform.rect;
				global::UnityEngine.Rect rect2 = _photoRawImage.rectTransform.rect;
				global::System.Threading.CancellationTokenSource loadPhotoCts = _loadPhotoCts;
				global::System.Threading.CancellationToken token = loadPhotoCts.Token;
				int width;
				if (rect.width == float.PositiveInfinity)
				{
					width = int.MinValue;
				}
				else
				{
					float width2 = rect.width;
					width = ((width2 == width2) ? ((!(width2 < 2.1474836E+09f)) ? int.MaxValue : ((width2 > -2.1474836E+09f) ? ((int)width2) : int.MinValue)) : 0);
				}
				int height;
				if (rect2.height == float.PositiveInfinity)
				{
					height = int.MinValue;
				}
				else
				{
					float height2 = rect2.height;
					height = ((height2 == height2) ? ((!(height2 < 2.1474836E+09f)) ? int.MaxValue : ((height2 > -2.1474836E+09f) ? ((int)height2) : int.MinValue)) : 0);
				}
				
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 8 : 7) != 7)
				{
					global::CP.LogUtility.LogException(ex);
				}
				return;
			}
			if (_photoTexture == null)
			{
				global::CP.LogUtility.LogError("photoTexture is null.");
				return;
			}
			_photoRawImage.texture = _photoTexture;
			_photoRawImage.enabled = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupFrameAsync(string frameAssetBundleName, string frameAssetBundleFileName)
		{
			if (frameAssetBundleName.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError("frameAssetBundleName is null or empty.");
				return;
			}
			if (frameAssetBundleFileName.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError("frameAssetBundleFileName is null or empty.");
				return;
			}
			try
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _loadFrameCts);
				global::System.Threading.CancellationTokenSource loadFrameCts = _loadFrameCts;
				await _frameLoader.LoadAsync(frameAssetBundleName, frameAssetBundleFileName, null, loadFrameCts.Token);
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 10 : 9) != 9)
				{
					global::CP.LogUtility.LogException(ex);
				}
			}
			finally
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _loadFrameCts);
			}
		}

		public void SetSeName(string seName)
		{
			_button.ChangeOtherSE(seName);
		}

		public void RefreshSetting()
		{
			global::UnityEngine.CanvasGroup settingCanvasGroup = _settingCanvasGroup;
			ViewData viewData = _viewData;
			settingCanvasGroup.alpha = global::System.BitConverter.Int32BitsToSingle((viewData != null) ? (viewData.InSetting ? 1065353216 : 0) : 0);
		}

		public void Show()
		{
			_rootCanvasGroup.alpha = 1f;
			_rootCanvasGroup.interactable = true;
			_rootCanvasGroup.blocksRaycasts = true;
		}

		public void Hide()
		{
			_rootCanvasGroup.alpha = 0f;
			_rootCanvasGroup.interactable = false;
			_rootCanvasGroup.blocksRaycasts = false;
		}

		public void ReleasePhotoTextureIfNeeded()
		{
			if (_photoTexture != null)
			{
				UnityEngine.Object.Destroy(_photoTexture);
				_photoTexture = null;
			}
		}

		private void OnDestroy()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _loadPhotoCts);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _loadFrameCts);
			ReleasePhotoTextureIfNeeded();
		}
	}
}
