using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class StoreAccountSigninButtonView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _storeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _storeButtonTextImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _storeUnlinkButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _storeButtonUnlinkText;

		public void Setup(StoreAccountLinkagePlatformType platformType, bool shouldShowSigninButton, global::System.Action onClickLink, global::System.Action onClickUnlink)
		{
			_storeButton.RemoveAllAndAddListener(onClickLink);
			_storeUnlinkButton.RemoveAllAndAddListener(onClickUnlink);
			SetupLinkButtonImage(platformType);
			SetupUnlinkButtonText(platformType);
			UpdateButtonDisplay(shouldShowSigninButton);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void SetPosition(global::UnityEngine.Vector2 position)
		{
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position.y
			};
		}

		public void UpdateButtonDisplay(bool shouldShowSigninButton)
		{
			_storeButton.SetActive(shouldShowSigninButton);
			_storeUnlinkButton.SetActive(!shouldShowSigninButton);
		}

		private void SetupLinkButtonImage(StoreAccountLinkagePlatformType accountLinkagePlatform)
		{
			_storeButtonTextImage.SpriteName = ((accountLinkagePlatform != StoreAccountLinkagePlatformType.APPLE) ? "btn_signin_google" : "btn_signin_apple");
		}

		private void SetupUnlinkButtonText(StoreAccountLinkagePlatformType accountLinkagePlatform)
		{
			_storeButtonUnlinkText.SetText(WordingManager.Get((accountLinkagePlatform != StoreAccountLinkagePlatformType.APPLE) ? "WORD_UNLINK_GOOGLE_ACCOUNT_BUTTON" : "WORD_UNLINK_APPLE_ACCOUNT_BUTTON"));
		}
	}
}
