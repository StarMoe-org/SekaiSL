using CP;

namespace Sekai
{
	public class ClientConfigContactModel
	{
		private const string DEFAULT_SUPPORT_FORM_ADDRESS = "support@pjsekai.jp";

		private const string DEFAULT_SUPPORT_FORM_ADDRESS_INHERIT = "support+data@pjsekai.jp";

		private const string DEFAULT_SUPPORT_FORM_ADDRESS_MESSAGE = "support+userLetter@pjsekai.jp";

		public string GetContactFormDestinationAddress(SupportContactForm.Type contactFormType)
		{
			string supportFormAddress;
			string text;
			if ((uint)contactFormType < 3u)
			{
				supportFormAddress = ClientConfig.Contact.SupportFormAddress;
				text = "support@pjsekai.jp";
				return (supportFormAddress != null) ? supportFormAddress : text;
			}
			switch (contactFormType)
			{
			case SupportContactForm.Type.Message:
				supportFormAddress = ClientConfig.Contact.SupportMessageFormAddress;
				text = "support+userLetter@pjsekai.jp";
				break;
			default:
				global::CP.LogUtility.LogError($"送信先アドレスが取得できません。 > {contactFormType}");
				return "support@pjsekai.jp";
			case SupportContactForm.Type.Inherit:
				supportFormAddress = ClientConfig.Contact.SupportInheritFormAddress;
				text = "support+data@pjsekai.jp";
				break;
			}
			return (supportFormAddress != null) ? supportFormAddress : text;
		}
	}
}
