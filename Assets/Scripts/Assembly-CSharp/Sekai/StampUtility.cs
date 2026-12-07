using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public static class StampUtility
	{
		public enum StampSortMode
		{
			Default,
			Get
		}

		public enum StampViewPage
		{
			Character,
			Text,
			Favorite1,
			Favorite2,
			Favorite3,
			History
		}

		public const int FAVORITE_STAMP_MAX_LIST = 3;

		public const int FAVORITE_STAMP_MAX_NUM = 20;

		public const int MAX_STAMP_FILTER_LENGTH = 26;

		private static global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampUseHistory> histories = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampUseHistory>();

		public static int[] GetAllFilteringIds()
		{
			return CharacterUtility.GetAllCharacterIds().ToArray();
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserStamp> AddUserStampHistory(global::System.Collections.Generic.List<global::Sekai.UserStamp> userStampHistoryList, int id)
		{
			global::System.Collections.Generic.List<global::Sekai.UserStamp> list;
			if (VerifyStampHistoryAddition(id))
			{
				UserStamp userStamp = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetStamp(id);
				if (userStamp != null)
				{
					if (userStampHistoryList == null)
					{
						list = new global::System.Collections.Generic.List<global::Sekai.UserStamp>();
						list.Add(userStamp);
						return list;
					}
				}
				else
				{
					userStamp = new UserStamp();
					userStamp.obtainedAt = 0uL;
					userStamp.stampId = id;
					userStamp.userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId;
					if (userStampHistoryList == null)
					{
						list = new global::System.Collections.Generic.List<global::Sekai.UserStamp>();
						list.Add(userStamp);
						return list;
					}
				}
				userStampHistoryList.Insert(0, userStamp);
				list = userStampHistoryList.Distinct((UserStamp x) => x.stampId).ToList();
				if (list.Count >= 21)
				{
					list.RemoveAt(20);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("履歴に追加できないスタンプです");
				list = userStampHistoryList;
			}
			return list;
		}

		private static bool VerifyStampHistoryAddition(int id)
		{
			UserStamp stamp = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetStamp(id);
			MasterStampModel masterStampModel = new MasterStampModel(id);
			if (stamp == null)
			{
				if (masterStampModel.IsExist)
				{
					if (masterStampModel.IsCheerfulCarnivalMessage)
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserStamp> SortAndOrderStampList(StampSortMode currentSortMode, SortOrderBy currentOrder, global::System.Collections.Generic.List<global::Sekai.UserStamp> userStampList)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.UserStamp> source;
			if (currentSortMode == StampSortMode.Default)
			{
				source = ((currentOrder == SortOrderBy.Asc) ? userStampList.OrderBy((UserStamp x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(x.stampId).seq) : userStampList.OrderByDescending((UserStamp x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(x.stampId).seq));
			}
			else
			{
				if (currentSortMode != StampSortMode.Get)
				{
					return userStampList;
				}
				if (currentOrder != SortOrderBy.Desc)
				{
					if (currentOrder != SortOrderBy.Asc)
					{
						return userStampList;
					}
					source = from x in userStampList
						orderby x.obtainedAt, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(x.stampId).seq
						select x;
				}
				else
				{
					source = from x in userStampList
						orderby x.obtainedAt descending, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(x.stampId).seq descending
						select x;
				}
			}
			return source.ToList();
		}

		public static global::System.Collections.Generic.List<int> GetUserFavoriteStampIdList(int tabNum)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::Sekai.UserStampFavorite> favoriteStamps = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetFavoriteStamps();
			int i = 0;
			int num;
			do
			{
				list.Add(favoriteStamps.FirstOrDefault((UserStampFavorite x) =>
				{
					int num2 = x.num;
					int num3 = i;
					return ((num2 <= 9) ? ((num2 & 0x7FFFFFFF) << 1) : (((num2 & 0x7FFFFFFF) << 1) + -19)) == num3 && x.TabNum == tabNum;
				})?.stampId ?? (-1));
				num = i;
				i = num + 1;
			}
			while (num + 1 < 20);
			return list;
		}

		private static int MatrixChange(int num)
		{
			return (num <= 9) ? ((num & 0x7FFFFFFF) << 1) : (((num & 0x7FFFFFFF) << 1) + -19);
		}

		public static void AddUserStampUseHistory(int id)
		{
			bool flag = histories.ContainsKey(id);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserStampUseHistory> dictionary = histories;
			if (flag)
			{
				UserStampUseHistory userStampUseHistory = dictionary[id];
				userStampUseHistory.useCount++;
				return;
			}
			UserStampUseHistory userStampUseHistory2 = new UserStampUseHistory();
			userStampUseHistory2.stampId = id;
			userStampUseHistory2.useCount = 1;
			dictionary[id] = userStampUseHistory2;
		}

		public static global::System.Collections.Generic.List<global::Sekai.UserStampUseHistory> GetUserStampUseHistory()
		{
			global::System.Collections.Generic.List<global::Sekai.UserStampUseHistory> list = histories?.Values.ToList();
			if (list == null)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.UserStampUseHistory>();
			}
			return list;
		}

		public static void ClearUserStampUseHistory()
		{
			histories.Clear();
		}
	}
}
