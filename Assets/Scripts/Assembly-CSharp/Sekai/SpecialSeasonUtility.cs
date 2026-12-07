using System;
using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public static class SpecialSeasonUtility
	{
		public const int APRILFOOL_LIVE2D_GROUP_ID = 4;

		public static AprilFoolCache AprilFoolCache = new AprilFoolCache();

		public static bool IsAprilFool()
		{
			MasterSpecialSeason currentSpecialSeason = GetCurrentSpecialSeason();
			if (currentSpecialSeason == null)
			{
				return false;
			}
			return currentSpecialSeason.Type == SpecialSeasonType.april_fool_2022;
		}

		public static bool IsOpen()
		{
			return GetCurrentSpecialSeason() != null;
		}

		public static bool IsSpecialSeason(SpecialSeasonType specialSeasonType)
		{
			MasterSpecialSeason currentSpecialSeason = GetCurrentSpecialSeason();
			if (currentSpecialSeason == null)
			{
				return false;
			}
			return currentSpecialSeason.Type == specialSeasonType;
		}

		public static MasterSpecialSeasonArea GetSpecialSeasonArea(int areaId, SpecialSeasonAreaUseType type)
		{
			MasterSpecialSeason currentSpecialSeason = GetCurrentSpecialSeason();
			if (currentSpecialSeason != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSpecialSeasonArea(areaId, currentSpecialSeason.id, type);
			}
			return null;
		}

		public static bool ExistsSpecialSeasonArea(int areaId, SpecialSeasonAreaUseType type)
		{
			MasterSpecialSeason currentSpecialSeason = GetCurrentSpecialSeason();
			if (currentSpecialSeason == null)
			{
				return false;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSpecialSeasonArea(areaId, currentSpecialSeason.id, type) != null;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeason> GetCurrentSpecialSeasons()
		{
			MasterSpecialSeason[] masterSpecialSeasons = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSpecialSeasons();
			global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeason> list;
			if (masterSpecialSeasons != null)
			{
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				if (masterSpecialSeasons.Length < 1)
				{
					list = null;
				}
				else
				{
					long num = 0L;
					list = null;
					int num2 = 0;
					while (true)
					{
						MasterSpecialSeason masterSpecialSeason = masterSpecialSeasons[(nint)num];
						if (TimeUtility.IsWithinTime(currentTimestamp, masterSpecialSeason.startAt, masterSpecialSeason.endAt))
						{
							if (list == null)
							{
								list = new global::System.Collections.Generic.List<global::Sekai.MasterSpecialSeason>();
							}
							list.Add(masterSpecialSeason);
						}
						if (num2 + 1 >= masterSpecialSeasons.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
			}
			else
			{
				list = null;
			}
			return list;
		}

		public static MasterSpecialSeason GetCurrentSpecialSeason()
		{
			MasterSpecialSeason[] masterSpecialSeasons = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSpecialSeasons();
			global::System.Collections.Generic.IEnumerator<global::Sekai.MasterSpecialSeason> enumerator;
			MasterSpecialSeason masterSpecialSeason;
			global::System.Exception ex2;
			if (masterSpecialSeasons != null)
			{
				long currentTimestamp = TimeUtility.GetCurrentTimestamp();
				enumerator = masterSpecialSeasons.OrderByDescending((MasterSpecialSeason x) => x.priority).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						masterSpecialSeason = enumerator.Current;
						if (TimeUtility.IsWithinTime(currentTimestamp, masterSpecialSeason.startAt, masterSpecialSeason.endAt))
						{
							goto IL_0133;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_0169;
				}
				ex2 = null;
				goto IL_0169;
			}
			return null;
			IL_0133:
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
				goto IL_019a;
			}
			ex2 = null;
			goto IL_019a;
			IL_0169:
			if (enumerator != null)
			{
				masterSpecialSeason = null;
				enumerator.Dispose();
			}
			else
			{
				masterSpecialSeason = null;
			}
			IL_019a:
			if (ex2 == null)
			{
				return masterSpecialSeason;
			}
			throw ex2;
		}

		public static SpecialSeasonType GetCurrentSpecialSeasonType()
		{
			return GetCurrentSpecialSeason()?.Type ?? SpecialSeasonType.none;
		}

		public static MasterMusicVocal GetCurrentSpecialSeasonMusicVocal(int musicId)
		{
			return GetCurrentSpecialSeasonMusicVocal(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId));
		}

		public static MasterMusicVocal GetCurrentSpecialSeasonMusicVocal(MasterMusicAll musicAll)
		{
			MasterSpecialSeason currentSpecialSeason = GetCurrentSpecialSeason();
			if (currentSpecialSeason != null)
			{
				return musicAll.musicVocals.FirstOrDefault((MasterMusicVocal x) =>
				{
					MasterSpecialSeason masterSpecialSeason = currentSpecialSeason;
					return x.specialSeasonId == masterSpecialSeason.id;
				});
			}
			return null;
		}

		public static void SetAsReadAprilFoolMusic(int musicId)
		{
			AprilFoolCache.MusicReadFlagMap[musicId] = true;
		}

		public static bool IsReadAprilFoolMusic(int musicId)
		{
			bool value;
			return AprilFoolCache.MusicReadFlagMap.TryGetValue(musicId, out value) && value;
		}

		public static void SetAprilFoolVocalId(int musicId, int vocalId)
		{
			AprilFoolCache.MusicVocalIdMap[musicId] = vocalId;
		}

		public static int? GetAprilFoolVocalId(int musicId)
		{
			int? num;
			if (AprilFoolCache.MusicVocalIdMap.TryGetValue(musicId, out var value))
			{
				num = null;
				num = value;
			}
			else
			{
				num = null;
			}
			return num;
		}
	}
}
