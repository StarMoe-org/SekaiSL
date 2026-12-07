using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public static class ReleaseConditionUtility
	{
		public static bool IsClear(int id)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(id) != null;
		}

		public static bool IsClear(MasterUnitStoryEpisode episode)
		{
			UserReleaseCondition releaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(episode.releaseConditionId);
			if (episode.andReleaseConditionId != 0)
			{
				UserReleaseCondition releaseCondition2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(episode.andReleaseConditionId);
				return releaseCondition != null && releaseCondition2 != null;
			}
			return releaseCondition != null;
		}

		public static bool IsClear(MasterReleaseCondition condition)
		{
			if (condition != null)
			{
				return IsClear(condition.id);
			}
			return true;
		}

		public static bool IsClearOrReleasedByDate(int id)
		{
			if (!IsClear(id))
			{
				MasterReleaseCondition masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(id);
				if (masterReleaseCondition == null)
				{
					return false;
				}
				global::System.DateTime currentTime = TimeUtility.GetCurrentTime();
				if (masterReleaseCondition.ReleaseConditionType == ReleaseConditionType.since_event_closed)
				{
					MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(masterReleaseCondition.releaseConditionTypeId);
					if (masterEvent == null)
					{
						return false;
					}
					if (masterEvent.EndTime <= currentTime)
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return true;
		}

		public static MasterIngameCutinCharacters GetMasterInGameCutInCharacter(int releaseConditionId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterIngameCutinCharacterMap().FirstOrDefault((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterIngameCutinCharacters> keyValuePair) => keyValuePair.Value.releaseConditionId == releaseConditionId).Value;
		}

		public static bool NeedsUpdateUserDateReleaseConditions(int eventId, global::System.DateTime dateTime)
		{
			MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
			if (masterEvent == null)
			{
				return false;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterReleaseCondition>.ValueCollection.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseConditionMap().Values.GetEnumerator();
			bool flag2;
			int num;
			while (true)
			{
				bool flag;
				try
				{
					if (enumerator.MoveNext())
					{
						if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userReleaseConditionMap.ContainsKey(enumerator.Current.id))
						{
							continue;
						}
						if (enumerator.Current.ReleaseConditionType == ReleaseConditionType.world_bloom_chapter_start)
						{
							
							
							
						}
						if (enumerator.Current.ReleaseConditionType != ReleaseConditionType.event_aggregate)
						{
							continue;
						}
						flag = masterEvent.AggregateTime <= dateTime;
						goto IL_023d;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						flag2 = false;
						num = 0;
						break;
					}
					throw;
				}
				flag2 = false;
				num = 8;
				IL_029a:
				enumerator.Dispose();
				break;
				IL_023d:
				if (!flag)
				{
					continue;
				}
				IL_0255:
				flag2 = true;
				num = 7;
				goto IL_029a;
				IL_022e:
				flag2 = false;
				num = 7;
				goto IL_029a;
			}
			return flag2 && num == 7;
		}
	}
}
