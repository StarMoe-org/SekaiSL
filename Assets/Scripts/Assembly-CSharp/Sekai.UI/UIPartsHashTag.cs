using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public sealed class UIPartsHashTag : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ContentSizeFitter _contentSizeFitter;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup _layoutGroup;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _tagText;

		[global::UnityEngine.SerializeField]
		private CustomImage _baseImage;

		[global::UnityEngine.SerializeField]
		private CustomButton _button;

		private UIPartsHashTagViewModel _viewModel;

		public UIPartsHashTagViewModel ViewModel => _viewModel;

		public void Setup(UIPartsHashTagViewModel viewModel)
		{
			_viewModel = viewModel;
			SetupBaseImage();
			SetTagText(viewModel.TagName);
			SetupButton(viewModel);
		}

		public void SetSE(SeType seType)
		{
			_button.SE = seType;
		}

		private void SetupButton(UIPartsHashTagViewModel viewModel)
		{
			CustomButton button = _button;
			if (viewModel._onSelect != null)
			{
				button.interactable = true;
				_button.RemoveAllAndAddListener(viewModel.InvokeOnSelect);
			}
			else
			{
				button.interactable = false;
			}
		}

		private void SetupBaseImage()
		{
			UIPartsHashTagViewModel viewModel = _viewModel;
			CustomImage baseImage = _baseImage;
			bool isHighlighted = viewModel.IsHighlighted;
			global::UnityEngine.Color cOLOR_BASE_WH = global::Sekai.ColorUtility.COLOR_BASE_WH;
			global::UnityEngine.Color cOLOR_BASE_GN = global::Sekai.ColorUtility.COLOR_BASE_GN;
			baseImage.color = (isHighlighted ? cOLOR_BASE_GN : cOLOR_BASE_WH);
		}

		public void SetTagText(string text)
		{
			_tagText.SetText(text);
			_tagText.ForceMeshUpdate();
		}

		public void ApplyLayout()
		{
			_layoutGroup.CalculateLayoutInputHorizontal();
			_layoutGroup.CalculateLayoutInputVertical();
			_layoutGroup.SetLayoutHorizontal();
			_layoutGroup.SetLayoutVertical();
			_contentSizeFitter.SetLayoutHorizontal();
			_contentSizeFitter.SetLayoutVertical();
		}

		public float GetWidth()
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is null)
			{
				return 0f;
			}
			if (!(transform is global::UnityEngine.RectTransform))
			{
				return 0f;
			}
			return (transform as global::UnityEngine.RectTransform).rect.width;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
