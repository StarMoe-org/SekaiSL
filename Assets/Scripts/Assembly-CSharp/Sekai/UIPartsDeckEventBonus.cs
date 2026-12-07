using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Sekai.ApiData;
using Sekai.Constants;

using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsDeckEventBonus : global::UnityEngine.MonoBehaviour
	{
		public sealed class ViewData
		{
			public MasterEvent MasterEvent { get; set; }

			public global::Sekai.Constants.DeckType DeckType { get; set; }

			public DeckView.DeckData DeckData { get; set; }

			public SupportDeckData SupportDeckData { get; set; }
		}

		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.Constants.DeckType, string> BonusTargetBGSpriteNameByEventType = new global::System.Collections.Generic.Dictionary<global::Sekai.Constants.DeckType, string>
		{
			[global::Sekai.Constants.DeckType.MainDeck] = "bg_eventbonusTarget",
			[global::Sekai.Constants.DeckType.SupportDeck] = "bg_supportbonusTarget"
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh bonusRateText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonEventBonusValue _uiPartsCommonEventBonusValue;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsWorldBloomEventBonusValueGroup _worldBloomEventBonusValueGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonEventBonusTargetGroup _commonEventBonusTargetGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsWorldBloomTypeBonusTargetGroup _worldBloomTypeBonusTargetGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsWorldBloomSupportBonusTargetGroup _worldBloomSupportBonusTargetGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup _worldBloomTypeBonusTargetSwitchGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsWorldBloomEventBonusTargetSwitchGroup _worldBloomEventBonusTargetSwitchGroup;

		private MasterEvent master;

		

		public bool Visible
		{
			set
			{
				canvasGroup.alpha = ((!value) ? 0f : 1f);
			}
		}

		private void Awake()
		{
			canvasGroup.alpha = 0f;
		}

		public void Setup(ViewData viewData)
		{
			master = viewData.MasterEvent;
			_commonEventBonusTargetGroup.SetActive(active: false);
			_worldBloomTypeBonusTargetGroup.SetActive(active: false);
			_worldBloomSupportBonusTargetGroup.SetActive(active: false);
			_worldBloomTypeBonusTargetSwitchGroup.SetActive(active: false);
			_worldBloomEventBonusTargetSwitchGroup.SetActive(active: false);
			_uiPartsCommonEventBonusValue.Hide();
			_worldBloomEventBonusValueGroup.Hide();
			if (master.IsWorldBloomEvent() && viewData.DeckType == global::Sekai.Constants.DeckType.MainDeck)
			{
				SetupMainDeckInWorldBloom(master, viewData.DeckData, viewData.SupportDeckData);
			}
			else if (master.IsWorldBloomEvent())
			{
				if (viewData.DeckType != global::Sekai.Constants.DeckType.SupportDeck)
				{
					SetupCommonEvent(master, viewData.DeckData);
				}
				else
				{
					SetupSupportDeckInWorldBloom(master, viewData.SupportDeckData);
				}
			}
			else
			{
				SetupCommonEvent(master, viewData.DeckData);
			}
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}

		private void SetupCommonEvent(MasterEvent masterEvent, DeckView.DeckData deckData)
		{
			(decimal, decimal) bonusRates = GetBonusRates(masterEvent, deckData, null);
			global::Sekai.UI.UIPartsCommonEventBonusValue uiPartsCommonEventBonusValue = _uiPartsCommonEventBonusValue;
			decimal? num = null;
			uiPartsCommonEventBonusValue.Setup(bonusRates.Item1);
			_uiPartsCommonEventBonusValue.Show();
			int id = master.id;
			
			
			UserDeck convertedUserDeck = deckData.GetConvertedUserDeck();
			UpdateBonusRateText(masterEvent, DeckUtility.GetMasterCardsFromUserDeck(convertedUserDeck), convertedUserDeck.leader, convertedUserDeck.deckId);
			EventUtility.EventBonusTargets eventBonusTargets = EventUtility.GetEventBonusTargets(masterEvent);
			_commonEventBonusTargetGroup.Setup(bonusUnitType: GetLogoUnitType(masterEvent), bonusCharacters: eventBonusTargets.Characters, bonusAttributeTypes: eventBonusTargets.AttributeTypes);
			_commonEventBonusTargetGroup.SetActive(active: true);
			global::UnityEngine.Transform transform = base.transform;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			if (transform is not null && !(transform is global::UnityEngine.RectTransform))
			{
				throw new global::System.InvalidCastException();
			}
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(transform as global::UnityEngine.RectTransform);
		}

		private static UnitType GetLogoUnitType(MasterEvent masterEvent)
		{
			UnitType bonusUnitType = masterEvent.BonusUnitType;
			if (bonusUnitType != UnitType.none)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventDeckBonusList(masterEvent.id)[0].Unit;
			}
			return bonusUnitType;
		}

		private void SetupMainDeckInWorldBloom(MasterEvent masterEvent, DeckView.DeckData deckData, SupportDeckData supportDeckData)
		{
			(decimal, decimal) bonusRates = GetBonusRates(masterEvent, deckData, supportDeckData);
			global::UnityEngine.Sprite iconSprite = EventUtility.GetIconSprite(masterEvent, EventUtility.EventIconType.Point, EventUtility.EventIconSize.L);
			int? num;
			if (supportDeckData != null)
			{
				int characterID = supportDeckData.CharacterID;
				num = null;
				num = characterID;
			}
			else
			{
				num = null;
			}
			global::UnityEngine.Sprite iconSprite2 = EventUtility.GetIconSprite(masterEvent, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.L, num);
			global::Sekai.UI.UIPartsWorldBloomEventBonusValueGroup worldBloomEventBonusValueGroup = _worldBloomEventBonusValueGroup;
			decimal? num2 = null;
			num2 = bonusRates.Item1;
			decimal? num3 = null;
			worldBloomEventBonusValueGroup.Setup(iconSprite, num2, iconSprite2, bonusRates.Item2, global::Sekai.UI.UIPartsWorldBloomEventBonusValueGroup.ViewType.WorldBloomMainDeck);
			_worldBloomEventBonusValueGroup.Show();
			int[] array = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventDeckBonusList(masterEvent.id, isNarrowDown: false)
				select x.CharacterId).ToArray();
			if (array.Length == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterEventShuffleUnitBonus> masterEventShuffleUnitBonusList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventShuffleUnitBonusList(masterEvent.id);
			if (masterEventShuffleUnitBonusList != null && masterEventShuffleUnitBonusList.Count >= 1)
			{
				_worldBloomEventBonusTargetSwitchGroup.SetActive(active: true);
				_worldBloomEventBonusTargetSwitchGroup.Setup();
				return;
			}
			UnitType unitType;
			{
				if (array.Select((int x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(x).UnitType).Distinct().ToArray()
					.Length >= 2)
				{
					_worldBloomTypeBonusTargetSwitchGroup.SetActive(active: true);
					_worldBloomTypeBonusTargetSwitchGroup.Setup(array.Distinct().ToArray());
					return;
				}
				unitType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(array[0]).UnitType;
			}
			_worldBloomTypeBonusTargetGroup.Setup(array, unitType);
			_worldBloomTypeBonusTargetGroup.SetActive(active: true);
		}

		private void SetupSupportDeckInWorldBloom(MasterEvent masterEvent, SupportDeckData supportDeckData)
		{
			(decimal, decimal) bonusRates = GetBonusRates(masterEvent, null, supportDeckData);
			global::UnityEngine.Sprite iconSprite = EventUtility.GetIconSprite(masterEvent, EventUtility.EventIconType.Point, EventUtility.EventIconSize.L);
			int? num;
			if (supportDeckData != null)
			{
				int characterID = supportDeckData.CharacterID;
				num = null;
				num = characterID;
			}
			else
			{
				num = null;
			}
			global::UnityEngine.Sprite iconSprite2 = EventUtility.GetIconSprite(masterEvent, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.L, num);
			global::Sekai.UI.UIPartsWorldBloomEventBonusValueGroup worldBloomEventBonusValueGroup = _worldBloomEventBonusValueGroup;
			decimal? num2 = null;
			num2 = bonusRates.Item1;
			decimal? num3 = null;
			worldBloomEventBonusValueGroup.Setup(iconSprite, num2, iconSprite2, bonusRates.Item2, global::Sekai.UI.UIPartsWorldBloomEventBonusValueGroup.ViewType.WorldBloomSupportDeck);
			_worldBloomEventBonusValueGroup.Show();
			MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(supportDeckData.CharacterID);
			_worldBloomSupportBonusTargetGroup.Setup(supportDeckData.CharacterID, masterGameCharacter.UnitType);
			_worldBloomSupportBonusTargetGroup.SetActive(active: true);
		}

		public void UpdateBonusRateText(MasterEvent masterEvent, global::System.Collections.Generic.List<global::Sekai.MasterCard> masterCards, int leaderId, int cardId)
		{
			global::System.Collections.Generic.List<global::Sekai.UserCard> list = new global::System.Collections.Generic.List<global::Sekai.UserCard>(masterCards.Count);
			global::System.Collections.Generic.Dictionary<int, float>.Enumerator enumerator;
			float num2;
			if (masterCards.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(CardUtility.GetUserCard(masterCards[num]));
					if (num + 1 >= masterCards.Count)
					{
						break;
					}
					num++;
				}
				
				num2 = 0f;
			}
			else
			{
				
				num2 = 0f;
			}
			try
			{
				
			}
			finally
			{
				
			}
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(leaderId);
			int id = masterEvent.id;
			
			
		}

		private (decimal eventPointRate, decimal eventBadgeRate) GetBonusRates(MasterEvent masterEvent, DeckView.DeckData mainDeckData, SupportDeckData supportDeckData)
		{
			decimal d;
			decimal d2;
			if (mainDeckData != null)
			{
				float deckEventBonus = DeckUtility.GetDeckEventBonus(masterEvent, mainDeckData);
				d = 0m + (decimal)deckEventBonus;
				d2 = 0m + (decimal)deckEventBonus;
			}
			else
			{
				d2 = 0m;
				d = 0m;
			}
			if (supportDeckData != null)
			{
				(decimal, decimal) supportDeckBonus = supportDeckData.GetSupportDeckBonus();
				d += supportDeckBonus.Item1;
				d2 += supportDeckBonus.Item2;
			}
			decimal item = decimal.Truncate(d);
			decimal item2 = decimal.Truncate(d2);
			(decimal, decimal) tuple = default;
			return (eventPointRate: item, eventBadgeRate: item2);
		}

		public void SetOnClickInfoButton(global::System.Action onClick)
		{
			if (master.IsWorldBloomEvent())
			{
				_worldBloomTypeBonusTargetGroup.SetOnClickInfoButton(onClick);
				_worldBloomSupportBonusTargetGroup.SetOnClickInfoButton(onClick);
				_worldBloomTypeBonusTargetSwitchGroup.SetOnClickInfoButton(onClick);
				_worldBloomEventBonusTargetSwitchGroup.SetOnClickInfoButton(onClick);
			}
			else
			{
				_commonEventBonusTargetGroup.SetOnClickInfoButton(onClick);
			}
		}

		public void SetOnClickBonusInfoButton(global::System.Action onClick)
		{
			_worldBloomEventBonusValueGroup.SetOnClickInfoButton(onClick);
		}

		public void SetOnClickChangeDeckTypeButton(global::System.Action onClick)
		{
			_worldBloomEventBonusValueGroup.SetOnClickChangeDeckTypeButton(onClick);
		}

		public void EnableDeckTypeSwitchButton()
		{
			_worldBloomEventBonusValueGroup.EnableDeckTypeSwitchButton();
		}

		public void DisableDeckTypeSwitchButton()
		{
			_worldBloomEventBonusValueGroup.DisableDeckTypeSwitchButton();
		}
	}
}
