using System;
using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UIPartsPhotoEffectThumbnail : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public readonly int PhotoEffectId;

			public readonly global::System.Action<int> OnSelected;

			public bool IsSelected { get; private set; }

			public ViewData(int photoEffectId, bool isSelected, global::System.Action<int> onSelected)
			{
				OnSelected = onSelected;
				PhotoEffectId = photoEffectId;
				IsSelected = isSelected;
			}

			public void UpdateSelected(bool isSelected)
			{
				IsSelected = isSelected;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		private ViewData _viewData;

		public void Setup(ViewData viewData)
		{
			_viewData = viewData;
			SetupThumbnail();
			SetupSelected();
			SetupSelectedButton();
		}

		private void SetupThumbnail()
		{
			global::Sekai.ApiData.MasterMysekaiPhotoEffect masterMysekaiPhotoEffect = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiPhotoEffect(_viewData.PhotoEffectId);
			if (masterMysekaiPhotoEffect != null)
			{
				string mysekaiPhotoEffectThumbnailName = AssetBundleNames.GetMysekaiPhotoEffectThumbnailName(masterMysekaiPhotoEffect.assetbundleName);
				if (!mysekaiPhotoEffectThumbnailName.IsNullOrEmpty())
				{
					_thumbnailLoader.Load(mysekaiPhotoEffectThumbnailName, masterMysekaiPhotoEffect.assetbundleName);
				}
			}
		}

		private void SetupSelected()
		{
			ViewData viewData = _viewData;
			_selectedImage.enabled = viewData.IsSelected;
		}

		private void SetupSelectedButton()
		{
			_selectedButton.RemoveAllAndAddListener(OnSelected);
		}

		private void OnSelected()
		{
			ViewData viewData = _viewData;
			viewData.OnSelected?.Invoke(viewData.PhotoEffectId);
		}
	}
}
