using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsCommonEventBonusTargetGroup : global::UnityEngine.MonoBehaviour
	{
		private static readonly global::System.Collections.Generic.IReadOnlyList<global::Sekai.CardAttributeType> AttributeTypeOrder = new global::System.Collections.Generic.List<global::Sekai.CardAttributeType>
		{
			global::Sekai.CardAttributeType.cute,
			global::Sekai.CardAttributeType.happy,
			global::Sekai.CardAttributeType.pure,
			global::Sekai.CardAttributeType.cool,
			global::Sekai.CardAttributeType.mysterious
		};

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCharacterIcon _characterIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _characterIconParent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsLogoThumbnail _logo;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsAttributeIcon _attributeIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _attributeIconParent;

		[global::UnityEngine.SerializeField]
		private CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private float _attributeIconSizeSingle = 60f;

		[global::UnityEngine.SerializeField]
		private float _attributeIconSizeMulti = 44f;

		private readonly global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> _characterIcons = new global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon>();

		private readonly global::System.Collections.Generic.List<global::Sekai.UIPartsAttributeIcon> _attributeIcons = new global::System.Collections.Generic.List<global::Sekai.UIPartsAttributeIcon>();

		private global::System.Action _onClickInfoButton;

		public void Setup(global::System.Collections.Generic.IReadOnlyList<(int characterId, global::Sekai.UnitType unitType)> bonusCharacters, global::System.Collections.Generic.IReadOnlyList<global::Sekai.CardAttributeType> bonusAttributeTypes, global::Sekai.UnitType bonusUnitType)
		{
			_infoButton.RemoveAllAndAddListener(() =>
			{
				_onClickInfoButton?.Invoke();
			});
			SetupAttributeIcons(bonusAttributeTypes);
			if (bonusUnitType != global::Sekai.UnitType.none)
			{
				HideIconsFrom(0);
				_logo.SetActive(active: true);
				_logo.Setup(bonusUnitType, global::Sekai.LogoThumbnailSize.SmailOutline);
			}
			else
			{
				_logo.SetActive(active: false);
				SetupCharacterIcons(bonusCharacters);
			}
		}

		private void SetupCharacterIcons(global::System.Collections.Generic.IReadOnlyList<(int characterId, global::Sekai.UnitType unitType)> bonusCharacters)
		{
			for (int num = 0; num < bonusCharacters.Count; num++)
			{
				global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> characterIcons = _characterIcons;
				if (num >= characterIcons.Count)
				{
					characterIcons.Add(UnityEngine.Object.Instantiate(_characterIconPrefab, _characterIconParent, worldPositionStays: false));
				}
				global::Sekai.UIPartsCharacterIcon uIPartsCharacterIcon = _characterIcons[num];
				(int, global::Sekai.UnitType) tuple = bonusCharacters[num];
				uIPartsCharacterIcon.Setup(color: global::Sekai.UnitUtility.GetUnitColor(bonusCharacters[num].unitType), characterId: tuple.Item1, size: global::Sekai.UIPartsCharacterIcon.Size.Manual);
				uIPartsCharacterIcon.gameObject.SetActive(value: true);
			}
			HideIconsFrom(bonusCharacters.Count);
		}

		private void HideIconsFrom(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> characterIcons = _characterIcons;
			for (int num = index; num < characterIcons.Count; num++)
			{
				characterIcons[num].gameObject.SetActive(value: false);
				characterIcons = _characterIcons;
			}
		}

		private void SetupAttributeIcons(global::System.Collections.Generic.IReadOnlyList<global::Sekai.CardAttributeType> bonusAttributeTypes)
		{
			global::System.Collections.Generic.List<global::Sekai.CardAttributeType> list = AttributeTypeOrder.Where(((global::System.Collections.Generic.IEnumerable<global::Sekai.CardAttributeType>)bonusAttributeTypes).Contains<global::Sekai.CardAttributeType>).ToList();
			int num = list.Count;
			global::System.Collections.Generic.List<global::Sekai.UIPartsAttributeIcon> attributeIcons2;
			if (num >= 1)
			{
				float attributeIconSizeSingle = _attributeIconSizeSingle;
				float attributeIconSizeMulti = _attributeIconSizeMulti;
				int num2 = 0;
				int count;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.UIPartsAttributeIcon> attributeIcons = _attributeIcons;
					if (num2 >= attributeIcons.Count)
					{
						attributeIcons.Add(UnityEngine.Object.Instantiate(_attributeIconPrefab, _attributeIconParent, worldPositionStays: false));
					}
					global::Sekai.UIPartsAttributeIcon uIPartsAttributeIcon = _attributeIcons[num2];
					uIPartsAttributeIcon.Setup(list[num2]);
					((global::UnityEngine.RectTransform)uIPartsAttributeIcon.transform).sizeDelta = new global::UnityEngine.Vector2
					{
						x = global::System.BitConverter.Int32BitsToSingle((int)(((num != 1) ? ((uint)global::System.BitConverter.SingleToInt32Bits(attributeIconSizeMulti) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(attributeIconSizeMulti) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(attributeIconSizeSingle) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(attributeIconSizeSingle) << 32))) & 0xFFFFFFFFL)),
						y = global::System.BitConverter.Int32BitsToSingle((int)(((num != 1) ? ((uint)global::System.BitConverter.SingleToInt32Bits(attributeIconSizeMulti) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(attributeIconSizeMulti) << 32)) : ((uint)global::System.BitConverter.SingleToInt32Bits(attributeIconSizeSingle) | ((ulong)(uint)global::System.BitConverter.SingleToInt32Bits(attributeIconSizeSingle) << 32))) >> 32))
					};
					uIPartsAttributeIcon.gameObject.SetActive(value: true);
					count = list.Count;
					if (num2 + 1 >= count)
					{
						break;
					}
					num2++;
				}
				num = count;
				attributeIcons2 = _attributeIcons;
			}
			else
			{
				attributeIcons2 = _attributeIcons;
			}
			while (num < attributeIcons2.Count)
			{
				attributeIcons2[num].gameObject.SetActive(value: false);
				attributeIcons2 = _attributeIcons;
				num++;
			}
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
