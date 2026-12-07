using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.UI.Interface;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class CardListFilterDialog : Common2ButtonDialog, global::Sekai.UI.Interface.ICardListFilterSort
	{
		public class ViewData
		{
			public CardList.FilterUnit FixedUnitType { get; }

			public bool IsFixedUnitType => FixedUnitType != CardList.FilterUnit.All;

			public ViewData(CardList.FilterUnit fixedUnitType = CardList.FilterUnit.All)
			{
				FixedUnitType = fixedUnitType;
			}
		}

		private const int EVENT_ATTRIBUTE_CHECK_LIMIT = 2;

		private global::Sekai.UI.CardListFilterSortSettingData data = new global::Sekai.UI.CardListFilterSortSettingData();

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton selectAllButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton eventBonusButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject filterUnitGroupRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup filterUnitGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup filterAttributeGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup filterEpisodeGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup filterAnotherCutInGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup memberListGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect scrollRectFilter;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] buttonsRoots;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] rarityTypeCheckBoxies;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] skillFilterTypeCheckBoxes;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _filterCostumeGroupRoot;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] _filterCostumeCheckBoxes;

		[global::UnityEngine.SerializeField]
		private CharacterFilterContent characterFilterContent;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox> characterCheckBoxDict;

		private global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> unitCheckBoxDict;

		private global::System.Collections.Generic.Dictionary<global::Sekai.SkillFilterType, global::Sekai.UIPartsCharacterIconAndCheckBox> skillFilterTypeCheckBoxDict;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox allCheckBox;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] unitCheckBoxes;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject unReleasingBalloonObj;

		private ViewData _viewData;

		public global::Sekai.UI.CardListFilterSortSettingData SettingResult => data;

		protected override void Awake()
		{
			base.Awake();
			filterUnitGroup.OnSelectedIndexChanged = OnFilterUnitSelectedIndexChanged;
			filterAttributeGroup.OnSelectedIndexChanged = OnFilterAttributeSelectedIndexChanged;
			filterEpisodeGroup.OnSelectedIndexChanged = OnFilterEpisodeSelectedIndexChanged;
			filterAnotherCutInGroup.OnSelectedIndexChanged = OnFilterAnotherCutInSelectedIndexChanged;
		}

		public async void Setup(CardList.FilterUnit filterUnit, CardList.FilterAttribute filterAttribute, CardList.FilterEpisode filterEpisode, CardList.FilterAnotherCutIn filterAnotherCutIn, CardRarityFilterType[] filterRarity, SkillFilterType[] filterSkill, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume, CardList.SortKey sortKey, int[] unCheckedCharacterIds, ViewData viewData)
		{
			bool existsDisplayableEvent = EventUtility.ExistsDisplayableEvent;
			bool isEnableEventBonusButton = existsDisplayableEvent;
			unReleasingBalloonObj.SetActive(!existsDisplayableEvent);
			selectAllButton.onClick.RemoveAllListeners();
			selectAllButton.onClick.AddListener(SelectAll);
			eventBonusButton.onClick.RemoveAllListeners();
			eventBonusButton.onClick.AddListener(SelectEventBonus);
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData = data;
			cardListFilterSortSettingData.FilterUnit = filterUnit;
			cardListFilterSortSettingData.FilterAttribute = filterAttribute;
			cardListFilterSortSettingData.FilterEpisode = filterEpisode;
			cardListFilterSortSettingData.FilterAnotherCutIn = filterAnotherCutIn;
			cardListFilterSortSettingData.UnCheckedFilterRarityTypes = filterRarity;
			data.UnCheckedFilterSkillTypes = filterSkill;
			data.FilterCostumeTypes = costumes;
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData2 = data;
			cardListFilterSortSettingData2.IsUseFilterCostume = isUseFilterCostume;
			cardListFilterSortSettingData2.SortKey = sortKey;
			cardListFilterSortSettingData2.UnCheckedCharacterIds = unCheckedCharacterIds;
			_viewData = viewData;
			InitializeComponent();
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			eventBonusButton.enabled = isEnableEventBonusButton;
			characterFilterContent.ApplySerializeFieldSettings();
		}

		private void SetupCharacterList()
		{
			characterCheckBoxDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox>();
			unitCheckBoxDict = new global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox>();
			allCheckBox.OnPointerClickAction = null;
			UIPartsCheckBox[] array = unitCheckBoxes;
			long num = 4L;
			int num2 = 4;
			while (num + -4L < array.Length)
			{
				UnitType unitType = CharacterUtility.FilterTypeToUnitType((CardList.FilterUnit)(num2 + -3));
				int index = num2 + -4;
				UnitType unitType2 = unitType;
				unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = null;
				global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> unitCharacters = CharacterUtility.GetUnitCharacters(unitType2);
				unitCheckBoxes[(nint)(num + -4L)].Check = unitCharacters.Any((MasterGameCharacter character) => !data.UnCheckedCharacterIds.Contains(character.id));
				UIPartsCheckBox[] array2 = unitCheckBoxes;
				if ((uint)(num + -4L) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> dictionary = unitCheckBoxDict;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				dictionary.Add((CardList.FilterUnit)(num2 + -3), array2[(nint)(num + -4L)]);
				unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = () =>
				{
					CardListFilterDialog cardListFilterDialog = this;
					cardListFilterDialog.ChangeCheckSelectedUnit(cardListFilterDialog.unitCheckBoxes[index].Check, unitType2);
				};
				array = unitCheckBoxes;
				num++;
				num2++;
			}
			global::UnityEngine.RectTransform[] array3 = buttonsRoots;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array3.Length)
			{
				UIPartsCharacterIconAndCheckBox[] componentsInChildren = array3[(nint)num4].GetComponentsInChildren<UIPartsCharacterIconAndCheckBox>();
				if (componentsInChildren.Length >= 1)
				{
					long num5 = 0L;
					while (true)
					{
						UIPartsCharacterIconAndCheckBox child = componentsInChildren[(nint)num5];
						child.OnPointerClickAction = null;
						UIPartsCharacterIconAndCheckBox uIPartsCharacterIconAndCheckBox = child;
						characterCheckBoxDict[uIPartsCharacterIconAndCheckBox.CharacterId] = uIPartsCharacterIconAndCheckBox;
						int[] unCheckedCharacterIds = data.UnCheckedCharacterIds;
						child.Check = unCheckedCharacterIds.All((int characterId) => child.CharacterId != characterId);
						CardList.FilterUnit filterUnit = (CardList.FilterUnit)(num3 + 1);
						child.OnPointerClickAction = () =>
						{
							ChangeCheckSelectedCharacter(filterUnit);
						};
						if (num5 + 1L >= componentsInChildren.Length)
						{
							break;
						}
						num5++;
					}
				}
				array3 = buttonsRoots;
				num4 = (uint)(num3 + 1);
				num3++;
			}
			allCheckBox.OnPointerClickAction = null;
			allCheckBox.Check = characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
			allCheckBox.OnPointerClickAction = () =>
			{
				ChangeCheckSelectedAll(allCheckBox.Check);
			};
		}

		private void SetRarityFilterType()
		{
			int i = 0;
			UIPartsCheckBox[] array = rarityTypeCheckBoxies;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					break;
				}
				CardRarityFilterType[] unCheckedFilterRarityTypes = data.UnCheckedFilterRarityTypes;
				array[(nint)num2].Check = unCheckedFilterRarityTypes.All((CardRarityFilterType type) => i != (int)type);
				int num4 = i;
				i = num4 + 1;
				array = rarityTypeCheckBoxies;
				num = num4 + 1;
				num2 = (uint)(num4 + 1);
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void SetupSkillFilterType()
		{
			int i = 0;
			UIPartsCheckBox[] array = skillFilterTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					break;
				}
				SkillFilterType[] unCheckedFilterSkillTypes = data.UnCheckedFilterSkillTypes;
				array[(nint)num2].Check = unCheckedFilterSkillTypes.All((SkillFilterType type) => i + 1 != (int)type);
				int num4 = i;
				i = num4 + 1;
				array = skillFilterTypeCheckBoxes;
				num = num4 + 1;
				num2 = (uint)(num4 + 1);
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void SetupFilterCostume()
		{
			if (!data.IsUseFilterCostume)
			{
				return;
			}
			int i = 0;
			UIPartsCheckBox[] filterCostumeCheckBoxes = _filterCostumeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = filterCostumeCheckBoxes.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					break;
				}
				CardList.FilterCostumeType[] filterCostumeTypes = data.FilterCostumeTypes;
				filterCostumeCheckBoxes[(nint)num2].Check = filterCostumeTypes.Any((CardList.FilterCostumeType type) => i == (int)type);
				int num4 = i;
				i = num4 + 1;
				filterCostumeCheckBoxes = _filterCostumeCheckBoxes;
				num = num4 + 1;
				num2 = (uint)(num4 + 1);
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void UpdateList()
		{
			SetupUnits();
			filterUnitGroup.OnSelectedIndexChanged = null;
			filterAttributeGroup.OnSelectedIndexChanged = null;
			filterEpisodeGroup.OnSelectedIndexChanged = null;
			filterAnotherCutInGroup.OnSelectedIndexChanged = null;
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData = data;
			filterUnitGroup.SetSelectedIndexWithoutNotify((int)cardListFilterSortSettingData.FilterUnit);
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData2 = data;
			filterAttributeGroup.SetSelectedIndexWithoutNotify((int)cardListFilterSortSettingData2.FilterAttribute);
			CardList.FilterEpisode filterEpisode = data.FilterEpisode;
			filterEpisodeGroup.SetSelectedIndexWithoutNotify(filterEpisode.GetDisplayIndex());
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData3 = data;
			filterAnotherCutInGroup.SetSelectedIndexWithoutNotify((int)cardListFilterSortSettingData3.FilterAnotherCutIn);
			allCheckBox.OnPointerClickAction = null;
			UIPartsCheckBox[] array = unitCheckBoxes;
			long num = 4L;
			int num2 = 4;
			while (num + -4L < array.Length)
			{
				UnitType unitType = CharacterUtility.FilterTypeToUnitType((CardList.FilterUnit)(num2 + -3));
				int index = num2 + -4;
				UnitType unitType2 = unitType;
				unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = null;
				global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> unitCharacters = CharacterUtility.GetUnitCharacters(unitType2);
				unitCheckBoxes[(nint)(num + -4L)].Check = unitCharacters.Any((MasterGameCharacter character) => !data.UnCheckedCharacterIds.Contains(character.id));
				unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = () =>
				{
					CardListFilterDialog cardListFilterDialog = this;
					cardListFilterDialog.ChangeCheckSelectedUnit(cardListFilterDialog.unitCheckBoxes[index].Check, unitType2);
				};
				array = unitCheckBoxes;
				num++;
				num2++;
			}
			global::UnityEngine.RectTransform[] array2 = buttonsRoots;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array2.Length)
			{
				UIPartsCharacterIconAndCheckBox[] componentsInChildren = array2[(nint)num4].GetComponentsInChildren<UIPartsCharacterIconAndCheckBox>();
				if (componentsInChildren.Length >= 1)
				{
					long num5 = 0L;
					while (true)
					{
						UIPartsCharacterIconAndCheckBox child = componentsInChildren[(nint)num5];
						child.OnPointerClickAction = null;
						UIPartsCharacterIconAndCheckBox uIPartsCharacterIconAndCheckBox = child;
						characterCheckBoxDict[uIPartsCharacterIconAndCheckBox.CharacterId] = uIPartsCharacterIconAndCheckBox;
						int[] unCheckedCharacterIds = data.UnCheckedCharacterIds;
						child.Check = unCheckedCharacterIds.All((int characterId) => child.CharacterId != characterId);
						CardList.FilterUnit filterUnit = (CardList.FilterUnit)(num3 + 1);
						child.OnPointerClickAction = () =>
						{
							ChangeCheckSelectedCharacter(filterUnit);
						};
						if (num5 + 1L >= componentsInChildren.Length)
						{
							break;
						}
						num5++;
					}
				}
				array2 = buttonsRoots;
				num4 = (uint)(num3 + 1);
				num3++;
			}
			SetRarityFilterType();
			SetupSkillFilterType();
			SetupFilterCostume();
			allCheckBox.Check = characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
			allCheckBox.OnPointerClickAction = () =>
			{
				ChangeCheckSelectedAll(allCheckBox.Check);
			};
			filterUnitGroup.OnSelectedIndexChanged = OnFilterUnitSelectedIndexChanged;
			filterAttributeGroup.OnSelectedIndexChanged = OnFilterAttributeSelectedIndexChanged;
			filterEpisodeGroup.OnSelectedIndexChanged = OnFilterEpisodeSelectedIndexChanged;
			filterAnotherCutInGroup.OnSelectedIndexChanged = OnFilterAnotherCutInSelectedIndexChanged;
		}

		private void SetupView()
		{
			ViewData viewData = _viewData;
			filterUnitGroupRoot.SetActive(!viewData.IsFixedUnitType);
		}

		private void InitializeComponent()
		{
			SetupCharacterList();
			SetupUnits();
			SetRarityFilterType();
			SetupSkillFilterType();
			SetupFilterCostume();
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData = data;
			_filterCostumeGroupRoot.SetActive(cardListFilterSortSettingData.IsUseFilterCostume);
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData2 = data;
			filterUnitGroup.SetSelectedIndexWithoutNotify((int)cardListFilterSortSettingData2.FilterUnit);
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData3 = data;
			filterAttributeGroup.SetSelectedIndexWithoutNotify((int)cardListFilterSortSettingData3.FilterAttribute);
			CardList.FilterEpisode filterEpisode = data.FilterEpisode;
			filterEpisodeGroup.SetSelectedIndexWithoutNotify(filterEpisode.GetDisplayIndex());
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData4 = data;
			filterAnotherCutInGroup.SetSelectedIndexWithoutNotify((int)cardListFilterSortSettingData4.FilterAnotherCutIn);
			scrollRectFilter.content.anchoredPosition = global::UnityEngine.Vector2.zero;
			SetupView();
		}

		protected override void OnClickOK()
		{
			data.UnCheckedFilterRarityTypes = GetUnCheckedFilterRarityTypes();
			data.UnCheckedFilterSkillTypes = GetUnCheckedFilterSkillTypes();
			data.FilterCostumeTypes = GetFilterCostumeTypes();
			data.UnCheckedCharacterIds = GetUnCheckedCharacterIds();
			base.OnClickOK();
		}

		private void OnFilterUnitSelectedIndexChanged(int index)
		{
			if (global::System.Enum.TryParse<CardList.FilterUnit>(filterUnitGroup.SelectedToggle.name, out var result))
			{
				data.FilterUnit = result;
				SetupUnits();
				return;
			}
			object[] array = new object[1];
			string text = filterUnitGroup.SelectedToggle.name;
			if (text != null)
			{
				array[0] = text;
				global::CP.LogUtility.LogError("不明なフィルター（ユニット） name.{0}", array);
			}
			else
			{
				array[0] = text;
				global::CP.LogUtility.LogError("不明なフィルター（ユニット） name.{0}", array);
			}
		}

		private void SetupUnits()
		{
			CardList.FilterUnit filterUnit = data.FilterUnit;
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> item in unitCheckBoxDict)
			{
				if (filterUnit switch
				{
					CardList.FilterUnit.Unit1 => 4, 
					CardList.FilterUnit.Unit4 => 1, 
					_ => (int)filterUnit, 
				} != (int)item.Key)
				{
					int num;
					if (filterUnit == CardList.FilterUnit.Unit1)
					{
						num = 4;
					}
					else
					{
						if (filterUnit == CardList.FilterUnit.Unit4)
						{
							goto IL_011e;
						}
						num = (int)filterUnit;
					}
					if (num != 0)
					{
						goto IL_011e;
					}
				}
				goto IL_017f;
				IL_011e:
				if (item.Key != CardList.FilterUnit.Unit6)
				{
					item.Value.transform.parent.gameObject.SetActive(value: false);
					continue;
				}
				IL_017f:
				if (item.Value.transform.parent.gameObject.activeSelf)
				{
					continue;
				}
				item.Value.transform.parent.gameObject.SetActive(value: true);
				UnitType unitType = CharacterUtility.FilterTypeToUnitType(item.Key);
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item2 in characterCheckBoxDict)
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(item2.Key).UnitType == unitType)
					{
						item2.Value.Check = true;
					}
				}
				item.Value.Check = true;
			}
			allCheckBox.Check = characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(memberListGroup.GetComponent<global::UnityEngine.RectTransform>());
		}

		private void OnFilterAttributeSelectedIndexChanged(int index)
		{
			switch (filterAttributeGroup.SelectedToggle.name)
			{
			case "All":
				data.FilterAttribute = CardList.FilterAttribute.All;
				return;
			case "Attribute1":
				data.FilterAttribute = CardList.FilterAttribute.Attribute1;
				return;
			case "Attribute2":
				data.FilterAttribute = CardList.FilterAttribute.Attribute2;
				return;
			case "Attribute3":
				data.FilterAttribute = CardList.FilterAttribute.Attribute3;
				return;
			case "Attribute4":
				data.FilterAttribute = CardList.FilterAttribute.Attribute4;
				return;
			case "Attribute5":
				data.FilterAttribute = CardList.FilterAttribute.Attribute5;
				return;
			}
			object[] array = new object[1];
			string text = filterAttributeGroup.SelectedToggle.name;
			if (text != null)
			{
				array[0] = text;
				global::CP.LogUtility.LogError("不明なフィルター（属性） name.{0}", array);
			}
			else
			{
				array[0] = text;
				global::CP.LogUtility.LogError("不明なフィルター（属性） name.{0}", array);
			}
		}

		private void OnFilterEpisodeSelectedIndexChanged(int index)
		{
			switch (filterEpisodeGroup.SelectedToggle.name)
			{
			case "All":
				data.FilterEpisode = CardList.FilterEpisode.All;
				return;
			case "LastUnread":
				data.FilterEpisode = CardList.FilterEpisode.LastUnread;
				return;
			case "Unread":
				data.FilterEpisode = CardList.FilterEpisode.Unread;
				return;
			case "AlreadyRead":
				data.FilterEpisode = CardList.FilterEpisode.AlreadyRead;
				return;
			case "Skip":
				data.FilterEpisode = CardList.FilterEpisode.SkipOrFast;
				return;
			}
			object[] array = new object[1];
			string text = filterEpisodeGroup.SelectedToggle.name;
			if (text != null)
			{
				array[0] = text;
				global::CP.LogUtility.LogError("不明なフィルター（エピソード） name.{0}", array);
			}
			else
			{
				array[0] = text;
				global::CP.LogUtility.LogError("不明なフィルター（エピソード） name.{0}", array);
			}
		}

		private void OnFilterAnotherCutInSelectedIndexChanged(int index)
		{
			data.FilterAnotherCutIn = (CardList.FilterAnotherCutIn)index;
		}

		private SkillFilterType[] OnFilterSkillSelectedIndexChanged(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.SkillFilterType> list = new global::System.Collections.Generic.List<global::Sekai.SkillFilterType>();
			UIPartsCheckBox[] array = skillFilterTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				if (array[(nint)num2].Check)
				{
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				list.Add((SkillFilterType)(num + 1));
				array = skillFilterTypeCheckBoxes;
				num2 = (uint)(num + 1);
				num++;
			}
			return list.ToArray();
		}

		private void ChangeCheckSelectedAll(bool check)
		{
			allCheckBox.Check = check;
			UIPartsCheckBox[] array = unitCheckBoxes;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox>.Enumerator enumerator;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].Check = check;
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				enumerator = characterCheckBoxDict.GetEnumerator();
			}
			else
			{
				enumerator = characterCheckBoxDict.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.Check = check;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void ChangeCheckSelectedUnit(bool check, UnitType unit)
		{
			foreach (UIPartsCharacterIconAndCheckBox value in characterCheckBoxDict.Values)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(value.CharacterId).UnitType == unit)
				{
					value.Check = check;
				}
			}
			allCheckBox.Check = characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
		}

		private void ChangeCheckSelectedCharacter(CardList.FilterUnit filterUnit)
		{
			UnitType unitType = CharacterUtility.FilterTypeToUnitType(filterUnit);
			unitCheckBoxDict[filterUnit].Check = characterCheckBoxDict.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(v.Key).UnitType == unitType);
			allCheckBox.Check = characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
		}

		private CardRarityFilterType[] GetUnCheckedFilterRarityTypes()
		{
			global::System.Collections.Generic.List<global::Sekai.CardRarityFilterType> list = new global::System.Collections.Generic.List<global::Sekai.CardRarityFilterType>();
			UIPartsCheckBox[] array = rarityTypeCheckBoxies;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				if (!array[(nint)num2].Check)
				{
					list.Add((CardRarityFilterType)num);
					array = rarityTypeCheckBoxies;
				}
				num++;
				num2++;
			}
			return list.ToArray();
		}

		private SkillFilterType[] GetUnCheckedFilterSkillTypes()
		{
			global::System.Collections.Generic.List<global::Sekai.SkillFilterType> list = new global::System.Collections.Generic.List<global::Sekai.SkillFilterType>();
			UIPartsCheckBox[] array = skillFilterTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				if (array[(nint)num2].Check)
				{
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				list.Add((SkillFilterType)(num + 1));
				array = skillFilterTypeCheckBoxes;
				num2 = (uint)(num + 1);
				num++;
			}
			return list.ToArray();
		}

		private CardList.FilterCostumeType[] GetFilterCostumeTypes()
		{
			global::System.Collections.Generic.List<global::Sekai.CardList.FilterCostumeType> list = new global::System.Collections.Generic.List<global::Sekai.CardList.FilterCostumeType>();
			UIPartsCheckBox[] filterCostumeCheckBoxes = _filterCostumeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < filterCostumeCheckBoxes.Length)
			{
				if (filterCostumeCheckBoxes[(nint)num2].Check)
				{
					list.Add((CardList.FilterCostumeType)num);
					filterCostumeCheckBoxes = _filterCostumeCheckBoxes;
				}
				num++;
				num2++;
			}
			return list.ToArray();
		}

		public int[] GetUnCheckedCharacterIds()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (UIPartsCharacterIconAndCheckBox value in characterCheckBoxDict.Values)
			{
				if (!value.Check)
				{
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					list.Add(value.CharacterId);
				}
			}
			return list.ToArray();
		}

		private void SelectAll()
		{
			ViewData viewData = _viewData;
			data.FilterUnit = (viewData.IsFixedUnitType ? _viewData.FixedUnitType : CardList.FilterUnit.All);
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData = data;
			cardListFilterSortSettingData.FilterAttribute = CardList.FilterAttribute.All;
			cardListFilterSortSettingData.FilterEpisode = CardList.FilterEpisode.All;
			cardListFilterSortSettingData.UnCheckedFilterRarityTypes = global::System.Array.Empty<CardRarityFilterType>();
			data.UnCheckedFilterSkillTypes = global::System.Array.Empty<SkillFilterType>();
			data.FilterCostumeTypes = EnumUtility.GetValues<CardList.FilterCostumeType>();
			data.UnCheckedCharacterIds = global::System.Array.Empty<int>();
			data.FilterAnotherCutIn = CardList.FilterAnotherCutIn.All;
			UpdateList();
		}

		private void SelectEventBonus()
		{
			MasterEvent displayableMasterEvent = EventUtility.GetDisplayableMasterEvent();
			global::System.Collections.Generic.List<global::Sekai.MasterEventDeckBonus> bosnuses = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventDeckBonusList(displayableMasterEvent.id, isNarrowDown: false);
			int[] unCheckedCharacterIds = (from characterid in CharacterUtility.GetAllCharacterIds()
				where !bosnuses.Any((MasterEventDeckBonus bonus) => bonus.gameCharacterUnitId != 0 && characterid == bonus.CharacterId)
				select characterid).ToArray();
			CardAttributeType[] array = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventDeckBonuses(displayableMasterEvent.id)
				select x.AttributeType).Distinct().Take(2).ToArray();
			bool flag = array.Length != 1 || array[0] == CardAttributeType.undefined;
			ViewData viewData = _viewData;
			data.FilterUnit = (viewData.IsFixedUnitType ? _viewData.FixedUnitType : CardList.FilterUnit.All);
			global::Sekai.UI.CardListFilterSortSettingData cardListFilterSortSettingData = data;
			cardListFilterSortSettingData.FilterAttribute = (CardList.FilterAttribute)((!flag) ? array[0] : CardAttributeType.undefined);
			cardListFilterSortSettingData.FilterEpisode = CardList.FilterEpisode.All;
			cardListFilterSortSettingData.UnCheckedFilterRarityTypes = global::System.Array.Empty<CardRarityFilterType>();
			data.UnCheckedFilterSkillTypes = global::System.Array.Empty<SkillFilterType>();
			data.FilterCostumeTypes = EnumUtility.GetValues<CardList.FilterCostumeType>();
			data.UnCheckedCharacterIds = unCheckedCharacterIds;
			data.FilterAnotherCutIn = CardList.FilterAnotherCutIn.All;
			UpdateList();
		}
	}
}
