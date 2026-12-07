using System;
using System.Threading;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UIPartsPhotoAlbumThumbnail : global::UnityEngine.MonoBehaviour
	{
		private enum AnimationType
		{
			Normal = 1,
			Up,
			Down
		}

		public sealed class ViewData
		{
			public readonly int PhotoSeq;

			public readonly string PhotoThumbnailImagePath;

			public readonly string FrameAssetBundleName;

			public readonly string FrameAssetBundleFileName;

			private readonly global::System.Action<int> _onSelected;

			public bool InSetting { get; private set; }

			public bool IsSelected { get; private set; }

			public ViewData(int photoSeq, string photoThumbnailImagePath, string frameAssetBundleName, string frameAssetBundleFileName, global::System.Action<int> onSelected)
			{
				PhotoSeq = photoSeq;
				PhotoThumbnailImagePath = photoThumbnailImagePath;
				FrameAssetBundleName = frameAssetBundleName;
				FrameAssetBundleFileName = frameAssetBundleFileName;
				_onSelected = onSelected;
			}

			public void InvokeOnSelected()
			{
				_onSelected?.Invoke(PhotoSeq);
			}

			public void SetSetting(bool inSetting)
			{
				InSetting = inSetting;
			}

			public void SetSelected(bool isSelected)
			{
				IsSelected = isSelected;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _frameLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _rootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		private AnimationType _animationType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _settingCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _selectedCanvasGroup;

		private ViewData _viewData;

		private global::UnityEngine.Texture2D _photoTexture;

		private global::System.Threading.CancellationTokenSource _cancellationSource;

		public void Setup(ViewData viewData)
		{
			_viewData = viewData;
			ReleasePhotoTextureIfNeeded();
			SetupPhotoAsync(viewData.PhotoThumbnailImagePath).Forget();
			SetupFrame(viewData.FrameAssetBundleName, viewData.FrameAssetBundleFileName);
			SetupSelectedButton();
			RefreshSetting();
			RefreshSelected();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupPhotoAsync(string photoThumbnailImagePath)
		{
			_photoRawImage.texture = null;
			_photoRawImage.enabled = false;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationSource);
			try
			{
				
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 8 : 7) != 7)
				{
					global::CP.LogUtility.LogException(ex);
				}
				return;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationSource);
			if (_photoTexture == null)
			{
				global::CP.LogUtility.LogError("photoTexture is null.");
				return;
			}
			_photoRawImage.texture = _photoTexture;
			_photoRawImage.enabled = true;
		}

		private void SetupFrame(string frameAssetBundleName, string frameAssetBundleFileName)
		{
			object[] args;
			string formatMessage;
			if (frameAssetBundleName.IsNullOrEmpty())
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "frameAssetBundleName is null or empty.";
			}
			else
			{
				if (!frameAssetBundleFileName.IsNullOrEmpty())
				{
					_frameLoader.Load(frameAssetBundleName, frameAssetBundleFileName);
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "frameAssetBundleFileName is null or empty.";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private void SetupSelectedButton()
		{
			_selectedButton.RemoveAllAndAddListener(OnSelected);
		}

		private void OnSelected()
		{
			_viewData?.InvokeOnSelected();
		}

		public async global::Cysharp.Threading.Tasks.UniTask SkipAddAnimationAsync(global::System.Threading.CancellationToken ct)
		{
			_animator.enabled = true;
			_animator.Skip(_animationType.ToString());
			await global::Cysharp.Threading.Tasks.UniTask.Yield(ct).SuppressCancellationThrow();
			_animator.enabled = false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAddAnimation(global::System.Threading.CancellationToken ct)
		{
			_animator.enabled = true;
			await _animator.PlayFromStartAsync(_animationType.ToString(), -1, ct).SuppressCancellationThrow();
			_animator.enabled = false;
		}

		public void RefreshSetting()
		{
			ViewData viewData = _viewData;
			_settingCanvasGroup.alpha = global::System.BitConverter.Int32BitsToSingle((viewData != null) ? (viewData.InSetting ? 1065353216 : 0) : 0);
		}

		public void RefreshSelected()
		{
			global::UnityEngine.CanvasGroup selectedCanvasGroup = _selectedCanvasGroup;
			ViewData viewData = _viewData;
			selectedCanvasGroup.alpha = global::System.BitConverter.Int32BitsToSingle((viewData != null) ? (viewData.IsSelected ? 1065353216 : 0) : 0);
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

		private void ReleasePhotoTextureIfNeeded()
		{
			if (_photoTexture != null)
			{
				UnityEngine.Object.Destroy(_photoTexture);
			}
		}

		private void OnDestroy()
		{
			ReleasePhotoTextureIfNeeded();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationSource);
		}
	}
}
