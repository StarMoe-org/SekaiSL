using System;
using System.Collections.Generic;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsWorldBloomEventBonusValueGroup : global::UnityEngine.MonoBehaviour
	{
		public enum ViewType
		{
			WorldBloomMainDeck,
			WorldBloomSupportDeck
		}

		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsWorldBloomEventBonusValueGroup.ViewType, string> BGSpriteNameByEventType = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsWorldBloomEventBonusValueGroup.ViewType, string>
		{
			[ViewType.WorldBloomMainDeck] = "bg_eventbonus",
			[ViewType.WorldBloomSupportDeck] = "bg_supportbonus"
		};

		[global::UnityEngine.SerializeField]
		private CustomImage _backgroundImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _pointBonusRoot;

		[global::UnityEngine.SerializeField]
		private CustomImage _pointIconImage;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _pointBonusRateText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _badgeBonusRoot;

		[global::UnityEngine.SerializeField]
		private CustomImage _badgeIconImage;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _badgeBonusRateText;

		[global::UnityEngine.SerializeField]
		private CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private UIPartsCommonButton _changeDeckTypeButton;

		private global::System.Action OnClickInfoButton { get; set; }

		private global::System.Action OnClickChangeDeckTypeButton { get; set; }

		private void Awake()
		{
			_pointIconImage.preserveAspect = true;
			_badgeIconImage.preserveAspect = true;
		}

		public void Setup(global::UnityEngine.Sprite pointIconSprite, decimal? pointBonusRate, global::UnityEngine.Sprite badgeIconSprite, decimal? badgeBonusRate, ViewType viewType)
		{
			_pointBonusRoot.gameObject.SetActive(pointBonusRate.HasValue);
			_badgeBonusRoot.gameObject.SetActive(badgeBonusRate.HasValue);
			if (BGSpriteNameByEventType.TryGetValue(viewType, out var value))
			{
				_backgroundImage.SpriteName = value;
			}
			else
			{
				global::UnityEngine.Debug.LogError(string.Format("{0}: {1}は想定外の表示タイプです.", "viewType", viewType));
			}
			_pointIconImage.sprite = pointIconSprite;
			_badgeIconImage.sprite = badgeIconSprite;
			decimal num = decimal.Floor(pointBonusRate.GetValueOrDefault());
			_pointBonusRateText.text = global::Sekai.WordingManager.GetFormat("WORD_PERCENT_VALUE", num);
			decimal num2 = decimal.Floor(badgeBonusRate.GetValueOrDefault());
			_badgeBonusRateText.text = global::Sekai.WordingManager.GetFormat("WORD_PERCENT_VALUE", num2);
			SetupChangeDeckTypeButton(viewType);
			SetupBonusInfoButton();
		}

		public void EnableDeckTypeSwitchButton()
		{
			_changeDeckTypeButton.CustomButton.enabled = true;
		}

		public void DisableDeckTypeSwitchButton()
		{
			_changeDeckTypeButton.CustomButton.enabled = false;
		}

		private void SetupChangeDeckTypeButton(ViewType viewType)
		{
			_changeDeckTypeButton.CustomButton.RemoveAllAndAddListener(() =>
			{
				OnClickChangeDeckTypeButton?.Invoke();
			});
			_changeDeckTypeButton.SetWordingKey((viewType != ViewType.WorldBloomMainDeck) ? "WORD_MAIN_UNIT_EDIT" : "WORD_SUPPORT_UNIT_EDIT");
			_changeDeckTypeButton.CustomButton.SetActive(isActive: true);
		}

		private void SetupBonusInfoButton()
		{
			_infoButton.RemoveAllAndAddListener(() =>
			{
				OnClickInfoButton?.Invoke();
			});
			_infoButton.SetActive(isActive: true);
		}

		public void SetOnClickInfoButton(global::System.Action onClick)
		{
			OnClickInfoButton = onClick;
		}

		public void SetOnClickChangeDeckTypeButton(global::System.Action onClick)
		{
			OnClickChangeDeckTypeButton = onClick;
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
