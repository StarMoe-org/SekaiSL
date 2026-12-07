using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomButton))]
	public class UIPartsFilterButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage offImage;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage onImage;

		private global::System.Action onClick;

		private bool filter;

		public bool Filter
		{
			get
			{
				return filter;
			}
			set
			{
				filter = value;
				UpdateImage();
			}
		}

		public void Initialize(global::System.Action onClick)
		{
			SetCallback(onClick);
		}

		public void Setup(bool filter, global::System.Action onClick = null)
		{
			this.filter = filter;
			try
			{
				UpdateImage();
				SetCallback(onClick);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SetCallback(global::System.Action onClick)
		{
			this.onClick = onClick;
			try
			{
				GetComponent<global::Sekai.UI.CustomButton>()?.RemoveAllAndAddListener(OnClick);
				_button?.RemoveAllAndAddListener(OnClick);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SetDisplayEnableFilter(bool enabled)
		{
			filter = enabled;
			UpdateImage();
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void EnableClick()
		{
			_button.interactable = true;
		}

		public void DisableClick()
		{
			_button.interactable = false;
		}

		public void SetEnabled(bool enabled)
		{
			if (!(_button == null))
			{
				_button.enabled = enabled;
				_button.interactable = enabled;
			}
		}

		public void Dispose()
		{
			_button.RemoveAllListeners();
		}

		private void OnClick()
		{
			onClick();
		}

		private void UpdateImage()
		{
			global::Sekai.UI.CustomImage customImage = onImage;
			bool flag = filter;
			customImage.enabled = flag;
			offImage.enabled = !flag;
		}
	}
}
