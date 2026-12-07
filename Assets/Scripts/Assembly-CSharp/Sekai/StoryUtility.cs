using System;
using System.Collections.Generic;
using CP;

namespace Sekai
{
	public static class StoryUtility
	{
		

		public static bool IsLimitedTimeReleaseEpisode(MasterUnitStoryEpisode episode)
		{
			return TimeUtility.IsWithinCurrentTime(episode.limitedReleaseStartAt, episode.limitedReleaseEndAt);
		}

		public static bool HasNewEpisodeIn(MasterUnitStoryChapter chapter)
		{
			UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			MasterUnitStoryEpisode[] episodes = chapter.episodes;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> unitEpisodeStatusMap = instance.GetUnitEpisodeStatusMap();
			long num = 0L;
			while (num < episodes.Length)
			{
				if (!IsNew(episodes[(nint)num]))
				{
					episodes = chapter.episodes;
					num++;
					continue;
				}
				return true;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus>.ValueCollection.Enumerator enumerator = unitEpisodeStatusMap.Values.GetEnumerator();
			bool flag;
			int num2;
			while (true)
			{
				bool flag2;
				try
				{
					flag = enumerator.MoveNext();
					if (flag)
					{
						
						MasterUnitStoryEpisode masterUnitStoryEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisode(enumerator.Current.episodeId);
						if (masterUnitStoryEpisode.chapterNo != chapter.chapterNo)
						{
							continue;
						}
						flag2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(masterUnitStoryEpisode.unitStoryEpisodeGroupId).unit != global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(chapter.GetUnitStoryEpisodeGroupId()).unit;
						goto IL_0282;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						flag = false;
						num2 = 0;
						break;
					}
					throw;
				}
				num2 = 8;
				IL_02b5:
				enumerator.Dispose();
				break;
				IL_0282:
				if (flag2)
				{
					continue;
				}
				num2 = 7;
				goto IL_02b5;
			}
			return flag && num2 == 7;
		}

		public static bool IsNew(MasterUnitStoryEpisode episode)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UserEpisodeStatus> unitEpisodeStatusMap = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnitEpisodeStatusMap();
			if (ReleaseConditionUtility.IsClear(episode) || IsLimitedTimeReleaseEpisode(episode))
			{
				
				if (!unitEpisodeStatusMap.TryGetValue(episode.id, out var value2))
				{
					if (IsLimitedTimeReleaseEpisode(episode))
					{
						return true;
					}
					
					
					return true;
				}
				return true;
			}
			return false;
		}

		public static bool CheckUnreadUnitStory()
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CheckUnreadUnitStory();
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory> masterUnitStoryMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryMap();
			if (flag)
			{
				return true;
			}
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterUnitStory>.Enumerator enumerator = masterUnitStoryMap.GetEnumerator();
			int num3;
			while (true)
			{
				IL_006c:
				try
				{
					if (enumerator.MoveNext())
					{
						MasterUnitStoryChapter[] chapters = enumerator.Current.Value.chapters;
						int num = chapters.Length;
						if (0L >= num)
						{
							continue;
						}
						long num2 = 0L;
						while (true)
						{
							if ((uint)num2 >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (HasNewEpisodeIn(chapters[(nint)num2]))
							{
								break;
							}
							chapters = enumerator.Current.Value.chapters;
							num = chapters.Length;
							if (num2 + 1L >= num)
							{
								goto IL_006c;
							}
							num2++;
						}
						num3 = 1;
						goto IL_01f7;
					}
					num3 = (flag ? 1 : 0);
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						num3 = (flag ? 1 : 0);
						break;
					}
					throw;
				}
				IL_01f7:
				enumerator.Dispose();
				break;
			}
			return num3 != 0;
		}

		public static string GetKeyStoryLabelName(UnitType unitType)
		{
			if ((uint)(unitType + -2) <= 4u)
			{
				return (unitType + -2) switch
				{
					UnitType.street => "label_keyStory_25", 
					UnitType.idol => "label_keyStory_ln", 
					UnitType.theme_park => "label_keyStory_vb", 
					UnitType.piapro => "label_keyStory_mj", 
					_ => "label_keyStory_ws", 
				};
			}
			return null;
		}

		public static void ChangeStorySelectScreen(MasterUnitStoryChapter unitStoryChapter, MasterUnitStoryEpisodeGroup unitStoryEpisodeGroup)
		{
			ScreenManager instance = ScreenManager.Instance;
			
			
			
			
			ScreenManager.Instance.PushUIScreen(MenuScreenType.StorySelect);
			
		}
	}
}
