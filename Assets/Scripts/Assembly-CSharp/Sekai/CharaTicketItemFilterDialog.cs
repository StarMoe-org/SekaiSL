using System;
using System.Collections.Generic;
using MessagePack;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CharaTicketItemFilterDialog : Common2ButtonDialog
	{
		public enum FilterAlreadyHave
		{
			All,
			OnlyNotHave
		}

		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class SettingData
		{
			[global::MessagePack.KeyAttribute("FilterUnit")]
			public CardList.FilterUnit FilterUnit;

			[global::MessagePack.KeyAttribute("FilterAttribute")]
			public CardList.FilterAttribute FilterAttribute;

			[global::MessagePack.KeyAttribute("FilterAlreadyHaveChara")]
			public FilterAlreadyHave FilterAlreadyHaveChara;

			[global::MessagePack.KeyAttribute("FilterCostumes")]
			public CardList.FilterCostumeType[] FilterCostumes = EnumUtility.GetValues<CardList.FilterCostumeType>();

			[global::MessagePack.KeyAttribute("FilterType")]
			public CardList.FilterType FilterType;

			[global::MessagePack.KeyAttribute("SortOrderByAsc")]
			public bool SortOrderByAsc;

			[global::MessagePack.IgnoreMemberAttribute]
			public bool IsFiltered
			{
				get
				{
					if (FilterUnit == CardList.FilterUnit.All)
					{
						if (FilterAttribute != CardList.FilterAttribute.All)
						{
							return true;
						}
						if (FilterAlreadyHaveChara != FilterAlreadyHave.All)
						{
							return true;
						}
						if (FilterType != CardList.FilterType.All)
						{
							return true;
						}
						CardList.FilterCostumeType[] filterCostumes = FilterCostumes;
						if (filterCostumes == null)
						{
							throw new global::System.NullReferenceException();
						}
						CardList.FilterCostumeType[] values = EnumUtility.GetValues<CardList.FilterCostumeType>();
						return filterCostumes.Length != values.Length;
					}
					return true;
				}
			}

			public SettingData Copy()
			{
				SettingData settingData = new SettingData();
				CardList.FilterUnit filterUnit = FilterUnit;
				CardList.FilterAttribute filterAttribute = FilterAttribute;
				settingData.FilterUnit = filterUnit;
				settingData.FilterAttribute = filterAttribute;
				settingData.FilterAlreadyHaveChara = FilterAlreadyHaveChara;
				settingData.FilterType = FilterType;
				settingData.FilterCostumes = FilterCostumes;
				settingData.SortOrderByAsc = SortOrderByAsc;
				return settingData;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup filterUnitToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup filterAttributeToggleGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup filterAlreadyHaveToggleGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] _filterCostumeCheckBoxes;

		public SettingData Setting { get; private set; }

		public void Setup(SettingData filterSetting)
		{
			Setting = filterSetting;
			InitializeFilteringToggleGroup();
			filterUnitToggleGroup.OnSelectedIndexChanged = OnFilterUnitSelectedIndexChanged;
			filterAttributeToggleGroup.OnSelectedIndexChanged = OnFilterAttributeSelectedIndexChanged;
			filterAlreadyHaveToggleGroup.OnSelectedIndexChanged = OnFilterAlreadyHaveSelectedIndexChanged;
		}

		private void InitializeFilteringToggleGroup()
		{
			SettingData settingData = Setting;
			filterUnitToggleGroup.SelectedIndex = (int)settingData.FilterUnit;
			SettingData settingData2 = Setting;
			filterAttributeToggleGroup.SelectedIndex = (int)settingData2.FilterAttribute;
			SettingData settingData3 = Setting;
			filterAlreadyHaveToggleGroup.SelectedIndex = (int)settingData3.FilterAlreadyHaveChara;
			SetupFilterCostume(Setting.FilterCostumes);
		}

		private void SetupFilterCostume(CardList.FilterCostumeType[] filterCostumes)
		{
			int i = 0;
			UIPartsCheckBox[] filterCostumeCheckBoxes = _filterCostumeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= filterCostumeCheckBoxes.Length)
				{
					return;
				}
				UIPartsCheckBox uIPartsCheckBox = filterCostumeCheckBoxes[(nint)num2];
				uIPartsCheckBox.Check = filterCostumes.Any((CardList.FilterCostumeType type) => i == (int)type);
				global::System.Delegate obj = global::System.Delegate.Combine(uIPartsCheckBox.OnCheckValueChanged, (global::System.Action<bool>)((bool _) =>
				{
					OnFilterCostumeCheckValueChanged();
				}));
				global::System.Action<bool> action;
				if (obj is not null)
				{
					action = obj as global::System.Action<bool>;
					if (action == null)
					{
						break;
					}
				}
				else
				{
					action = null;
				}
				uIPartsCheckBox.OnCheckValueChanged = action;
				int num3 = i;
				i = num3 + 1;
				filterCostumeCheckBoxes = _filterCostumeCheckBoxes;
				num = num3 + 1;
				num2 = (uint)(num3 + 1);
			}
			throw new global::System.InvalidCastException();
		}

		private void OnFilterCostumeCheckValueChanged()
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
			Setting.FilterCostumes = list.ToArray();
		}

		private void OnFilterUnitSelectedIndexChanged(int index)
		{
			Setting.FilterUnit = (CardList.FilterUnit)index;
		}

		private void OnFilterAttributeSelectedIndexChanged(int index)
		{
			Setting.FilterAttribute = (CardList.FilterAttribute)index;
		}

		private void OnFilterAlreadyHaveSelectedIndexChanged(int index)
		{
			Setting.FilterAlreadyHaveChara = (FilterAlreadyHave)index;
		}
	}
}
