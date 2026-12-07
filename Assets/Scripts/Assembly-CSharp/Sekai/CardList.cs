using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.UI.Interface;
using UnityEngine;

namespace Sekai
{
	public class CardList : global::UnityEngine.MonoBehaviour
	{
		public enum FilterUnit
		{
			All,
			Unit1,
			Unit2,
			Unit3,
			Unit4,
			Unit5,
			Unit6
		}

		public enum FilterAttribute
		{
			All,
			Attribute1,
			Attribute2,
			Attribute3,
			Attribute4,
			Attribute5
		}

		public enum FilterEpisode
		{
			All,
			Unread,
			FirstUnread,
			LastUnread,
			AlreadyRead,
			SkipOrFast
		}

		public enum FilterAnotherCutIn
		{
			All,
			AnotherCutIn
		}

		public enum FilterType
		{
			All,
			ColorfulLimited,
			BloomLimited,
			Normal,
			Fixed
		}

		public enum FilterCostumeType
		{
			CostumeAndAccessory,
			HairStyle,
			WithoutCostume
		}

		public enum SortKey
		{
			Get,
			TotalPower,
			Rarity,
			Level,
			SkillLevel,
			MasterRank,
			EventBonus,
			SkillEffect,
			EventSupportBonus
		}

		public class CellData
		{
			public enum EpisodeState
			{
				None,
				Unread,
				FirstUnread,
				LastUnread,
				AlreadyRead,
				SkipOrFast
			}

			public CardThumbnailViewDataBase ViewData { get; set; }

			public MasterGameCharacter MasterCharacter => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(ViewData.MasterCard.characterId);

			public byte Unit => CardUtility.ConvertUnitByte(MasterCharacter.unit);

			public byte SubUnit => CardUtility.ConvertUnitByte(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(ViewData.CardId).supportUnit);

			public EpisodeState EpisodeReadState { get; set; }

			public bool IsSkipped { get; set; }

			public CardRarityFilterType RarityFilterType { get; set; }

			public SkillFilterType[] SkillFilterTypes { get; set; }

			public long CreatedAtDate { get; set; }

			public bool IsCardLvMax
			{
				get
				{
					CardThumbnailViewDataBase cardThumbnailViewDataBase = ViewData;
					UserCard userCard = cardThumbnailViewDataBase.UserCard;
					return CardUtility.IsCardLvMax(userCard, cardThumbnailViewDataBase.MasterCard, userCard.DoneSpecialTraining);
				}
			}

			public bool IsSkillLvMax
			{
				get
				{
					CardThumbnailViewDataBase cardThumbnailViewDataBase = ViewData;
					return CardUtility.IsSkillLvMax(cardThumbnailViewDataBase.UserCard, cardThumbnailViewDataBase.MasterCard);
				}
			}

			public bool IsMasterLvMax
			{
				get
				{
					CardThumbnailViewDataBase cardThumbnailViewDataBase = ViewData;
					return CardUtility.IsMasterLvMax(cardThumbnailViewDataBase.UserCard, cardThumbnailViewDataBase.MasterCard);
				}
			}

			public bool HasAnother3dmvCutin
			{
				get
				{
					global::System.Collections.Generic.IEnumerable<global::Sekai.MasterAnother3dmvCutIn> masterAnother3dmvCutIns = ViewData.MasterAnother3dmvCutIns;
					if (masterAnother3dmvCutIns == null)
					{
						return false;
					}
					return masterAnother3dmvCutIns.Count() > 0;
				}
			}

			public CellData(CardThumbnailViewDataBase viewData, EpisodeState episodeReadState, CardRarityFilterType rarityFilterType, SkillFilterType[] skillFilterTypes, long craetedAtDate, bool isSkipped)
			{
				ViewData = viewData;
				SkillFilterTypes = skillFilterTypes;
				EpisodeReadState = episodeReadState;
				RarityFilterType = rarityFilterType;
				CreatedAtDate = craetedAtDate;
				IsSkipped = isSkipped;
			}

			public CellData(CellData data)
			{
				ViewData = new CardThumbnailViewDataBase(data.ViewData.UserCard);
				EpisodeReadState = data.EpisodeReadState;
				CreatedAtDate = data.CreatedAtDate;
				IsSkipped = data.IsSkipped;
			}

			public CellData(UserCard userCard)
			{
				ViewData = new CardThumbnailViewDataBase(userCard);
				CardThumbnailViewDataBase cardThumbnailViewDataBase = ViewData;
				if (cardThumbnailViewDataBase.UserCard != null)
				{
					MasterCard masterCard = cardThumbnailViewDataBase.MasterCard;
					if (masterCard != null)
					{
						UserCardEpisode[] episodes = userCard.episodes;
						
						if (episodes != null)
						{
							if (episodes.Length != 2)
							{
								object[] array = new object[2] { userCard.cardId, null };
								object obj = userCard.episodes.Length;
								string formatMessage;
								if (obj != null)
								{
									array[1] = obj;
									formatMessage = "User Card episodes.Length is different. cardId.{0} episodes.Length.{1}";
								}
								else
								{
									array[1] = obj;
									formatMessage = "User Card episodes.Length is different. cardId.{0} episodes.Length.{1}";
								}
								global::CP.LogUtility.LogError(formatMessage, array);
								return;
							}
							UserCardEpisode userCardEpisode = episodes[0];
							if (userCardEpisode == null)
							{
								throw new global::System.NullReferenceException();
							}
							UserCardEpisode userCardEpisode2 = episodes[1];
							
							bool isNotSkipped = userCardEpisode2.isNotSkipped;
							
							
							
						}
						else
						{
							
						}
						RarityFilterType = masterCard.RarityFilterType;
						MasterSkill masterSkill = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(ViewData.MasterCard.skillId);
						MasterCard masterCard2 = ViewData.MasterCard;
						int skillFilterId = masterSkill.skillFilterId;
						SkillFilterType[] array2;
						if (!masterCard2.HasSpecialTrainingSkill)
						{
							array2 = new SkillFilterType[1] { (SkillFilterType)skillFilterId };
						}
						else
						{
							MasterSkill masterSkill2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSkill(ViewData.MasterCard.specialTrainingSkillId.Value);
							bool isIllustNormal = ViewData.IsIllustNormal;
							int num = masterSkill2.skillFilterId;
							array2 = new SkillFilterType[2];
							int num2 = array2.Length;
							if (isIllustNormal)
							{
								array2[0] = (SkillFilterType)skillFilterId;
								if (num2 == 1)
								{
									throw new global::System.IndexOutOfRangeException();
								}
							}
							else
							{
								array2[0] = (SkillFilterType)num;
								if (num2 == 1)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								num = skillFilterId;
							}
							array2[1] = (SkillFilterType)num;
						}
						SkillFilterTypes = array2;
						
						CreatedAtDate = userCard.createdAt;
					}
					else
					{
						object[] array = new object[1];
						object obj2 = ViewData.CardId;
						if (obj2 != null)
						{
							array[0] = obj2;
							global::CP.LogUtility.LogError("Not found Master Card. cardId.{0}", array);
						}
						else
						{
							array[0] = obj2;
							global::CP.LogUtility.LogError("Not found Master Card. cardId.{0}", array);
						}
					}
				}
				else
				{
					global::CP.LogUtility.LogError("Not found UserCard Card");
				}
			}
		}

		public class DisplaySettingsData
		{
			public FilterUnit FilterUnit { get; set; }

			public FilterAttribute FilterAttribute { get; set; }

			public FilterEpisode FilterEpisode { get; set; }

			public FilterType FilterType { get; set; }

			public SkillFilterType[] UnCheckedSkillFilterTypes { get; set; }

			public SortKey SortKey { get; set; }

			public bool SortOrderByAsc { get; set; }

			public int[] UnCheckedCharacterIds { get; set; }

			public DisplaySettingsData()
			{
				FilterUnit = FilterUnit.All;
				FilterAttribute = FilterAttribute.All;
				FilterEpisode = FilterEpisode.All;
				FilterType = FilterType.All;
				UnCheckedSkillFilterTypes = global::System.Array.Empty<SkillFilterType>();
				SortKey = SortKey.Get;
				SortOrderByAsc = false;
				UnCheckedCharacterIds = global::System.Array.Empty<int>();
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.CardList.CellData, global::Sekai.CardThumbnailViewDataBase> _003C_003E9__42_0;

			public static global::System.Func<global::Sekai.CardList.CellData, long> _003C_003E9__50_3;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__50_4;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__50_5;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__50_6;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__50_7;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__50_8;

			public static global::System.Func<global::Sekai.CardList.CellData, long> _003C_003E9__50_9;

			public static global::System.Func<global::Sekai.CardList.CellData, long> _003C_003E9__50_10;

			public static global::System.Func<global::Sekai.CardList.CellData, long> _003C_003E9__50_11;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__50_0;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__50_1;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__50_2;

			public static global::System.Func<global::Sekai.CardList.CellData, long> _003C_003E9__51_3;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__51_4;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__51_5;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__51_6;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__51_7;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__51_8;

			public static global::System.Func<global::Sekai.CardList.CellData, long> _003C_003E9__51_9;

			public static global::System.Func<global::Sekai.CardList.CellData, long> _003C_003E9__51_10;

			public static global::System.Func<global::Sekai.CardList.CellData, long> _003C_003E9__51_11;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__51_0;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__51_1;

			public static global::System.Func<global::Sekai.CardList.CellData, int> _003C_003E9__51_2;

			internal CardThumbnailViewDataBase _003CUpdateCellDataList_003Eb__42_0(CellData d)
			{
				return d.ViewData;
			}

			internal long _003CGetSortListOrderBy_003Eb__50_3(CellData d)
			{
				return d.CreatedAtDate;
			}

			internal int _003CGetSortListOrderBy_003Eb__50_4(CellData d)
			{
				return d.ViewData.Lv;
			}

			internal int _003CGetSortListOrderBy_003Eb__50_5(CellData d)
			{
				return CardUtility.GetRarityInfo(d.ViewData.MasterCard).seq;
			}

			internal int _003CGetSortListOrderBy_003Eb__50_6(CellData d)
			{
				return d.ViewData.TotalPower;
			}

			internal int _003CGetSortListOrderBy_003Eb__50_7(CellData d)
			{
				return d.ViewData.SkillLv;
			}

			internal int _003CGetSortListOrderBy_003Eb__50_8(CellData d)
			{
				return d.ViewData.MasterLv;
			}

			internal long _003CGetSortListOrderBy_003Eb__50_9(CellData d)
			{
				float eventBonus = d.ViewData.EventBonus;
				long result;
				if (eventBonus * 10f == float.PositiveInfinity)
				{
					result = long.MinValue;
				}
				else
				{
					float num = eventBonus * 10f;
					result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
				}
				return result;
			}

			internal long _003CGetSortListOrderBy_003Eb__50_10(CellData d)
			{
				decimal eventSupportBonus = d.ViewData.EventSupportBonus;
				decimal num = 0m;
				return (long)(eventSupportBonus * 10m);
			}

			internal long _003CGetSortListOrderBy_003Eb__50_11(CellData d)
			{
				return d.CreatedAtDate;
			}

			internal int _003CGetSortListOrderBy_003Eb__50_0(CellData cell)
			{
				return CardUtility.GetRarityInfo(cell.ViewData.MasterCard).seq;
			}

			internal int _003CGetSortListOrderBy_003Eb__50_1(CellData cell)
			{
				return cell.ViewData.CardId;
			}

			internal int _003CGetSortListOrderBy_003Eb__50_2(CellData cell)
			{
				CardThumbnailViewDataBase viewData = cell.ViewData;
				if (viewData != null)
				{
					if (!(viewData is global::Sekai.UI.CardListCell.ViewData))
					{
						return 1;
					}
					if ((viewData as global::Sekai.UI.CardListCell.ViewData).Type != global::Sekai.UI.CardListCell.ViewData.EditType.Nothing)
					{
						return 1;
					}
					return 0;
				}
				return 1;
			}

			internal long _003CGetSortListOrderByDescending_003Eb__51_3(CellData d)
			{
				return d.CreatedAtDate;
			}

			internal int _003CGetSortListOrderByDescending_003Eb__51_4(CellData d)
			{
				return d.ViewData.Lv;
			}

			internal int _003CGetSortListOrderByDescending_003Eb__51_5(CellData d)
			{
				return CardUtility.GetRarityInfo(d.ViewData.MasterCard).seq;
			}

			internal int _003CGetSortListOrderByDescending_003Eb__51_6(CellData d)
			{
				return d.ViewData.TotalPower;
			}

			internal int _003CGetSortListOrderByDescending_003Eb__51_7(CellData d)
			{
				return d.ViewData.SkillLv;
			}

			internal int _003CGetSortListOrderByDescending_003Eb__51_8(CellData d)
			{
				return d.ViewData.MasterLv;
			}

			internal long _003CGetSortListOrderByDescending_003Eb__51_9(CellData d)
			{
				float eventBonus = d.ViewData.EventBonus;
				long result;
				if (eventBonus * 10f == float.PositiveInfinity)
				{
					result = long.MinValue;
				}
				else
				{
					float num = eventBonus * 10f;
					result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
				}
				return result;
			}

			internal long _003CGetSortListOrderByDescending_003Eb__51_10(CellData d)
			{
				decimal eventSupportBonus = d.ViewData.EventSupportBonus;
				decimal num = 0m;
				return (long)(eventSupportBonus * 10m);
			}

			internal long _003CGetSortListOrderByDescending_003Eb__51_11(CellData d)
			{
				return d.CreatedAtDate;
			}

			internal int _003CGetSortListOrderByDescending_003Eb__51_0(CellData cell)
			{
				return CardUtility.GetRarityInfo(cell.ViewData.MasterCard).seq;
			}

			internal int _003CGetSortListOrderByDescending_003Eb__51_1(CellData cell)
			{
				return cell.ViewData.CardId;
			}

			internal int _003CGetSortListOrderByDescending_003Eb__51_2(CellData cell)
			{
				CardThumbnailViewDataBase viewData = cell.ViewData;
				if (viewData != null)
				{
					if (!(viewData is global::Sekai.UI.CardListCell.ViewData))
					{
						return 1;
					}
					if ((viewData as global::Sekai.UI.CardListCell.ViewData).Type != global::Sekai.UI.CardListCell.ViewData.EditType.Nothing)
					{
						return 1;
					}
					return 0;
				}
				return 1;
			}
		}

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.ListView listView;

		[global::UnityEngine.SerializeField]
		protected UIPartsSortOrder sortOrderButton;

		[global::UnityEngine.SerializeField]
		protected UIPartsFilterButton filterButton;

		[global::UnityEngine.SerializeField]
		private CardListSortDropdown sortDropdown;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh nothingText;

		[global::UnityEngine.SerializeField]
		private UIPartsMasterLevel masterLevelTweenReference;

		protected global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> cellDataList;

		protected CellData[] cellDatas;

		protected FilterUnit filterUnit;

		protected FilterAttribute filterAttribute;

		protected FilterEpisode filterEpisode;

		protected FilterAnotherCutIn filterAnotherCutIn;

		protected CardRarityFilterType[] unCheckedFilterRarityTypes;

		protected SkillFilterType[] unCheckedFilterSkillTypes;

		protected FilterCostumeType[] _filterCostumeTypes;

		protected bool _isUseFilterCostume;

		protected SortKey sortKey;

		protected int[] unCheckedCharacterIds;

		protected global::Sekai.UI.Interface.ICardListFilterSort filterDialog;

		protected SortOrderBy sortOrderBy = SortOrderBy.Desc;

		public global::System.Action<global::Sekai.SortOrderBy> OnChangeSortOrderBy;

		public global::System.Action<global::Sekai.UI.CardListFilterSortSettingData> OnFilterOKEvent;

		public global::System.Action<global::Sekai.CardThumbnailViewDataBase> OnClickCell;

		public global::System.Action<global::Sekai.CardThumbnailViewDataBase> OnLongPressCell;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private CardListFilterDialog.ViewData _filterDialogViewData;

		private int? _supportDeckCharacterId;

		private global::UnityEngine.Vector2 backupScrollPosition = global::UnityEngine.Vector2.zero;

		public global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> CellDataList => cellDataList;

		public void Initialize(CellData[] data, FilterUnit unit, FilterAttribute attribute, FilterEpisode episode, FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarity, SkillFilterType[] skills, SortKey key, SortOrderBy sortOrderBy, int[] characterIds, FilterCostumeType[] costumes = null, bool isUseFilterCostume = false, CardListFilterDialog.ViewData filterDialogViewData = null, int? supportDeckCharacterId = null)
		{
			cellDatas = data;
			filterUnit = unit;
			filterAttribute = attribute;
			filterEpisode = episode;
			filterAnotherCutIn = anotherCutIn;
			unCheckedFilterRarityTypes = ((rarity == null) ? global::System.Array.Empty<CardRarityFilterType>() : rarity);
			unCheckedFilterSkillTypes = ((skills == null) ? global::System.Array.Empty<SkillFilterType>() : skills);
			_filterCostumeTypes = ((costumes == null) ? EnumUtility.GetValues<FilterCostumeType>() : costumes);
			_isUseFilterCostume = isUseFilterCostume;
			unCheckedCharacterIds = ((characterIds == null) ? global::System.Array.Empty<int>() : characterIds);
			_filterDialogViewData = ((filterDialogViewData == null) ? new CardListFilterDialog.ViewData() : filterDialogViewData);
			_supportDeckCharacterId = supportDeckCharacterId;
			SetupSort((key == SortKey.EventBonus) ? (EventUtility.ExistsDisplayableEvent ? SortKey.EventBonus : SortKey.Get) : key);
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			this.sortOrderBy = sortOrderBy;
			if (list == null)
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase>();
			}
			UpdateSortOrderByDisplay();
			UpdateCellDataList();
			masterLevelTweenReference.SetupTween();
			this.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = this.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list2 = cellDataList;
			this.listView.CreateViewItem(list2.Count);
			ResetListViewContentPosition();
			float x = backupScrollPosition.x;
			if (x != 0f || backupScrollPosition.y != 0f)
			{
				global::Sekai.UI.ListView listView2 = this.listView;
				float y = backupScrollPosition.y;
				listView2.SetContentPosition(new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				});
				backupScrollPosition = global::UnityEngine.Vector2.zero;
			}
			NothingMessage();
		}

		private void SetupSort(SortKey key)
		{
			sortKey = key;
			sortDropdown.Setup(filterUnit, filterAttribute, filterEpisode, unCheckedFilterRarityTypes, unCheckedFilterSkillTypes, unCheckedCharacterIds: unCheckedCharacterIds, onCallback: OnSortCallBack, costumes: _filterCostumeTypes, sortKey: key, shouldShowEventSupportBonus: ((int?)_supportDeckCharacterId).HasValue);
		}

		public async global::Cysharp.Threading.Tasks.UniTask InitializeAsync(CellData[] data, FilterUnit unit, FilterAttribute attribute, FilterEpisode episode, FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, SortKey key, SortOrderBy sortOrderBy, int[] characterIds, int frameCount, global::System.Threading.CancellationToken ctx, FilterCostumeType[] costumes = null, bool isUseFilterCostume = false)
		{
			cellDatas = data;
			filterUnit = unit;
			filterAttribute = attribute;
			filterEpisode = episode;
			filterAnotherCutIn = anotherCutIn;
			CardRarityFilterType[] array = rarities;
			if (array == null)
			{
				array = global::System.Array.Empty<CardRarityFilterType>();
			}
			unCheckedFilterRarityTypes = array;
			SkillFilterType[] array2 = skills;
			if (array2 == null)
			{
				array2 = global::System.Array.Empty<SkillFilterType>();
			}
			unCheckedFilterSkillTypes = array2;
			FilterCostumeType[] array3 = costumes;
			if (array3 == null)
			{
				array3 = EnumUtility.GetValues<FilterCostumeType>();
			}
			_filterCostumeTypes = array3;
			_isUseFilterCostume = isUseFilterCostume;
			int[] array4 = characterIds;
			if (array4 == null)
			{
				array4 = global::System.Array.Empty<int>();
			}
			unCheckedCharacterIds = array4;
			_filterDialogViewData = new CardListFilterDialog.ViewData();
			SortKey sortKey = key;
			if (sortKey == SortKey.EventBonus)
			{
				if (EventUtility.CheckPlayableInSession)
				{
					sortKey = key;
				}
				else
				{
					key = SortKey.Get;
					sortKey = SortKey.Get;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			this.sortKey = sortKey;
			this.sortOrderBy = sortOrderBy;
			if (list == null)
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase>();
			}
			UpdateSortOrderByDisplay();
			UpdateCellDataList();
			masterLevelTweenReference.SetupTween();
			SetupSort(this.sortKey);
			this.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = this.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list2 = cellDataList;
			await this.listView.CreateViewItemAsync(list2.Count, frameCount, ctx);
			ResetListViewContentPosition();
			float x = backupScrollPosition.x;
			if (x != 0f || backupScrollPosition.y != 0f)
			{
				global::Sekai.UI.ListView listView2 = this.listView;
				float y = backupScrollPosition.y;
				listView2.SetContentPosition(new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				});
				ResetBackupScrollPosition();
			}
			NothingMessage();
		}

		public void UpdateDialogSetting(FilterUnit unit, FilterAttribute attribute, FilterEpisode episode, FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, SortKey key, int[] characterIds, FilterCostumeType[] costumes = null)
		{
			filterUnit = unit;
			filterAttribute = attribute;
			filterEpisode = episode;
			filterAnotherCutIn = anotherCutIn;
			unCheckedFilterRarityTypes = ((rarities == null) ? global::System.Array.Empty<CardRarityFilterType>() : rarities);
			unCheckedFilterSkillTypes = ((skills == null) ? global::System.Array.Empty<SkillFilterType>() : skills);
			if (_isUseFilterCostume)
			{
				_filterCostumeTypes = ((costumes == null) ? EnumUtility.GetValues<FilterCostumeType>() : costumes);
			}
			sortKey = key;
			unCheckedCharacterIds = ((characterIds == null) ? global::System.Array.Empty<int>() : characterIds);
		}

		private void UpdateSortOrderByDisplay()
		{
			sortOrderButton.Setup(sortOrderBy, (SortOrderBy x) =>
			{
				OnClickSortOrderBy();
				OnChangeSortOrderBy?.Invoke(x);
			});
		}

		public void UpdateCellDataList()
		{
			SortKey sortKey = this.sortKey;
			CellData[] array = cellDatas;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				CardThumbnailViewDataBase viewData = array[(nint)num2].ViewData;
				viewData.ParamType = (CardThumbnailViewDataBase.DispParamType)((int)(((uint)(sortKey + -1) < 8u) ? ((288233674720149505uL >> ((int)(sortKey + -1) << 3)) & 0xFFFFFFFFL) : 0) & 0xFF);
				if ((uint)(sortKey + -1) < 8u && (byte)((byte)(sortKey & (SortKey)0xFF) + (byte)byte.MaxValue) == 7 && ((int?)_supportDeckCharacterId).HasValue)
				{
					int value = _supportDeckCharacterId.Value;
					UserCard userCard = viewData.UserCard;
					viewData.SetEventSupportBonus(value);
					array = cellDatas;
				}
				num++;
				num2++;
			}
			global::System.Collections.Generic.List<global::Sekai.CardList.CellData> source = SortCellDataList(GetFilteredCellDataList(array));
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = cellDataList;
			}
			list.AddRange(source.Select((CellData d) => d.ViewData));
			FilterImageChange();
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.CardList.CellData> GetFilteredCellDataList(CellData[] cellDatas)
		{
			CellData.EpisodeState[] filteredEpisodeStates = GetFilteredEpisodeStates();
			CardRarityFilterType[] unCheckedFilterRarityTypes = this.unCheckedFilterRarityTypes;
			SkillFilterType[] unCheckedFilterSkillTypes = this.unCheckedFilterSkillTypes;
			FilterCostumeType[] filterCostumes = GetFilterCostumeTypes();
			bool isAllAttribute = filterAttribute == FilterAttribute.All;
			return cellDatas.Where((CellData d) =>
			{
				if (IsMatchFilterUnitType(d))
				{
					if (!isAllAttribute)
					{
						CardThumbnailViewDataBase viewData = d.ViewData;
						CardList cardList = this;
						byte attribute = viewData.Attribute;
						if (cardList.filterAttribute != (FilterAttribute)attribute)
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
			}).ToList();
		}

		protected CellData.EpisodeState[] GetFilteredEpisodeStates()
		{
			FilterEpisode filterEpisode = this.filterEpisode;
			if ((uint)(filterEpisode + -1) <= 4u)
			{
				CellData.EpisodeState[] array;
				switch (filterEpisode + -1)
				{
				case FilterEpisode.AlreadyRead:
					array = new CellData.EpisodeState[1] { CellData.EpisodeState.SkipOrFast };
					goto IL_015d;
				case FilterEpisode.LastUnread:
					array = new CellData.EpisodeState[1] { CellData.EpisodeState.AlreadyRead };
					goto IL_015d;
				case FilterEpisode.FirstUnread:
				{
					array = new CellData.EpisodeState[2];
					int num = array.Length;
					array[0] = CellData.EpisodeState.LastUnread;
					if (num == 1)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[1] = CellData.EpisodeState.Unread;
					goto IL_015d;
				}
				default:
					array = new CellData.EpisodeState[1] { CellData.EpisodeState.Unread };
					goto IL_015d;
				case FilterEpisode.Unread:
					break;
					IL_015d:
					return array;
				}
			}
			return global::System.Enum.GetValues(typeof(CellData.EpisodeState)) as CellData.EpisodeState[];
		}

		protected CardRarityFilterType[] GetUnCheckedFilterRarityTypes()
		{
			return unCheckedFilterRarityTypes;
		}

		protected SkillFilterType[] GetUnCheckedFilterSkillTypes()
		{
			return unCheckedFilterSkillTypes;
		}

		protected FilterCostumeType[] GetFilterCostumeTypes()
		{
			if (_isUseFilterCostume)
			{
				return _filterCostumeTypes;
			}
			return EnumUtility.GetValues<FilterCostumeType>();
		}

		protected bool IsCostumeFilteringTarget(int cardId, FilterCostumeType[] targetCostumeTypes)
		{
			if (_isUseFilterCostume)
			{
				return CardUtility.IsCostumeFilteringTarget(cardId, targetCostumeTypes);
			}
			return true;
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.CardList.CellData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> sortList)
		{
			if (sortOrderBy != SortOrderBy.Asc)
			{
				return GetSortListOrderByDescending(sortList);
			}
			return GetSortListOrderBy(sortList);
		}

		protected global::System.Collections.Generic.List<global::Sekai.CardList.CellData> GetSortListOrderBy(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> sortList)
		{
			SortKey sortKey = this.sortKey;
			global::System.Linq.IOrderedEnumerable<global::Sekai.CardList.CellData> source;
			if ((uint)sortKey <= 8u)
			{
				switch (sortKey)
				{
				case SortKey.EventSupportBonus:
				{
					global::System.Func<global::Sekai.CardList.CellData, long> func = (CellData d) =>
					{
						decimal eventSupportBonus = d.ViewData.EventSupportBonus;
						decimal num = 0m;
						return (long)(eventSupportBonus * 10m);
					};
					source = sortList.OrderBy(func);
					break;
				}
				case SortKey.SkillEffect:
					source = CardUtility.SortSkillEffectOrderBy(sortList, unCheckedFilterSkillTypes);
					break;
				case SortKey.EventBonus:
				{
					global::System.Func<global::Sekai.CardList.CellData, long> func = (CellData d) =>
					{
						float eventBonus = d.ViewData.EventBonus;
						long result;
						if (eventBonus * 10f == float.PositiveInfinity)
						{
							result = long.MinValue;
						}
						else
						{
							float numLocal2 = eventBonus * 10f;
							result = ((numLocal2 != numLocal2) ? 0L : ((!(numLocal2 < 9.223372E+18f)) ? long.MaxValue : ((numLocal2 > -9.223372E+18f) ? ((long)numLocal2) : long.MinValue)));
						}
						return result;
					};
					source = sortList.OrderBy(func);
					break;
				}
				case SortKey.MasterRank:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => d.ViewData.MasterLv;
					source = sortList.OrderBy(func2);
					break;
				}
				case SortKey.SkillLevel:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => d.ViewData.SkillLv;
					source = sortList.OrderBy(func2);
					break;
				}
				case SortKey.Level:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => d.ViewData.Lv;
					source = sortList.OrderBy(func2);
					break;
				}
				case SortKey.Rarity:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => CardUtility.GetRarityInfo(d.ViewData.MasterCard).seq;
					source = sortList.OrderBy(func2);
					break;
				}
				case SortKey.TotalPower:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => d.ViewData.TotalPower;
					source = sortList.OrderBy(func2);
					break;
				}
				default:
				{
					global::System.Func<global::Sekai.CardList.CellData, long> func = (CellData d) => d.CreatedAtDate;
					source = sortList.OrderBy(func);
					break;
				}
				}
			}
			else
			{
				global::System.Func<global::Sekai.CardList.CellData, long> func = (CellData d) => d.CreatedAtDate;
				source = sortList.OrderBy(func);
			}
			return source.ThenBy((CellData cell) => CardUtility.GetRarityInfo(cell.ViewData.MasterCard).seq).ThenBy((CellData cell) => cell.ViewData.CardId).ThenBy((CellData cell) =>
			{
				CardThumbnailViewDataBase viewData = cell.ViewData;
				if (viewData != null)
				{
					if (!(viewData is global::Sekai.UI.CardListCell.ViewData))
					{
						return 1;
					}
					if ((viewData as global::Sekai.UI.CardListCell.ViewData).Type != global::Sekai.UI.CardListCell.ViewData.EditType.Nothing)
					{
						return 1;
					}
					return 0;
				}
				return 1;
			})
				.ToList();
		}

		protected global::System.Collections.Generic.List<global::Sekai.CardList.CellData> GetSortListOrderByDescending(global::System.Collections.Generic.List<global::Sekai.CardList.CellData> sortList)
		{
			SortKey sortKey = this.sortKey;
			global::System.Linq.IOrderedEnumerable<global::Sekai.CardList.CellData> source;
			if ((uint)sortKey <= 8u)
			{
				switch (sortKey)
				{
				case SortKey.EventSupportBonus:
				{
					global::System.Func<global::Sekai.CardList.CellData, long> func = (CellData d) =>
					{
						decimal eventSupportBonus = d.ViewData.EventSupportBonus;
						decimal num = 0m;
						return (long)(eventSupportBonus * 10m);
					};
					source = sortList.OrderByDescending(func);
					break;
				}
				case SortKey.SkillEffect:
					source = CardUtility.SortSkillEffectOrderByDescending(sortList, unCheckedFilterSkillTypes);
					break;
				case SortKey.EventBonus:
				{
					global::System.Func<global::Sekai.CardList.CellData, long> func = (CellData d) =>
					{
						float eventBonus = d.ViewData.EventBonus;
						long result;
						if (eventBonus * 10f == float.PositiveInfinity)
						{
							result = long.MinValue;
						}
						else
						{
							float numLocal2 = eventBonus * 10f;
							result = ((numLocal2 != numLocal2) ? 0L : ((!(numLocal2 < 9.223372E+18f)) ? long.MaxValue : ((numLocal2 > -9.223372E+18f) ? ((long)numLocal2) : long.MinValue)));
						}
						return result;
					};
					source = sortList.OrderByDescending(func);
					break;
				}
				case SortKey.MasterRank:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => d.ViewData.MasterLv;
					source = sortList.OrderByDescending(func2);
					break;
				}
				case SortKey.SkillLevel:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => d.ViewData.SkillLv;
					source = sortList.OrderByDescending(func2);
					break;
				}
				case SortKey.Level:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => d.ViewData.Lv;
					source = sortList.OrderByDescending(func2);
					break;
				}
				case SortKey.Rarity:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => CardUtility.GetRarityInfo(d.ViewData.MasterCard).seq;
					source = sortList.OrderByDescending(func2);
					break;
				}
				case SortKey.TotalPower:
				{
					global::System.Func<global::Sekai.CardList.CellData, int> func2 = (CellData d) => d.ViewData.TotalPower;
					source = sortList.OrderByDescending(func2);
					break;
				}
				default:
				{
					global::System.Func<global::Sekai.CardList.CellData, long> func = (CellData d) => d.CreatedAtDate;
					source = sortList.OrderByDescending(func);
					break;
				}
				}
			}
			else
			{
				global::System.Func<global::Sekai.CardList.CellData, long> func = (CellData d) => d.CreatedAtDate;
				source = sortList.OrderByDescending(func);
			}
			return source.ThenByDescending((CellData cell) => CardUtility.GetRarityInfo(cell.ViewData.MasterCard).seq).ThenByDescending((CellData cell) => cell.ViewData.CardId).ThenByDescending((CellData cell) =>
			{
				CardThumbnailViewDataBase viewData = cell.ViewData;
				if (viewData != null)
				{
					if (!(viewData is global::Sekai.UI.CardListCell.ViewData))
					{
						return 1;
					}
					if ((viewData as global::Sekai.UI.CardListCell.ViewData).Type != global::Sekai.UI.CardListCell.ViewData.EditType.Nothing)
					{
						return 1;
					}
					return 0;
				}
				return 1;
			})
				.ToList();
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			((global::Sekai.UI.CardListCell)item).Initialize();
		}

		protected virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			global::Sekai.UI.CardListCell cardListCell = (global::Sekai.UI.CardListCell)item;
			cardListCell.Setup(cellDataList[cardListCell.CurrentIndex], OnClickCell, OnLongPressCell);
			if (masterLevelTweenReference != null)
			{
				cardListCell.SetReferenceTween(masterLevelTweenReference);
			}
		}

		public void ResetListViewContentPosition()
		{
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		public void UpdateListView()
		{
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			listView.CreateViewItem(list.Count);
		}

		private void OnClickSortOrderBy()
		{
			switch (sortOrderBy)
			{
			case SortOrderBy.Desc:
				sortOrderBy = SortOrderBy.Asc;
				break;
			case SortOrderBy.Asc:
				sortOrderBy = SortOrderBy.Desc;
				break;
			}
			UpdateSortOrderByDisplay();
			UpdateCellDataList();
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			listView.CreateViewItem(list.Count);
			ResetListViewContentPosition();
		}

		protected virtual void OnClickFilter()
		{
			CardListFilterDialog cardListFilterDialog = ScreenManager.Instance.Show2ButtonDialog<CardListFilterDialog>(DialogType.CardListFilterDialog, OnFilterOK, null);
			cardListFilterDialog.Setup(filterUnit, filterAttribute, filterEpisode, filterAnotherCutIn, unCheckedFilterRarityTypes, unCheckedFilterSkillTypes, _filterCostumeTypes, _isUseFilterCostume, sortKey, unCheckedCharacterIds, _filterDialogViewData);
			filterDialog = cardListFilterDialog;
		}

		protected virtual void OnFilterOK()
		{
			FilterUnit filterUnit = filterDialog.SettingResult.FilterUnit;
			global::Sekai.UI.Interface.ICardListFilterSort cardListFilterSort = filterDialog;
			this.filterUnit = filterUnit;
			FilterAttribute filterAttribute = cardListFilterSort.SettingResult.FilterAttribute;
			global::Sekai.UI.Interface.ICardListFilterSort cardListFilterSort2 = filterDialog;
			this.filterAttribute = filterAttribute;
			FilterEpisode filterEpisode = cardListFilterSort2.SettingResult.FilterEpisode;
			global::Sekai.UI.Interface.ICardListFilterSort cardListFilterSort3 = filterDialog;
			this.filterEpisode = filterEpisode;
			FilterAnotherCutIn filterAnotherCutIn = cardListFilterSort3.SettingResult.FilterAnotherCutIn;
			global::Sekai.UI.Interface.ICardListFilterSort cardListFilterSort4 = filterDialog;
			this.filterAnotherCutIn = filterAnotherCutIn;
			unCheckedFilterRarityTypes = cardListFilterSort4.SettingResult.UnCheckedFilterRarityTypes;
			unCheckedFilterSkillTypes = filterDialog.SettingResult.UnCheckedFilterSkillTypes;
			_filterCostumeTypes = filterDialog.SettingResult.FilterCostumeTypes;
			unCheckedCharacterIds = filterDialog.SettingResult.UnCheckedCharacterIds;
			SetupSort(sortKey);
			UpdateCellDataList();
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			listView.CreateViewItem(list.Count);
			ResetListViewContentPosition();
			bool flag = NothingMessage();
			global::CP.SystemUtility.SafeCallback(OnFilterOKEvent, filterDialog.SettingResult);
		}

		protected virtual void OnSortCallBack(SortKey sortKey)
		{
			this.sortKey = sortKey;
			UpdateCellDataList();
			global::System.Collections.Generic.List<global::Sekai.CardThumbnailViewDataBase> list = cellDataList;
			listView.CreateViewItem(list.Count);
			ResetListViewContentPosition();
			bool flag = NothingMessage();
			global::CP.SystemUtility.SafeCallback(OnFilterOKEvent, sortDropdown.SettingResult);
		}

		protected void FilterImageChange()
		{
			bool filter;
			if ((filterUnit == FilterUnit.All || _filterDialogViewData.IsFixedUnitType) && filterAttribute == FilterAttribute.All && filterEpisode == FilterEpisode.All && filterAnotherCutIn == FilterAnotherCutIn.All && unCheckedCharacterIds.IsNullOrEmpty() && unCheckedFilterRarityTypes.IsNullOrEmpty() && unCheckedFilterSkillTypes.IsNullOrEmpty())
			{
				if (_isUseFilterCostume)
				{
					FilterCostumeType[] filterCostumeTypes = _filterCostumeTypes;
					if (filterCostumeTypes == null)
					{
						throw new global::System.NullReferenceException();
					}
					FilterCostumeType[] values = EnumUtility.GetValues<FilterCostumeType>();
					filter = filterCostumeTypes.Length != values.Length;
				}
				else
				{
					filter = false;
				}
			}
			else
			{
				filter = true;
			}
			filterButton.Setup(filter, OnClickFilter);
		}

		protected virtual bool NothingMessage()
		{
			bool flag;
			if (nothingText == null)
			{
				flag = false;
			}
			else
			{
				flag = cellDataList.IsNullOrEmpty();
				global::Sekai.UI.CustomTextMesh customTextMesh = nothingText;
				if (customTextMesh is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.GameObject gameObject;
				bool active;
				if (flag)
				{
					customTextMesh.SetWordingText("MSG_MEMBER_NOTHING");
					gameObject = nothingText.gameObject;
					active = true;
				}
				else
				{
					gameObject = customTextMesh.gameObject;
					active = false;
				}
				gameObject.SetActive(active);
				nothingText.enabled = flag;
			}
			return flag;
		}

		public void BackupScrollPosition()
		{
			backupScrollPosition = listView.GetContentPosition();
		}

		private void ResetBackupScrollPosition()
		{
			backupScrollPosition = global::UnityEngine.Vector2.zero;
		}

		private bool IsMatchFilterUnitType(CellData data)
		{
			if (filterUnit != FilterUnit.All)
			{
				CardListFilterDialog.ViewData filterDialogViewData;
				if (_filterDialogViewData.IsFixedUnitType)
				{
					byte unit = data.Unit;
					filterDialogViewData = _filterDialogViewData;
					if (filterDialogViewData.FixedUnitType == (FilterUnit)unit)
					{
						return true;
					}
				}
				else
				{
					filterDialogViewData = _filterDialogViewData;
				}
				if (!filterDialogViewData.IsFixedUnitType)
				{
					byte unit2 = data.Unit;
					if (filterUnit == (FilterUnit)unit2)
					{
						return true;
					}
				}
				CardListFilterDialog.ViewData filterDialogViewData2;
				if (_filterDialogViewData.IsFixedUnitType)
				{
					byte subUnit = data.SubUnit;
					filterDialogViewData2 = _filterDialogViewData;
					if (filterDialogViewData2.FixedUnitType == (FilterUnit)subUnit)
					{
						return true;
					}
				}
				else
				{
					filterDialogViewData2 = _filterDialogViewData;
				}
				if (!filterDialogViewData2.IsFixedUnitType)
				{
					byte subUnit2 = data.SubUnit;
					if (filterUnit != (FilterUnit)subUnit2)
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}
}
