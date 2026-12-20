using System;
using System.Collections.Generic;
using System.IO;
using Sekai.Live;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// Errors inside a running live. The live runs its notes, the input and the picture one after another in one update: an
	/// error in one note used to end that update at the same place in every frame, and all notes after it stood still for the
	/// rest of the song. The live now leaves out only what failed, and the error goes to <see cref="FilePath"/> and to the
	/// panel after the live, for a report.
	/// </summary>
	public static class SLFaults
	{
		private const int MaxWritten = 5;

		private const long MaxFile = 256 * 1024;

		private static readonly HashSet<(string, int, Type)> seen = new HashSet<(string, int, Type)>();

		private static string text = string.Empty;

		/// <summary>The different errors of this live (an error that comes back every frame counts once).</summary>
		public static int Count { get; private set; }

		public static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.User, "faults.txt");

		/// <summary>A new live, or a retry.</summary>
		public static void Reset()
		{
			seen.Clear();
			text = string.Empty;
			Count = 0;
		}

		/// <summary>The errors since the last reset as text (null when there were none), and starts over.</summary>
		public static string Take()
		{
			string t = Count > 0 ? text : null;
			Reset();
			return t;
		}

		/// <param name="where">What failed: 音符, 触摸, 画面 …</param>
		/// <param name="songTime">Seconds into the chart.</param>
		public static void Report(string where, Exception error, float songTime, INote note = null)
		{
			if (!seen.Add((where, note?.Id ?? -1, error.GetType()))) return;
			Count++;
			if (Count > MaxWritten) return;
			string entry = Entry(where, error, songTime, note);
			text += entry;
			Debug.LogError("[SekaiSL] " + entry);
			try
			{
				Directory.CreateDirectory(ReSekai.ReSekaiPaths.User);
				var file = new FileInfo(FilePath);
				if (file.Exists && file.Length > MaxFile) file.Delete();
				File.AppendAllText(FilePath, entry);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[SekaiSL] faults.txt: " + ex.Message);
			}
		}

		private static string Entry(string where, Exception error, float songTime, INote note)
		{
			string song = SLLaunch.Chart != null ? $"{SLLaunch.Chart.Title}（{SLLaunch.Chart.Id}）" : $"{SLLaunch.MusicId} {SLLaunch.Difficulty}";
			string what = note == null ? string.Empty
				: $"\n{note.GetType().Name} #{note.Id} {note.Category}/{note.Type} {note.State} 轨道 {note.LaneStart}-{note.LaneEnd} 时间 {note.MusicScoreInfo.time:0.000}"
				+ (note.ParentNote != null ? $" 属于 #{note.ParentNote.Id}" : string.Empty);
			return $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} SekaiSL {Application.version} {Application.platform} {SystemInfo.deviceModel}\n{song} 第 {songTime:0.000} 秒 {where}{what}\n{error}\n\n";
		}
	}
}
