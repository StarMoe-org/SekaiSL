using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using Sekai.UI.Interface;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomDropdown))]
	public class CardListSortDropdown : global::UnityEngine.MonoBehaviour, global::Sekai.UI.Interface.ICardListFilterSort
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown dropdown;

		private global::Sekai.UI.CardListFilterSortSettingData data = new global::Sekai.UI.CardListFilterSortSettingData();

		private CardList.SortKey[] _validSortKeyArray;

		public global::Sekai.UI.CardListFilterSortSettingData SettingResult => data;

		private static global::System.Collections.Generic.Dictionary<global::Sekai.CardList.SortKey, string> SortWordDictionary
		{
			get
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.CardList.SortKey, string> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.CardList.SortKey, string>();
				dictionary.Add(CardList.SortKey.Get, WordingManager.Get("WORD_GET_ORDER"));
				dictionary.Add(CardList.SortKey.TotalPower, WordingManager.Get("WORD_CARD_TOTAL_POWER"));
				dictionary.Add(CardList.SortKey.Rarity, WordingManager.Get("WORD_RARITY"));
				dictionary.Add(CardList.SortKey.Level, WordingManager.Get("WORD_LEVEL"));
				dictionary.Add(CardList.SortKey.SkillLevel, WordingManager.Get("WORD_SKILL_LEVEL"));
				dictionary.Add(CardList.SortKey.MasterRank, WordingManager.Get("WORD_MASTER_RANK"));
				dictionary.Add(CardList.SortKey.EventBonus, WordingManager.Get("WORD_EVENT_BONUS"));
				dictionary.Add(CardList.SortKey.EventSupportBonus, WordingManager.Get("WORD_EVENT_SUPPORT_BONUS"));
				dictionary.Add(CardList.SortKey.SkillEffect, WordingManager.Get("WORD_SORT_SKILL_EFFECT_VALUE"));
				return dictionary;
			}
		}

		public void Setup(CardList.FilterUnit filterUnit, CardList.FilterAttribute filterAttribute, CardList.FilterEpisode filterEpisode, CardRarityFilterType[] filterRarity, SkillFilterType[] filterSkill, CardList.SortKey sortKey, int[] unCheckedCharacterIds, global::System.Action<global::Sekai.CardList.SortKey> onCallback, bool shouldShowEventSupportBonus = false, CardList.FilterCostumeType[] costumes = null)
		{
			dropdown.onValueChanged.RemoveAllListeners();
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData = data;
			cardListFilterSortSettingData.UnCheckedFilterRarityTypes = filterRarity;
			cardListFilterSortSettingData.FilterUnit = filterUnit;
			cardListFilterSortSettingData.FilterAttribute = filterAttribute;
			cardListFilterSortSettingData.FilterEpisode = filterEpisode;
			data.UnCheckedFilterSkillTypes = filterSkill;
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData2 = data;
			CardList.SortKey sortKey2 = sortKey;
			cardListFilterSortSettingData2.UnCheckedCharacterIds = unCheckedCharacterIds;
			cardListFilterSortSettingData2.SortKey = sortKey2;
			data.FilterCostumeTypes = ((costumes == null) ? EnumUtility.GetValues<CardList.FilterCostumeType>() : costumes);
			bool existsDisplayableEvent = EventUtility.ExistsDisplayableEvent;
			global::System.Collections.Generic.Dictionary<global::Sekai.CardList.SortKey, string> dictionary = SortWordDictionary.Where((global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.SortKey, string> x) =>
			{
				if (x.Key != CardList.SortKey.EventSupportBonus)
				{
					if (x.Key == CardList.SortKey.EventBonus)
					{
						if (existsDisplayableEvent)
						{
							return !shouldShowEventSupportBonus;
						}
						return false;
					}
					return true;
				}
				bool flag = existsDisplayableEvent;
				return shouldShowEventSupportBonus & flag;
			}).ToDictionary((global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.SortKey, string> x) => x.Key, (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.SortKey, string> x) => x.Value);
			dropdown.ClearOptions();
			global::System.Collections.Generic.List<string> options = dictionary.Select((global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.SortKey, string> x) => x.Value).ToList();
			dropdown.AddOptions(options);
			dropdown.value = dictionary.ToList().FindIndex((global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.SortKey, string> x) => sortKey == x.Key);
			_validSortKeyArray = dictionary.Keys.ToArray();
			dropdown.onValueChanged.AddListener((int index) =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				CardListSortDropdown cardListSortDropdown = this;
				CardList.SortKey[] validSortKeyArray = cardListSortDropdown._validSortKeyArray;
				if ((uint)index >= (uint)validSortKeyArray.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData3 = cardListSortDropdown.data;
				if (cardListFilterSortSettingData3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				CardList.SortKey obj = (cardListFilterSortSettingData3.SortKey = validSortKeyArray[index]);
				onCallback?.Invoke(obj);
			});
		}
	}
}
