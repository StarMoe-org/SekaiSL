using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;



namespace Sekai
{
	public static class StoryViewUtility
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.MasterUnitStoryEpisodeGroup, global::Sekai.UnitStorySelectCellData> _003C_003E9__0_0;

			public static global::System.Func<global::Sekai.MasterEventCard, bool> _003C_003E9__1_0;

			public static global::System.Func<global::Sekai.MasterEventCard, global::Sekai.MasterCard> _003C_003E9__1_1;

			public static global::System.Func<global::Sekai.MasterCard, bool> _003C_003E9__1_2;

			public static global::System.Func<global::Sekai.MasterCard, global::Sekai.SideStoryCell.ViewData> _003C_003E9__1_3;

			public static global::System.Func<global::Sekai.SideStoryCell.ViewData, bool> _003C_003E9__1_4;

			public static global::System.Func<global::Sekai.SideStoryCell.ViewData, int> _003C_003E9__1_5;

			public static global::System.Func<int, global::Sekai.MasterCard> _003C_003E9__3_0;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__5_0;

			public static global::System.Func<int, int> _003C_003E9__5_1;

			public static global::System.Func<global::Sekai.MasterCard, bool> _003C_003E9__8_0;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__8_1;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__8_2;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__8_3;

			public static global::System.Func<global::Sekai.MasterCard, int> _003C_003E9__8_4;

			

			

			

			

			public static global::System.Func<global::Sekai.StorySelectCell.ViewData, bool> _003C_003E9__9_6;

			

			public static global::System.Func<global::Sekai.StorySelectCell.ViewData, int> _003C_003E9__11_0;

			

			

			public static global::System.Func<global::Sekai.StorySelectCell.ViewData, int> _003C_003E9__12_2;

			

			

			public static global::System.Func<global::Sekai.StorySelectCell.ViewData, int> _003C_003E9__13_2;

			public static global::System.Func<global::Sekai.MasterUnitStoryChapter, global::Sekai.MasterUnitStoryEpisode[]> _003C_003E9__16_0;

			public static global::System.Func<global::Sekai.MasterUnitStoryEpisode, bool> _003C_003E9__16_1;

			

			

			

			public static global::System.Func<global::Sekai.MasterUnitStoryEpisode, bool> _003C_003E9__19_1;

			

			internal UnitStorySelectCellData _003CGetUnitStorySelectCellDataList_003Eb__0_0(MasterUnitStoryEpisodeGroup x)
			{
				MasterUnitStoryChapter chapter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(x.unit).chapters.FirstOrDefault();
				return new UnitStorySelectCellData(chapter, x, () =>
				{
					StoryUtility.ChangeStorySelectScreen(chapter, x);
				});
			}

			internal bool _003CGetSideStoryList_003Eb__1_0(MasterEventCard x)
			{
				return x.isDisplayCardStory;
			}

			internal MasterCard _003CGetSideStoryList_003Eb__1_1(MasterEventCard x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(x.cardId);
			}

			internal bool _003CGetSideStoryList_003Eb__1_2(MasterCard card)
			{
				return card != null;
			}

			internal SideStoryCell.ViewData _003CGetSideStoryList_003Eb__1_3(MasterCard card)
			{
				return new SideStoryCell.ViewData(card);
			}

			internal bool _003CGetSideStoryList_003Eb__1_4(SideStoryCell.ViewData x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(x.Card.id) == null;
			}

			internal int _003CGetSideStoryList_003Eb__1_5(SideStoryCell.ViewData x)
			{
				return x.Card.id;
			}

			internal MasterCard _003CGetSideStoryCardList_003Eb__3_0(int x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(x);
			}

			internal int _003CGetPublishedADList_003Eb__5_0(MasterCard x)
			{
				return x.ReleaseAtTime.Year;
			}

			internal int _003CGetPublishedADList_003Eb__5_1(int x)
			{
				return x;
			}

			internal bool _003CGetViewDataListBySortData_003Eb__8_0(MasterCard x)
			{
				return x.HasUserCard();
			}

			internal int _003CGetViewDataListBySortData_003Eb__8_1(MasterCard x)
			{
				return x.seq;
			}

			internal int _003CGetViewDataListBySortData_003Eb__8_2(MasterCard x)
			{
				return x.seq;
			}

			internal int _003CGetViewDataListBySortData_003Eb__8_3(MasterCard x)
			{
				return CardUtility.GetRarityInfo(x).seq;
			}

			internal int _003CGetViewDataListBySortData_003Eb__8_4(MasterCard x)
			{
				return CardUtility.GetRarityInfo(x).seq;
			}

			

			

			

			

			

			internal bool _003CGetGroupViewDataList_003Eb__9_6(StorySelectCell.ViewData x)
			{
				return x != null;
			}

			internal int _003CCreateCellViewDataList_003Eb__11_0(StorySelectCell.ViewData x)
			{
				
			 return default; }

			

			

			internal int _003CCreateChapterOPCellViewData_003Eb__12_2(StorySelectCell.ViewData x)
			{
				
			 return default; }

			

			

			internal int _003CCreateChapterEDCellViewData_003Eb__13_2(StorySelectCell.ViewData x)
			{
				
			 return default; }

			internal MasterUnitStoryEpisode[] _003CGetCompleteUnitStoryCount_003Eb__16_0(MasterUnitStoryChapter x)
			{
				return x.episodes;
			}

			internal bool _003CGetCompleteUnitStoryCount_003Eb__16_1(MasterUnitStoryEpisode x)
			{
				UserEpisodeStatus unitEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatus(x.id);
				if (unitEpisodeStatus == null)
				{
					return false;
				}
				return unitEpisodeStatus.isNotSkipped;
			}

			

			

			

			internal bool _003CIsUnitStoryComplete_003Eb__19_1(MasterUnitStoryEpisode x)
			{
				UserEpisodeStatus unitEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatus(x.id);
				if (unitEpisodeStatus == null)
				{
					return false;
				}
				return unitEpisodeStatus.isNotSkipped;
			}

			
		}

		public static global::System.Collections.Generic.List<global::Sekai.UnitStorySelectCellData> GetUnitStorySelectCellDataList()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroupAll().Select((MasterUnitStoryEpisodeGroup x) =>
			{
				MasterUnitStoryChapter chapter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(x.unit).chapters.FirstOrDefault();
				return new UnitStorySelectCellData(chapter, x, () =>
				{
					StoryUtility.ChangeStorySelectScreen(chapter, x);
				});
			}).ToList();
		}

		public static global::System.Collections.Generic.List<global::Sekai.SideStoryCell.ViewData> GetSideStoryList(int eventId)
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetEventCardListByEventId(eventId)
				where x.isDisplayCardStory
				select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(x.cardId) into card
				where card != null
				select new SideStoryCell.ViewData(card) into x
				orderby global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(x.Card.id) == null, x.Card.id
				select x).ToList();
		}

		public static bool HasSideStory(int eventId)
		{
			return GetSideStoryList(eventId).Count > 0;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterCard> GetSideStoryCardList(int gameCharacterId)
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(AssetBundleNames.GetCharacterScenarioDataBundleName());
			if (assetBundleLoader.AssetBundleLoadState == AssetLoader.LoadState.Error)
			{
				return null;
			}
			
			
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleLoader);
			
		 return default; }

		private static bool GetSideStoryCard(MasterCard masterCard)
		{
			if (masterCard != null)
			{
				if (!TimeUtility.IsPassedCurrentTime(masterCard.ReleaseAtTime))
				{
					return false;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterCard.id) == null)
				{
					if (masterCard.ArchiveDisplayType != ArchiveDisplayType.hide)
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		public static int[] GetPublishedADList(global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterCard> viewDataList)
		{
			return (from x in viewDataList.Select((MasterCard x) => x.ReleaseAtTime.Year).Distinct()
				orderby x descending
				select x).ToArray();
		}

		

		

		

		

		

		

		

		

		

		public static int GetUnitStoryCount()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryMap().GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					MasterUnitStoryChapter[] chapters = enumerator.Current.Value.chapters;
					int num2 = chapters.Length;
					int num3 = 0;
					long num4 = 0L;
					while (num3 < num2)
					{
						int num5 = chapters[(nint)num4].episodes.Length;
						num4 = (uint)(num3 + 1);
						num3++;
						num += num5;
					}
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public static int GetCompleteUnitStoryCount()
		{
			using global::System.Collections.Generic.IEnumerator<global::Sekai.MasterUnitStoryEpisode[]> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeAll()
				select x.episodes).GetEnumerator();
			int num = 0;
			num = 0;
			while (enumerator.MoveNext())
			{
				num = enumerator.Current.Count((MasterUnitStoryEpisode x) =>
				{
					UserEpisodeStatus unitEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatus(x.id);
					return unitEpisodeStatus != null && unitEpisodeStatus.isNotSkipped;
				}) + num;
			}
			return num;
		}

		public static int GetStartedEventStoryCount()
		{
			
			int num = 0;
			try
			{
				while (true)
				{
					int num2 = 0;
					num2 = num;
					{
						break;
					}
					num2 = num;
					
					num2 = num;
					MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					num2 = num;
					
					num2 = num;
					num2 = num;
					
					num2 = num;
					
					num2 = num;
					
					num2 = num;
					MasterDataManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
					num2 = num;
					num2 = num;
					
					num2 = num;
					
					num2 = num;
					
				}
				return num;
			}
			finally
			{
				
			}
		}

		public static int GetCompleteEventStoryCount()
		{
			
			int num = 0;
			num = 0;
			
			return num;
		}

		public static bool IsUnitStoryComplete(string unit, int storyId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(unit).chapters[0].episodes.Where((MasterUnitStoryEpisode x) => x.unitStoryEpisodeGroupId == storyId).All((MasterUnitStoryEpisode x) =>
			{
				UserEpisodeStatus unitEpisodeStatus = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatus(x.id);
				return unitEpisodeStatus != null && unitEpisodeStatus.isNotSkipped;
			});
		}

		public static bool IsEventStoryComplete(int eventId)
		{
			MasterEventStory masterEventStoryFromEventId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventStoryFromEventId(eventId);
			
		 return default; }
	}
}
