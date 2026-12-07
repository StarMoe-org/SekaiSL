using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.Constants;
using UnityEngine;

namespace Sekai.UI.Dialog
{
	public class CollectionUseResourceConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		public sealed class ViewData
		{
			public string BodyMessage;

			public string CancelButtonLabel;

			public string OkButtonLabel;

			public string InSufficientOkButtonLabel;

			public string InsufficientWarningMessage;

			public int NeedCostAmount;

			public int CostPossessionAmount;

			public int? PaidCostPossessionAmount;

			public global::Sekai.Constants.ResourceType CostResourceType;

			public int CostResourceId;

			public long EndAt;

			public global::System.Action OnConfirmUseAction;

			public global::System.Action OnInsufficientAction;

			public bool IsSufficient => NeedCostAmount <= CostPossessionAmount;

			public ViewData(string bodyMessage, string cancelButtonLabel, string okButtonLabel, string inSufficientOkButtonLabel, string insufficientWarningMessage, int needCostAmount, int costPossessionAmount, int? paidCostPossessionAmount, global::Sekai.Constants.ResourceType costResourceType, int costResourceId, long endAt, global::System.Action onConfirmUseAction, global::System.Action onInsufficientAction)
			{
				BodyMessage = bodyMessage;
				CancelButtonLabel = cancelButtonLabel;
				OkButtonLabel = okButtonLabel;
				InSufficientOkButtonLabel = inSufficientOkButtonLabel;
				InsufficientWarningMessage = insufficientWarningMessage;
				PaidCostPossessionAmount = paidCostPossessionAmount;
				CostResourceType = costResourceType;
				CostResourceId = costResourceId;
				NeedCostAmount = needCostAmount;
				CostPossessionAmount = costPossessionAmount;
				EndAt = endAt;
				OnConfirmUseAction = onConfirmUseAction;
				OnInsufficientAction = onInsufficientAction;
			}
		}

		private static readonly global::UnityEngine.Vector2 DialogSize = new global::UnityEngine.Vector2
		{
			x = 1120f,
			y = 650f
		};

		private const float WindowYOffset = 50f;

		private const float bodyYOffset = 5f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsUseResourceAmount uiPartsUseResourceAmount;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh insufficientWarningText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton specifiedCommercialTransactionLawArticleButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon limitView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform bodyRoot;

		public void Setup(ViewData viewData, global::System.Action<global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog> externalSettingAction = null)
		{
			SetMessageBodyText(viewData.BodyMessage);
			uiPartsUseResourceAmount.Setup(viewData.NeedCostAmount, viewData.CostPossessionAmount, viewData.CostResourceType, viewData.CostResourceId, viewData.PaidCostPossessionAmount);
			insufficientWarningText.gameObject.SetActive(!viewData.IsSufficient);
			insufficientWarningText.SetText(viewData.InsufficientWarningMessage);
			bool isSufficient = viewData.IsSufficient;
			global::Sekai.UI.UIPartsCommonButton component = positiveButton.GetComponent<global::Sekai.UI.UIPartsCommonButton>();
			if (component != null)
			{
				component.SetImage(isSufficient ? global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum.Primary : global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum.Normal);
			}
			bool isSufficient2 = viewData.IsSufficient;
			positiveButtonLabelMesh.SetText((!isSufficient2) ? viewData.InSufficientOkButtonLabel : viewData.OkButtonLabel);
			negativeButtonLabelMesh.SetText(viewData.CancelButtonLabel);
			onClickOK = ((!viewData.IsSufficient) ? viewData.OnInsufficientAction : viewData.OnConfirmUseAction);
			externalSettingAction?.Invoke(this);
			if (viewData.EndAt != 0L && viewData.IsSufficient)
			{
				SetBalloon(viewData.EndAt);
				global::UnityEngine.Transform transform = windowObject.transform;
				global::UnityEngine.Vector2 sizeDelta = (transform as global::UnityEngine.RectTransform).sizeDelta;
				float y = DialogSize.y;
				((global::UnityEngine.RectTransform)transform).sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta.x,
					y = y + 50f
				};
			}
			else
			{
				global::UnityEngine.Transform transform2 = windowObject.transform;
				global::UnityEngine.Vector2 sizeDelta2 = (transform2 as global::UnityEngine.RectTransform).sizeDelta;
				float y2 = DialogSize.y;
				((global::UnityEngine.RectTransform)transform2).sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta2.x,
					y = y2 + -50f + 5f
				};
				global::UnityEngine.RectTransform rectTransform = bodyRoot;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				global::UnityEngine.Vector2 anchoredPosition2 = bodyRoot.anchoredPosition;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x,
					y = anchoredPosition2.y + 50f
				};
			}
			specifiedCommercialTransactionLawArticleButton.gameObject.SetActive(viewData.IsSufficient);
			specifiedCommercialTransactionLawArticleButton.onClick.AddListener(OnClickSpecifiedCommercialTransactionLawArticle12);
		}

		public void DisablePositiveButton()
		{
			positiveButton.gameObject.SetActive(value: false);
			global::UnityEngine.Transform transform = negativeButton.transform;
			if (transform is not null && transform is global::UnityEngine.RectTransform { anchoredPosition: var anchoredPosition } rectTransform)
			{
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					y = anchoredPosition.y
				};
			}
		}

		private void AdjustSize(bool canSpin)
		{
			global::UnityEngine.RectTransform component = windowObject.GetComponent<global::UnityEngine.RectTransform>();
			if (component == null)
			{
				global::CP.LogUtility.LogError("WindowObject must have RectTransform");
			}
			else
			{
				component.sizeDelta = DialogSize;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		private void OnClickSpecifiedCommercialTransactionLawArticle12()
		{
			
		}

		private void SetBalloon(long endAt)
		{
			limitView.Enable = false;
			if (endAt != 0L)
			{
				limitView.Enable = true;
				limitView.MessageText = string.Format(global::Sekai.WordingManager.Get("WORD_GACHA_LIMITED_SET_PERIOD"), global::Sekai.TimeUtility.TimestampToDateTime(endAt).ToString("yyyy/MM/dd HH:mm"));
			}
		}
	}
}
