using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class RuleAcceptDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _showTermsOfServiceButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _showTelecommunicationsBusinessLawButton;

		public void Setup(RuleAgreements ruleAgreements)
		{
			messageBodyTextMesh.WordingKey = GetBodyMessageWordingKey(ruleAgreements.RuleType, !ruleAgreements.isInitial);
			positiveButtonLabelMesh.WordingKey = GetPositiveButtonWordingKey(ruleAgreements.RuleType);
			negativeButtonLabelMesh.WordingKey = GetNegativeButtonWordingKey(ruleAgreements.RuleType);
			_showTermsOfServiceButton.gameObject.SetActive(ruleAgreements.RuleType == AgreementRuleType.terms_of_service);
			_showTermsOfServiceButton.RemoveAllAndAddListener(OnClickTermsOfService);
			_showTelecommunicationsBusinessLawButton.gameObject.SetActive(ruleAgreements.RuleType == AgreementRuleType.telecommunications_business_law);
			_showTelecommunicationsBusinessLawButton.RemoveAllAndAddListener(OnClickTelecommunicationsBusinessLaw);
			UpdateWordingText();
		}

		private void UpdateWordingText()
		{
			messageBodyTextMesh.UpdateWordingText();
			positiveButtonLabelMesh.UpdateWordingText();
			negativeButtonLabelMesh.UpdateWordingText();
		}

		private string GetPositiveButtonWordingKey(AgreementRuleType ruleType)
		{
			switch (ruleType)
			{
			case AgreementRuleType.terms_of_service:
				return "WORD_AGREE_RULE";
			default:
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(ruleType);
				throw null;
			case AgreementRuleType.telecommunications_business_law:
				return "WORD_TELECOMMUNICATIONS_BUSINESS_LAW_POSITIVE_BUTTON";
			}
		}

		private string GetNegativeButtonWordingKey(AgreementRuleType ruleType)
		{
			switch (ruleType)
			{
			case AgreementRuleType.terms_of_service:
				return "WORD_DISAGREE_RULE";
			default:
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(ruleType);
				throw null;
			case AgreementRuleType.telecommunications_business_law:
				return "WORD_TELECOMMUNICATIONS_BUSINESS_LAW_NEGATIVE_BUTTON";
			}
		}

		private string GetTitleWordingKey(AgreementRuleType ruleType, bool isUpdated)
		{
			if (isUpdated)
			{
				if (ruleType != AgreementRuleType.terms_of_service)
				{
					if (ruleType == AgreementRuleType.telecommunications_business_law)
					{
						return "WORD_TELECOMMUNICATION_TITLE";
					}
					_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(ruleType);
					throw null;
				}
			}
			else if (ruleType != AgreementRuleType.terms_of_service)
			{
				if (ruleType == AgreementRuleType.telecommunications_business_law)
				{
					return "WORD_TELECOMMUNICATION_TITLE";
				}
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(ruleType);
				throw null;
			}
			return "WORD_TOS_CONFIRM";
		}

		private string GetBodyMessageWordingKey(AgreementRuleType ruleType, bool isUpdated)
		{
			if (isUpdated)
			{
				switch (ruleType)
				{
				case AgreementRuleType.telecommunications_business_law:
					return "MSG_AGREE_NEW_TELECOMMUNICATION_BUSINESS_LAW";
				default:
					_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(ruleType);
					throw null;
				case AgreementRuleType.terms_of_service:
					return "MSG_AGREE_NEW_RULE";
				}
			}
			switch (ruleType)
			{
			case AgreementRuleType.telecommunications_business_law:
				return "MSG_AGREE_TELECOMMUNICATION_BUSINESS_LAW";
			default:
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(ruleType);
				throw null;
			case AgreementRuleType.terms_of_service:
				return "MSG_AGREE_RULE";
			}
		}

		private void OnClickTermsOfService()
		{
			ScreenManager.Instance.Show1ButtonDialog<NotationDialog>(DialogType.NotationDialog, null).SetStartTabIndex(0);
		}

		private void OnClickTelecommunicationsBusinessLaw()
		{
			ScreenManager.Instance.Show1ButtonDialog<NotationDialog>(DialogType.NotationDialog, null).SetStartTabIndex(3);
		}
	}
}
