using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.UI;

namespace Sekai
{
	public class GrowthCardSelectCardList : CardList
	{
		public CardGrowthType Type { get; set; }

		protected override global::System.Collections.Generic.List<global::Sekai.CardList.CellData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> sortList)
		{
			CardGrowthType cardGrowthType = Type;
			if ((uint)cardGrowthType > 3u)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Collections.Generic.List<global::Sekai.CardList.CellData> list = sortList.FindAll(cardGrowthType switch
			{
				CardGrowthType.SkillPractice => (global::System.Predicate<global::Sekai.CardList.CellData>)((CellData x) => x.IsSkillLvMax), 
				CardGrowthType.MasterLesson => (CellData x) => x.IsMasterLvMax, 
				CardGrowthType.SpecialTraining => (CellData x) => x.ViewData.IsTraining, 
				_ => (CellData x) => x.IsCardLvMax, 
			});
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					bool flag = sortList.Remove(list[num]);
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.CardList.CellData> list2;
			switch (sortOrderBy)
			{
			default:
				list2 = sortList;
				break;
			case SortOrderBy.Asc:
				list2 = GetSortListOrderBy(sortList);
				list = GetSortListOrderBy(list);
				break;
			case SortOrderBy.Desc:
				list2 = GetSortListOrderByDescending(sortList);
				list = GetSortListOrderByDescending(list);
				break;
			}
			list2.AddRange(list);
			return list2;
		}

		protected override global::System.Collections.Generic.List<global::Sekai.CardList.CellData> GetFilteredCellDataList(CellData[] cellDatas)
		{
			CellData.EpisodeState[] filteredEpisodeStates = GetFilteredEpisodeStates();
			CardRarityFilterType[] unCheckedFilterRarityTypes = base.unCheckedFilterRarityTypes;
			SkillFilterType[] unCheckedFilterSkillTypes = base.unCheckedFilterSkillTypes;
			FilterCostumeType[] filterCostumes = GetFilterCostumeTypes();
			bool isAllUnit = filterUnit == FilterUnit.All;
			bool isAllAttribute = filterAttribute == FilterAttribute.All;
			return Type switch
			{
				CardGrowthType.Practice => cellDatas.Where((CellData d) =>
				{
					if (!isAllUnit)
					{
						byte unit = d.Unit;
						if (filterUnit != (FilterUnit)unit)
						{
							byte subUnit = d.SubUnit;
							if (filterUnit != (FilterUnit)subUnit)
							{
								return false;
							}
						}
					}
					if (!isAllAttribute)
					{
						CardThumbnailViewDataBase viewData = d.ViewData;
						GrowthCardSelectCardList growthCardSelectCardList = this;
						byte attribute = viewData.Attribute;
						if (growthCardSelectCardList.filterAttribute != (FilterAttribute)attribute)
						{
							return false;
						}
					}
					if ((filteredEpisodeStates.Contains(d.EpisodeReadState) || (filteredEpisodeStates.Contains(CellData.EpisodeState.SkipOrFast) && d.IsSkipped)) && (unCheckedFilterRarityTypes.IsNullOrEmpty() || !unCheckedFilterRarityTypes.Contains(d.RarityFilterType)) && (unCheckedFilterSkillTypes.IsNullOrEmpty() || !d.SkillFilterTypes.Any((SkillFilterType filterType) => unCheckedFilterSkillTypes.Contains(filterType))))
					{
						CardThumbnailViewDataBase viewData2 = d.ViewData;
						if (IsCostumeFilteringTarget(viewData2.CardId, filterCostumes) && (unCheckedCharacterIds.IsNullOrEmpty() || !unCheckedCharacterIds.Contains(d.MasterCharacter.id)))
						{
							switch (filterAnotherCutIn)
							{
							case FilterAnotherCutIn.AnotherCutIn:
								return d.HasAnother3dmvCutin;
							case FilterAnotherCutIn.All:
								return true;
							}
						}
					}
					return false;
				}).ToList(), 
				CardGrowthType.SpecialTraining => cellDatas.Where((CellData d) =>
				{
					if (!isAllUnit)
					{
						byte unit = d.Unit;
						if (filterUnit != (FilterUnit)unit)
						{
							byte subUnit = d.SubUnit;
							if (filterUnit != (FilterUnit)subUnit)
							{
								return false;
							}
						}
					}
					if (d.ViewData.MasterCardRarity.ValidSpecialTraining)
					{
						if (!isAllAttribute)
						{
							CardThumbnailViewDataBase viewData = d.ViewData;
							GrowthCardSelectCardList growthCardSelectCardList = this;
							byte attribute = viewData.Attribute;
							if (growthCardSelectCardList.filterAttribute != (FilterAttribute)attribute)
							{
								return false;
							}
						}
						if ((filteredEpisodeStates.Contains(d.EpisodeReadState) || (filteredEpisodeStates.Contains(CellData.EpisodeState.SkipOrFast) && d.IsSkipped)) && (unCheckedFilterRarityTypes.IsNullOrEmpty() || !unCheckedFilterRarityTypes.Contains(d.RarityFilterType)) && (unCheckedFilterSkillTypes.IsNullOrEmpty() || !d.SkillFilterTypes.Any((SkillFilterType filterType) => unCheckedFilterSkillTypes.Contains(filterType))))
						{
							CardThumbnailViewDataBase viewData2 = d.ViewData;
							if (IsCostumeFilteringTarget(viewData2.CardId, filterCostumes) && (unCheckedCharacterIds.IsNullOrEmpty() || !unCheckedCharacterIds.Contains(d.MasterCharacter.id)))
							{
								switch (filterAnotherCutIn)
								{
								case FilterAnotherCutIn.AnotherCutIn:
									return d.HasAnother3dmvCutin;
								case FilterAnotherCutIn.All:
									return true;
								}
							}
						}
					}
					return false;
				}).ToList(), 
				CardGrowthType.MasterLesson => cellDatas.Where((CellData d) =>
				{
					if (!isAllUnit)
					{
						byte unit = d.Unit;
						if (filterUnit != (FilterUnit)unit)
						{
							byte subUnit = d.SubUnit;
							if (filterUnit != (FilterUnit)subUnit)
							{
								return false;
							}
						}
					}
					if (!isAllAttribute)
					{
						CardThumbnailViewDataBase viewData = d.ViewData;
						GrowthCardSelectCardList growthCardSelectCardList = this;
						byte attribute = viewData.Attribute;
						if (growthCardSelectCardList.filterAttribute != (FilterAttribute)attribute)
						{
							return false;
						}
					}
					if ((filteredEpisodeStates.Contains(d.EpisodeReadState) || (filteredEpisodeStates.Contains(CellData.EpisodeState.SkipOrFast) && d.IsSkipped)) && (unCheckedFilterRarityTypes.IsNullOrEmpty() || !unCheckedFilterRarityTypes.Contains(d.RarityFilterType)) && (unCheckedFilterSkillTypes.IsNullOrEmpty() || !d.SkillFilterTypes.Any((SkillFilterType filterType) => unCheckedFilterSkillTypes.Contains(filterType))))
					{
						CardThumbnailViewDataBase viewData2 = d.ViewData;
						if (IsCostumeFilteringTarget(viewData2.CardId, filterCostumes) && (unCheckedCharacterIds.IsNullOrEmpty() || !unCheckedCharacterIds.Contains(d.MasterCharacter.id)))
						{
							switch (filterAnotherCutIn)
							{
							case FilterAnotherCutIn.AnotherCutIn:
								return d.HasAnother3dmvCutin;
							case FilterAnotherCutIn.All:
								return true;
							}
						}
					}
					return false;
				}).ToList(), 
				_ => cellDatas.Where((CellData d) =>
				{
					if (!isAllUnit)
					{
						byte unit = d.Unit;
						if (filterUnit != (FilterUnit)unit)
						{
							byte subUnit = d.SubUnit;
							if (filterUnit != (FilterUnit)subUnit)
							{
								return false;
							}
						}
					}
					if (!isAllAttribute)
					{
						CardThumbnailViewDataBase viewData = d.ViewData;
						GrowthCardSelectCardList growthCardSelectCardList = this;
						byte attribute = viewData.Attribute;
						if (growthCardSelectCardList.filterAttribute != (FilterAttribute)attribute)
						{
							return false;
						}
					}
					if ((filteredEpisodeStates.Contains(d.EpisodeReadState) || (filteredEpisodeStates.Contains(CellData.EpisodeState.SkipOrFast) && d.IsSkipped)) && (unCheckedFilterRarityTypes.IsNullOrEmpty() || !unCheckedFilterRarityTypes.Contains(d.RarityFilterType)) && (unCheckedFilterSkillTypes.IsNullOrEmpty() || !d.SkillFilterTypes.Any((SkillFilterType filterType) => unCheckedFilterSkillTypes.Contains(filterType))))
					{
						CardThumbnailViewDataBase viewData2 = d.ViewData;
						if (IsCostumeFilteringTarget(viewData2.CardId, filterCostumes) && (unCheckedCharacterIds.IsNullOrEmpty() || !unCheckedCharacterIds.Contains(d.MasterCharacter.id)))
						{
							switch (filterAnotherCutIn)
							{
							case FilterAnotherCutIn.AnotherCutIn:
								return d.HasAnother3dmvCutin;
							case FilterAnotherCutIn.All:
								return true;
							}
						}
					}
					return false;
				}).ToList(), 
			};
		}

		protected override void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			global::Sekai.UI.CardListCell cell;
			if (item is not null)
			{
				if (!(item is global::Sekai.UI.CardListCell))
				{
					throw new global::System.InvalidCastException();
				}
				cell = item as global::Sekai.UI.CardListCell;
			}
			else
			{
				cell = null;
			}
			global::Sekai.UI.CardListCell cardListCell = item as global::Sekai.UI.CardListCell;
			CardGrowthType cardGrowthType = Type;
			if ((uint)cardGrowthType <= 3u)
			{
				bool showsMaxLevelText;
				string maxLevelTextKey;
				switch (cardGrowthType)
				{
				case CardGrowthType.SkillPractice:
				{
					global::Sekai.UI.CardListCell cardListCell7 = cell;
					CardThumbnailViewDataBase cardThumbnailViewDataBase3 = cellDataList[cardListCell7.CurrentIndex];
					global::Sekai.UI.CardListCell cardListCell8 = cell;
					global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list2 = cellDataList;
					int currentIndex2 = cardListCell8.CurrentIndex;
					int lv = cardThumbnailViewDataBase3.SkillLv;
					int num = CardUtility.GetSkillLvMax(list2[currentIndex2].MasterCard);
					showsMaxLevelText = lv >= num;
					maxLevelTextKey = "WORD_MAX";
					break;
				}
				case CardGrowthType.MasterLesson:
				{
					MasterMasterLesson[] source = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMasterLesson().Where((MasterMasterLesson x) =>
						{
							CardRarityType cardRarityType = x.CardRarityType;
							GrowthCardSelectCardList growthCardSelectCardList = this;
							global::Sekai.UI.CardListCell cardListCell10 = cell;
							return cardRarityType == growthCardSelectCardList.cellDataList[cardListCell10.CurrentIndex].MasterCardRarity.Type;
						})
						orderby x.masterRank
						select x).ToArray();
					global::Sekai.UI.CardListCell cardListCell6 = cell;
					int lv = cellDataList[cardListCell6.CurrentIndex].MasterLv;
					int num = source.Count();
					showsMaxLevelText = lv >= num;
					maxLevelTextKey = "WORD_MAX";
					break;
				}
				case CardGrowthType.SpecialTraining:
				{
					global::Sekai.UI.CardListCell cardListCell5 = cell;
					bool isTraining = cellDataList[cardListCell5.CurrentIndex].IsTraining;
					showsMaxLevelText = isTraining;
					maxLevelTextKey = "WORD_SPECIAL_TRAINING_LEVEL_MAX";
					break;
				}
				default:
				{
					global::Sekai.UI.CardListCell cardListCell2 = cell;
					CardThumbnailViewDataBase cardThumbnailViewDataBase = cellDataList[cardListCell2.CurrentIndex];
					global::Sekai.UI.CardListCell cardListCell3 = cell;
					global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
					int currentIndex = cardListCell3.CurrentIndex;
					int lv = cardThumbnailViewDataBase.Lv;
					CardThumbnailViewDataBase cardThumbnailViewDataBase2 = list[currentIndex];
					global::Sekai.UI.CardListCell cardListCell4 = cell;
					int num = CardUtility.GetCardLvMax(cardThumbnailViewDataBase2.MasterCard, cellDataList[cardListCell4.CurrentIndex].IsTraining);
					showsMaxLevelText = lv >= num;
					maxLevelTextKey = "WORD_MAX";
					break;
				}
				}
				global::Sekai.UI.CardListCell cardListCell9 = cell;
				cardListCell9.SetupSpecialTraining(cellDataList[cardListCell9.CurrentIndex], OnClickCell, OnLongPressCell, maxLevelTextKey, showsMaxLevelText);
				return;
			}
			throw new global::System.Exception($"unknown type : {cardGrowthType}");
		}
	}
}
