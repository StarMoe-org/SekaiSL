using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UIPartsPhotoFrameThumbnail : global::UnityEngine.MonoBehaviour
	{
		public sealed class ViewData
		{
			public readonly int Id;

			public readonly string FrameAssetBundleName;

			public readonly string FrameFileName;

			public readonly int Quantity;

			private readonly global::System.Action<int> OnSelected;

			public bool IsSelected { get; private set; }

			public ViewData(int id, string frameAssetBundleName, string frameFileName, int quantity, bool isSelected, global::System.Action<int> onSelected)
			{
				Id = id;
				FrameAssetBundleName = frameAssetBundleName;
				FrameFileName = frameFileName;
				OnSelected = onSelected;
				Quantity = quantity;
				IsSelected = isSelected;
			}

			public void SetSelected(bool isSelected)
			{
				IsSelected = isSelected;
			}

			public void InvokeOnSelected()
			{
				OnSelected?.Invoke(Id);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _frameLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _quantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		public void Setup(ViewData viewData)
		{
			if (viewData != null)
			{
				_frameLoader.Load(viewData.FrameAssetBundleName, viewData.FrameFileName);
				SetupQuantity(viewData.Quantity);
				_selectedImage.enabled = viewData.IsSelected;
				_selectedButton.RemoveAllAndAddListener(viewData.InvokeOnSelected);
				return;
			}
			throw new global::System.ArgumentNullException("viewData is null.");
		}

		private void SetupQuantity(int quantity)
		{
			string format = WordingManager.GetFormat("FORMAT_MYSEKAI_PHOTO_FILM_QUANTITY", quantity);
			_quantityText.SetText(format);
		}
	}
}
