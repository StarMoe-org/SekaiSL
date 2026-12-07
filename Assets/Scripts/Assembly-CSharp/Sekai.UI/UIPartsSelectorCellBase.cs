using System;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class UIPartsSelectorCellBase<TViewData> : global::UnityEngine.MonoBehaviour where TViewData : UIPartsSelectorCellBase<TViewData>.ViewDataBase
	{
		public abstract class ViewDataBase
		{
			public int Number;

			public string Title;

			public bool IsSelected;

			public bool ShowsLine;

			public bool ShowsBadge;

			public bool ShowsSelectBanner;

			public string SelectBannerName;

			public bool ShowsBannerCover;

			public bool IsEnabled = true;

			public int Index { get; }

			public ViewDataBase(int index)
			{
				Index = index;
			}
		}

		[global::UnityEngine.SerializeField]
		protected CustomTextMesh numberText;

		[global::UnityEngine.SerializeField]
		protected CustomButton button;

		[global::UnityEngine.SerializeField]
		protected GraphicButtonTapEffect _tapEffect;

		[global::UnityEngine.SerializeField]
		protected CustomImage _icon;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject selectedObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lineObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject badgeObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Canvas bannerCanvas;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject selectBannerObj;

		[global::UnityEngine.SerializeField]
		protected CustomTextMesh selectBannerText;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject selectBannerCover;

		protected int viewNumber;

		protected TViewData _viewData;

		protected global::System.Action<bool> onSetSelected;

		public CustomTextMesh NumberText => numberText;

		public bool IsSelected => selectedObj.activeSelf;

		public void SetCallback(global::System.Action<int> onClick)
		{
			button.RemoveAllAndAddListener(() =>
			{
				onClick?.Invoke(viewNumber);
			});
		}

		public virtual void Setup(TViewData viewData)
		{
			_viewData = viewData;
			viewNumber = viewData.Number;
			SetTitle();
			SetSelected(viewData.IsSelected);
			ShowsLine(viewData.ShowsLine);
			badgeObj.SetActive(viewData.ShowsBadge);
			button.enabled = viewData.IsEnabled;
			ShowsSelectBanner(viewData.ShowsSelectBanner, viewData.ShowsBannerCover, viewData.SelectBannerName);
		}

		public void SetView(int viewNumber)
		{
			this.viewNumber = viewNumber;
			SetTitle();
		}

		public virtual void SetSelected(bool isSelected)
		{
			selectedObj.SetActive(isSelected);
			global::UnityEngine.Color textColor = GetTextColor(isSelected);
			_tapEffect.SetDefaultColor(textColor);
			if (isSelected)
			{
				_tapEffect.OnReleased();
			}
			else
			{
				numberText.color = textColor;
			}
			SetIconSelected(isSelected);
			onSetSelected?.Invoke(isSelected);
		}

		private void SetIconSelected(bool isSelected)
		{
			if (!(_icon == null) && _icon.gameObject.activeSelf)
			{
				_icon.color = GetIconColor(isSelected);
			}
		}

		public void ShowsLine(bool shows)
		{
			if (lineObj != null)
			{
				lineObj.SetActive(shows);
			}
		}

		public TViewData GetViewData()
		{
			return _viewData;
		}

		protected abstract global::UnityEngine.Color GetTextColor(bool isSelected);

		protected virtual global::UnityEngine.Color GetIconColor(bool isSelected)
		{
			return new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
		}

		protected virtual void SetTitle()
		{
			if (!numberText.UseWordingKey)
			{
				string value = ((!string.IsNullOrEmpty(_viewData?.Title)) ? _viewData.Title : viewNumber.ToString("00"));
				numberText.SetText(value);
			}
		}

		public void SetText(string text)
		{
			numberText.SetText(text);
		}

		private void ShowsBadge(bool shows)
		{
			badgeObj.SetActive(shows);
		}

		public void SetEnabled(bool isEnabled)
		{
			button.enabled = isEnabled;
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}

		private void ShowsSelectBanner(bool bannerShows, bool coverShows, string bannerName = "")
		{
			global::UnityEngine.Canvas componentInParent = this.gameObject.GetComponentInParent<global::UnityEngine.Canvas>();
			if (componentInParent != null && bannerCanvas != null)
			{
				bannerCanvas.overrideSorting = true;
				bannerCanvas.sortingLayerName = componentInParent.sortingLayerName;
				bannerCanvas.sortingOrder = componentInParent.sortingOrder + 1;
			}
			bool flag = string.IsNullOrEmpty(bannerName);
			global::UnityEngine.GameObject gameObject = selectBannerObj;
			if (gameObject is null)
			{
				throw new global::System.NullReferenceException();
			}
			gameObject.SetActive(!flag && bannerShows);
			global::UnityEngine.GameObject gameObject2 = selectBannerCover;
			if (gameObject2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			gameObject2.SetActive(!flag && bannerShows && coverShows);
			if (!flag)
			{
				selectBannerText.SetText(bannerName);
			}
		}
	}
}
