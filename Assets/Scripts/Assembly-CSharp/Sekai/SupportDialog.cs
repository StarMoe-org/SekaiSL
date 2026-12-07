using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SupportDialog : Common1ButtonDialog
	{
		private const string PATH = "contact/index.html?contact_type={0}";

		private const string PATH_PLAYER_ID = "&player_id={0}";

		private const string PATH_PLAYER_NAME = "&player_name={0}";

		private const string PATH_APP_VIRSION = "&app_version={0}";

		private const string PATH_OS_VIRSION = "&os_version={0}";

		private const string PATH_DEVICE_NAME = "&device_name={0}";

		private const string FAQ_URL = "faq/index.html";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton faqButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton currentBugButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton chatSupportButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton gameProgressButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton paidItemButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton dataInheritButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton requestButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton letterButton;

		private global::System.Action onFinishLaunchMailer;

		public void Setup(bool isFromTitle, global::System.Action onFinishLauncherMailer)
		{
			faqButton.RemoveAllAndAddListener(OnClickFAQ);
			currentBugButton.RemoveAllAndAddListener(OnClickCurrentBug);
			chatSupportButton.RemoveAllAndAddListener(OnClickChatSupport);
			gameProgressButton.RemoveAllAndAddListener(() =>
			{
				OnClickContact(SupportContactForm.Type.GameSystem, isFromTitle);
			});
			paidItemButton.RemoveAllAndAddListener(() =>
			{
				OnClickContact(SupportContactForm.Type.PaidItem, isFromTitle);
			});
			dataInheritButton.RemoveAllAndAddListener(() =>
			{
				OnClickContact(SupportContactForm.Type.Inherit, isFromTitle);
			});
			requestButton.RemoveAllAndAddListener(() =>
			{
				OnClickContact(SupportContactForm.Type.Opinion, isFromTitle);
			});
			letterButton.RemoveAllAndAddListener(() =>
			{
				OnClickContact(SupportContactForm.Type.Message, isFromTitle);
			});
			onFinishLaunchMailer = onFinishLauncherMailer;
		}

		private void OnClickFAQ()
		{
			global::UnityEngine.Application.OpenURL(EnvironmentConfig.SekaiWebDomain + "faq/index.html");
		}

		private async void OnClickCurrentBug()
		{
			
			
		}

		private void OnClickChatSupport()
		{
			global::UnityEngine.Application.OpenURL("https://pjsekai.sega.jp/chatsupport/index.html");
		}

		private void OnClickContact(SupportContactForm.Type contactType, bool isFromTitle)
		{
			Close();
			ScreenManager.Instance.BootArgObject = contactType;
			ScreenManager instance = ScreenManager.Instance;
			if (isFromTitle)
			{
				instance.AddScreen(MenuScreenType.SupportContactTitle);
				
			}
			else
			{
				instance.PushUIScreen(MenuScreenType.SupportContact);
			}
		}
	}
}
