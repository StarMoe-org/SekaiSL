using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsWorldBloomTypeBonusTargetGroup : global::UnityEngine.MonoBehaviour
	{
		private const int MAX_DISPLAYABLE_CHARACTER_COUNT = 4;

		[global::UnityEngine.SerializeField]
		private CustomImage _bgImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _unitLogoRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLogoThumbnail _unitLogoThumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _characterIconsRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCharacterIcon[] _characterIcons;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _differentAttributeBonusText;

		[global::UnityEngine.SerializeField]
		private CustomButton _infoButton;

		private global::System.Action _onClickInfoButton;

		public void Setup(global::System.Collections.Generic.IReadOnlyList<int> bonusCharacterIds, global::Sekai.UnitType unitType)
		{
			_bgImage.SpriteName = ((unitType != global::Sekai.UnitType.none) ? "bg_unitbonusTarget" : "bg_eventbonusTarget");
			_characterIconsRoot.gameObject.SetActive(value: false);
			_unitLogoRoot.gameObject.SetActive(value: false);
			_differentAttributeBonusText.SetWordingText("WORD_DIFFERENT_ATTRIBUTE_BONUS_DESCRIPTION");
			_infoButton.RemoveAllAndAddListener(() =>
			{
				_onClickInfoButton?.Invoke();
			});
			global::UnityEngine.RectTransform rectTransform;
			if (bonusCharacterIds.Count < 5)
			{
				global::UnityEngine.Color color = global::Sekai.ColorUtility.UNIT_SHADOW_COLORS[unitType];
				_characterIcons.ForEach((global::Sekai.UIPartsCharacterIcon x) =>
				{
					x.gameObject.SetActive(value: false);
				});
				foreach (var item in bonusCharacterIds.Select((int x, int i) =>
				{
					(int, int) tuple = default;
					return (value: x, index: i);
				}))
				{
					global::Sekai.UIPartsCharacterIcon uIPartsCharacterIcon = _characterIcons[item.index];
					uIPartsCharacterIcon.Setup(item.value, global::Sekai.UIPartsCharacterIcon.Size.Manual, color);
					uIPartsCharacterIcon.gameObject.SetActive(value: true);
				}
				rectTransform = _characterIconsRoot;
			}
			else
			{
				_unitLogoThumbnail.Setup(unitType, global::Sekai.LogoThumbnailSize.SmailOutline);
				rectTransform = _unitLogoRoot;
			}
			rectTransform.gameObject.SetActive(value: true);
		}

		public void SetOnClickInfoButton(global::System.Action action)
		{
			_onClickInfoButton = action;
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}
	}
}
