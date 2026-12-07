using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;

namespace Sekai
{
	public sealed class StampListDataService
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.StampCell.ViewData, bool> _003C_003E9__1_0;

			public static global::System.Func<global::Sekai.StampCell.ViewData, int> _003C_003E9__1_1;

			public static global::System.Func<global::Sekai.StampCell.ViewData, bool> _003C_003E9__1_2;

			public static global::System.Func<global::Sekai.StampCell.ViewData, int> _003C_003E9__1_3;

			public static global::System.Func<global::Sekai.StampCell.ViewData, bool> _003C_003E9__1_4;

			public static global::System.Func<global::Sekai.StampCell.ViewData, ulong> _003C_003E9__1_5;

			public static global::System.Func<global::Sekai.StampCell.ViewData, int> _003C_003E9__1_6;

			public static global::System.Func<global::Sekai.StampCell.ViewData, bool> _003C_003E9__1_7;

			public static global::System.Func<global::Sekai.StampCell.ViewData, ulong> _003C_003E9__1_8;

			public static global::System.Func<global::Sekai.StampCell.ViewData, int> _003C_003E9__1_9;

			public static global::System.Func<global::Sekai.StampSettingCell.ViewData, int> _003C_003E9__2_0;

			public static global::System.Func<global::Sekai.StampSettingCell.ViewData, int> _003C_003E9__2_1;

			public static global::System.Func<global::Sekai.StampSettingCell.ViewData, ulong> _003C_003E9__2_2;

			public static global::System.Func<global::Sekai.StampSettingCell.ViewData, int> _003C_003E9__2_3;

			public static global::System.Func<global::Sekai.StampSettingCell.ViewData, ulong> _003C_003E9__2_4;

			public static global::System.Func<global::Sekai.StampSettingCell.ViewData, int> _003C_003E9__2_5;

			public static global::System.Func<global::Sekai.MasterStamp, int> _003C_003E9__3_0;

			public static global::System.Func<int, bool> _003C_003E9__4_2;

			public static global::System.Func<global::Sekai.UserStamp, int> _003C_003E9__5_0;

			public static global::System.Func<int, bool> _003C_003E9__6_0;

			internal bool _003CSortAllStamps_003Eb__1_0(StampCell.ViewData a)
			{
				return a.StampModel.StampType != MasterStampModel.Type.cheerful_carnival_message;
			}

			internal int _003CSortAllStamps_003Eb__1_1(StampCell.ViewData a)
			{
				return a.StampModel.Seq;
			}

			internal bool _003CSortAllStamps_003Eb__1_2(StampCell.ViewData a)
			{
				return a.StampModel.StampType != MasterStampModel.Type.cheerful_carnival_message;
			}

			internal int _003CSortAllStamps_003Eb__1_3(StampCell.ViewData a)
			{
				return a.StampModel.Seq;
			}

			internal bool _003CSortAllStamps_003Eb__1_4(StampCell.ViewData a)
			{
				return a.StampModel.StampType != MasterStampModel.Type.cheerful_carnival_message;
			}

			internal ulong _003CSortAllStamps_003Eb__1_5(StampCell.ViewData a)
			{
				return a.UserStamp.obtainedAt;
			}

			internal int _003CSortAllStamps_003Eb__1_6(StampCell.ViewData a)
			{
				return a.StampModel.Seq;
			}

			internal bool _003CSortAllStamps_003Eb__1_7(StampCell.ViewData a)
			{
				return a.StampModel.StampType != MasterStampModel.Type.cheerful_carnival_message;
			}

			internal ulong _003CSortAllStamps_003Eb__1_8(StampCell.ViewData a)
			{
				return a.UserStamp.obtainedAt;
			}

			internal int _003CSortAllStamps_003Eb__1_9(StampCell.ViewData a)
			{
				return a.StampModel.Seq;
			}

			internal int _003CSortAllStamps_003Eb__2_0(StampSettingCell.ViewData a)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(a.StampId).seq;
			}

			internal int _003CSortAllStamps_003Eb__2_1(StampSettingCell.ViewData a)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(a.StampId).seq;
			}

			internal ulong _003CSortAllStamps_003Eb__2_2(StampSettingCell.ViewData a)
			{
				return a.ObtainedAt;
			}

			internal int _003CSortAllStamps_003Eb__2_3(StampSettingCell.ViewData a)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(a.StampId).seq;
			}

			internal ulong _003CSortAllStamps_003Eb__2_4(StampSettingCell.ViewData a)
			{
				return a.ObtainedAt;
			}

			internal int _003CSortAllStamps_003Eb__2_5(StampSettingCell.ViewData a)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(a.StampId).seq;
			}

			internal int _003CCollectCheerfulUserStamp_003Eb__3_0(MasterStamp x)
			{
				return x.seq;
			}

			internal bool _003CCollectUserCharacterStamps_003Eb__4_2(int x)
			{
				return x == 0;
			}

			internal int _003CCollectUserTextStamps_003Eb__5_0(UserStamp x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(x.stampId).seq;
			}

			internal bool _003CCollectValidUserFavoriteStamps_003Eb__6_0(int x)
			{
				return x != -1;
			}
		}

		public void SetupFavoriteStampTabsName(global::System.Collections.Generic.List<global::Sekai.UIPartsSelectorCell> selectorCellList)
		{
			UserStampFavoriteTabs[] favoriteStampTabs = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetFavoriteStampTabs();
			string text = WordingManager.Get("WORD_FAVORITE");
			if (selectorCellList.Count < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				string text2 = ((favoriteStampTabs == null || favoriteStampTabs.Length == 0 || string.IsNullOrEmpty(favoriteStampTabs[(nint)num].TabName)) ? (text + (num2 + 1)) : favoriteStampTabs[(nint)num].TabName);
				selectorCellList[num2].SetText(text2);
				if (num + 1L >= selectorCellList.Count)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.StampCell.ViewData> SortAllStamps(global::System.Collections.Generic.List<global::Sekai.StampCell.ViewData> list, StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.StampCell.ViewData> source2;
			if (currentSortMode.Equals(StampUtility.StampSortMode.Default))
			{
				if (currentOrder.Equals(SortOrderBy.Asc))
				{
					global::System.Linq.IOrderedEnumerable<global::Sekai.StampCell.ViewData> source = list.OrderBy((StampCell.ViewData a) => a.StampModel.StampType != MasterStampModel.Type.cheerful_carnival_message);
					global::System.Func<global::Sekai.StampCell.ViewData, int> func = (StampCell.ViewData a) => a.StampModel.Seq;
					source2 = source.ThenBy(func);
				}
				else
				{
					global::System.Linq.IOrderedEnumerable<global::Sekai.StampCell.ViewData> source3 = list.OrderByDescending((StampCell.ViewData a) => a.StampModel.StampType != MasterStampModel.Type.cheerful_carnival_message);
					global::System.Func<global::Sekai.StampCell.ViewData, int> func2 = (StampCell.ViewData a) => a.StampModel.Seq;
					source2 = source3.ThenByDescending(func2);
				}
			}
			else if (currentOrder.Equals(SortOrderBy.Asc))
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.StampCell.ViewData> source = from a in list
					orderby a.StampModel.StampType != MasterStampModel.Type.cheerful_carnival_message, a.UserStamp.obtainedAt
					select a;
				global::System.Func<global::Sekai.StampCell.ViewData, int> func = (StampCell.ViewData a) => a.StampModel.Seq;
				source2 = source.ThenBy(func);
			}
			else
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.StampCell.ViewData> source3 = from a in list
					orderby a.StampModel.StampType != MasterStampModel.Type.cheerful_carnival_message descending, a.UserStamp.obtainedAt descending
					select a;
				global::System.Func<global::Sekai.StampCell.ViewData, int> func2 = (StampCell.ViewData a) => a.StampModel.Seq;
				source2 = source3.ThenByDescending(func2);
			}
			return source2.ToList();
		}

		public global::System.Collections.Generic.List<global::Sekai.StampSettingCell.ViewData> SortAllStamps(global::System.Collections.Generic.List<global::Sekai.StampSettingCell.ViewData> list, StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder)
		{
			return (currentSortMode.Equals(StampUtility.StampSortMode.Default) ? ((!currentOrder.Equals(SortOrderBy.Asc)) ? list.OrderByDescending((StampSettingCell.ViewData a) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(a.StampId).seq) : list.OrderBy((StampSettingCell.ViewData a) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(a.StampId).seq)) : ((!currentOrder.Equals(SortOrderBy.Asc)) ? (from a in list
				orderby a.ObtainedAt descending, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(a.StampId).seq descending
				select a) : (from a in list
				orderby a.ObtainedAt, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(a.StampId).seq
				select a))).ToList();
		}

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserStamp> CollectCheerfulUserStamp()
		{
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId;
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStampCheerfulCarnival()
				orderby x.seq
				select x).Select((MasterStamp x) =>
			{
				UserStamp userStamp = new UserStamp
				{
					stampId = x.id
				};
				long userId2 = userId;
				userStamp.obtainedAt = 0uL;
				userStamp.userId = userId2;
				return userStamp;
			}).ToArray();
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserStamp> CollectUserCharacterStamps(MasterStampModel[] stampModels, int[] filteringCharacterIds, bool isOtherChecked, StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder)
		{
			return StampUtility.SortAndOrderStampList(currentSortMode, currentOrder, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetStamps().Where((UserStamp stamp) =>
			{
				MasterStampModel masterStampModel = stampModels.FirstOrDefault((MasterStampModel x) => x.Id == stamp.stampId);
				if (masterStampModel.IsIllustration)
				{
					if (global::System.Array.Exists(masterStampModel.CharacterIds, ((global::System.Collections.Generic.IEnumerable<int>)filteringCharacterIds).Contains<int>))
					{
						return true;
					}
					if (!isOtherChecked)
					{
						return false;
					}
					return masterStampModel.CharacterIds.All((int x) => x == 0);
				}
				return false;
			}).ToList());
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserStamp> CollectUserTextStamps(MasterStampModel[] stampModels, StampUtility.StampSortMode currentSortMode, SortOrderBy currentOrder, bool needsCheerfulLiveStamp)
		{
			global::System.Collections.Generic.List<global::Sekai.UserStamp> list = StampUtility.SortAndOrderStampList(currentSortMode, currentOrder, (from x in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetStamps()
				orderby global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(x.stampId).seq
				select x).ToList()).FindAll((UserStamp x) => stampModels.FirstOrDefault((MasterStampModel model) => x.stampId == model.Id).IsTextType).ToList();
			if (needsCheerfulLiveStamp)
			{
				global::System.Collections.Generic.List<global::Sekai.UserStamp> list2 = CollectCheerfulUserStamp().ToList();
				switch (currentOrder)
				{
				default:
					return list;
				case SortOrderBy.Desc:
					list2.Reverse();
					list.AddRange(list2);
					break;
				case SortOrderBy.Asc:
					list.InsertRange(0, list2);
					break;
				}
			}
			return list;
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserStamp> CollectValidUserFavoriteStamps(int tabNum)
		{
			return (from x in StampUtility.GetUserFavoriteStampIdList(tabNum)
				where x != -1
				select x).Select(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetStamp).ToList();
		}
	}
}
