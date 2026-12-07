using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public class AppealUtility
	{
		public static int[] FilterForReadAPI(global::System.Collections.Generic.List<global::Sekai.MasterAppeal> masters, MasterAppeal.TargetType targetType)
		{
			if (masters != null)
			{
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
				foreach (MasterAppeal master in masters)
				{
					if (master.GetReadConditionType == MasterAppeal.ReadConditionType.transition && master.GetTargetType == targetType && (master.GetAppealType == MasterAppeal.AppealType.daily_once || master.GetAppealType == MasterAppeal.AppealType.once))
					{
						list.Add(master.id);
					}
				}
				return list.ToArray();
			}
			return null;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.APICore<global::Sekai.UserAppealRequest, global::Sekai.SuiteUserCommonResponse>> GetUserAppealRequestAsync(int[] ids)
		{
			APICore<UserAppealRequest, SuiteUserCommonResponse> result;
			if (ids != null && ids.Length != 0)
			{
				APICore<UserAppealRequest, SuiteUserCommonResponse> apiCore = null;
				bool abort = false;
				
				
				
				if (!abort)
				{
					result = apiCore;
					return result;
				}
			}
			result = null;
			return result;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterAppeal> GetAppealListByTargetType(MasterAppeal.TargetType type)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterAppeal> list = new global::System.Collections.Generic.List<global::Sekai.MasterAppeal>();
			int[] appealIds = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetAppealIds();
			if (appealIds != null)
			{
				int num = appealIds.Length;
				if (num == 0)
				{
					return null;
				}
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						int id = appealIds[(nint)num2];
						MasterAppeal masterAppeal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAppeal(id);
						if (TimeUtility.IsWithinCurrentTime(masterAppeal.startAt, masterAppeal.endAt) && masterAppeal.GetTargetType == type)
						{
							list.Add(masterAppeal);
						}
						if (num2 + 1L >= appealIds.Length)
						{
							break;
						}
						num2++;
					}
				}
				if (list.Count == 0)
				{
					return null;
				}
				return list.OrderByDescending((MasterAppeal x) => x.seq).ToList();
			}
			return null;
		}

		public static global::System.Collections.Generic.List<string> GetAppealMessageListByType(MasterAppeal.TargetType type)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<global::Sekai.MasterAppeal> appealListByTargetType = GetAppealListByTargetType(type);
			if (appealListByTargetType == null)
			{
				return null;
			}
			foreach (MasterAppeal item in appealListByTargetType)
			{
				list.Add(item.text);
			}
			return (list.Count != 0) ? list : null;
		}
	}
}
