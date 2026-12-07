using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AppRatingDialog : Common2ButtonDialog
	{
		private const string PATH = "contact/index.html?contact_type={0}";

		private const string PATH_PLAYER_ID = "&player_id={0}";

		private const string PATH_APP_VIRSION = "&app_version={0}";

		private const string PATH_OS_VIRSION = "&os_version={0}";

		private const string PATH_DEVICE_NAME = "&device_name={0}";

		private const string CONTACT_TYPE_REQUEST = "request";

		public void SetUp()
		{
			onClickCancel = OnClickNotSatisfied;
		}

		protected override void OnClickOK()
		{
			OpenRatingNativeDialog();
			Close();
		}

		private void OpenRatingNativeDialog()
		{
			string storeUrl = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("apple_store_url");
			
			
		}

		private void OpenRatingThanksDialog()
		{
			ScreenManager.Instance.Show1ButtonDialog<RatingThanksDialog>(DialogType.RatingThanksDialog, null).Setup();
		}

		private void OnClickNotSatisfied()
		{
			OpenOninionDialog();
		}

		private void OpenOninionDialog()
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.FeedbackRequestDialog, "WORD_FEEDBACK_TITLE", "MSG_FEEDBACK", "WORD_SEND", "WORD_NOT_SEND", OpenFeedbackUrl, null);
		}

		private void OpenFeedbackUrl()
		{
			string sekaiWebDomain = EnvironmentConfig.SekaiWebDomain;
			string text = $"&player_id={(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}";
			string text2 = $"&app_version={EnvironmentConfig.ClientVersion}";
			string text3 = $"&os_version={(global::UnityEngine.SystemInfo.operatingSystem)}";
			string text4 = $"&device_name={(global::UnityEngine.SystemInfo.deviceModel)}";
			string text5 = string.Format("contact/index.html?contact_type={0}", "request");
			global::UnityEngine.Application.OpenURL((sekaiWebDomain + text5 + text + text2 + text3 + text4).Replace(" ", "%20"));
			OpenFeedbackSendCompleteDialog();
		}

		private void OpenFeedbackSendCompleteDialog()
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_SEND_COMPLETE", "MSG_FEEDBACK_THANKS", "WORD_CLOSE", null);
		}
	}
}
