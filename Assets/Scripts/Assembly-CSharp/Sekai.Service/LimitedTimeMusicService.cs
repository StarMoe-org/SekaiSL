using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class LimitedTimeMusicService
	{
		public global::System.Collections.Generic.IReadOnlyList<int> GetOpenedLimitedTimeMusicIds(global::System.DateTime dateTime = default(global::System.DateTime))
		{
			return GetOpenedLimitedTimeMusics(dateTime)?.Select((global::Sekai.ApiData.MasterLimitedTimeMusic x) => x.musicId).ToArray();
		}

		public global::System.Collections.Generic.IReadOnlyList<int> GetOpenedCollaborationLimitedTimeMusics(global::System.DateTime dateTime = default(global::System.DateTime))
		{
			global::System.Collections.Generic.List<int> list = GetOpenedLimitedTimeMusics()?.Where((global::Sekai.ApiData.MasterLimitedTimeMusic limitedTimeMusic) => limitedTimeMusic.collaborationModeId != 0).Select((global::Sekai.ApiData.MasterLimitedTimeMusic limitedTimeMusic) => limitedTimeMusic.musicId).ToList();
			if (list == null)
			{
				list = new global::System.Collections.Generic.List<int>();
			}
			return list;
		}

		public bool ExistsOpenedLimitedTimeMusic(int musicId)
		{
			return GetOpenedLimitedTimeMusicIds()?.Contains(musicId) ?? false;
		}

		public global::Sekai.MusicDifficulty GetMusicDifficulty(global::Sekai.MusicDifficulty difficulty, global::System.Collections.Generic.IReadOnlyList<int> musicIds)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.MasterMusicDifficulty> source = musicIds.SelectMany((int x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(x).musicDifficulties).Distinct((global::Sekai.MasterMusicDifficulty x) => x.MusicDifficulty);
			if (source.Any((global::Sekai.MasterMusicDifficulty x) => x.MusicDifficulty == difficulty))
			{
				return difficulty;
			}
			return source.Min((global::Sekai.MasterMusicDifficulty x) => x.MusicDifficulty);
		}

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterLimitedTimeMusic> GetOpenedLimitedTimeMusics(global::System.DateTime dateTime = default(global::System.DateTime))
		{
			long timeStamp = global::Sekai.TimeUtility.DateTimeToTimestamp((dateTime == default(global::System.DateTime)) ? global::Sekai.TimeUtility.GetCurrentTime() : dateTime);
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterLimitedTimeMusics()?.Where((global::Sekai.ApiData.MasterLimitedTimeMusic x) => global::Sekai.TimeUtility.IsWithinTime(timeStamp, x.startAt, x.endAt)).ToArray();
		}
	}
}
