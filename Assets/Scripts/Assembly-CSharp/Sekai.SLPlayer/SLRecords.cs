using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>Best result per song and difficulty, kept on this device (user/records.json). Auto plays are not recorded.</summary>
	public static class SLRecords
	{
		public sealed class Record
		{
			public int Score;
			public int MaxCombo;
			public bool FullCombo;
			public bool AllPerfect;
			public long PlayedAt;
		}

		private static Dictionary<string, Record> records;

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.User, "records.json");

		/// <summary>A song's difficulty; on an own song that is a chart of the library.</summary>
		public static string SongKey(int musicId, string difficulty) =>
			SLSongs.IsOwn(musicId) && SLSongs.ChartOf(musicId, difficulty) is SLCharts.Entry e ? ChartKey(e.Id) : musicId + ":" + difficulty;

		/// <summary>A library chart's records: by the chart, not the song.</summary>
		public static string ChartKey(string chartId) => "chart:" + chartId;

		private static Dictionary<string, Record> All
		{
			get
			{
				if (records != null) return records;
				try
				{
					records = SLSafeFile.Read(FilePath, JsonConvert.DeserializeObject<Dictionary<string, Record>>);
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
				return records ?? (records = new Dictionary<string, Record>());
			}
		}

		public static Record Get(int musicId, string difficulty) => Get(SongKey(musicId, difficulty));

		public static Record Get(string key)
		{
			return All.TryGetValue(key, out Record r) ? r : null;
		}

		/// <summary>Keeps the better of the stored and the new result; returns true when the score is a new best.</summary>
		public static bool Add(string key, FreeLiveResultData result)
		{
			LivePersonalResultData my = result.myResult;
			bool fullCombo = my.GoodCount == 0 && my.BadCount == 0 && my.MissCount == 0;
			bool allPerfect = fullCombo && my.GreatCount == 0;
			Record old = Get(key);
			bool best = old == null || my.TotalScore > old.Score;
			var merged = new Record
			{
				Score = Math.Max(old?.Score ?? 0, my.TotalScore),
				MaxCombo = Math.Max(old?.MaxCombo ?? 0, my.MaxCombo),
				FullCombo = (old?.FullCombo ?? false) || fullCombo,
				AllPerfect = (old?.AllPerfect ?? false) || allPerfect,
				PlayedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
			};
			All[key] = merged;
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				SLSafeFile.Write(FilePath, JsonConvert.SerializeObject(All, Formatting.Indented));
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			return best;
		}
	}
}
