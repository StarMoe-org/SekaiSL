using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// 重放: a live recorded as what the judging saw, so it can be played again with the same result.
	/// The live judges a press by the song time of the frame that reads it (LiveLogic.OnUpdate gets the frame's song time and
	/// clock, LiveLogic.OnInput the touches), so the recording keeps, in order: each frame's song time and clock, the touches
	/// each input step read, and each time the input was reset (start, resume). A replay feeds them back in the same order
	/// (SoloLiveController.OnUpdate: every recorded frame whose song time has come), on the recorded deck, skill order and
	/// settings, while the song and the notes on screen run on the live's own clock.
	/// Files: user/replays/&lt;play id&gt;.slr (gzip: a JSON header, then the steps); the newest <see cref="Keep"/> are kept.
	/// </summary>
	public static class SLReplay
	{
		public const int Format = 1;

		/// <summary>Replays kept (the oldest go first).</summary>
		public const int Keep = 60;

		private const byte StepFrame = 1, StepInput = 2, StepRefresh = 3;

		/// <summary>One touch as LiveLogic reads it (the fields of an EnhancedTouch.Touch it uses).</summary>
		public struct Touch
		{
			public int Id;
			public int Finger;
			public TouchPhase Phase;
			public double Time;
			public Vector2 Position;
		}

		/// <summary>What a replay needs besides the steps: the live, the deck, the settings, and the result to check against.</summary>
		public sealed class Header
		{
			public int V = Format;
			public int MusicId, VocalId;
			public string Difficulty, ChartId;
			public float Speed = 1f;
			public float NoteSpeed, TimingAdjust;
			public bool Mirror;
			/// <summary>卡组: the power setting (0 = the deck's own), and each member's skill and skill level, leader first.</summary>
			public int Power;
			public int[] Skills, Levels;
			/// <summary>The skill order of the live (members by their place in the deck, leader = 0), the encore last.</summary>
			public int[] Order;
			/// <summary>The screen the touches were made on, in the live (their positions are scaled to another).</summary>
			public int ScreenW, ScreenH;
			public string Platform, App;
			/// <summary>The recorded result: score, PERFECT, GREAT, GOOD, BAD, MISS, max combo.</summary>
			public int[] Result;
			public int Frames, Touches;
		}

		public sealed class Recording
		{
			public Header Head;
			internal byte[] Steps;

			/// <summary>Size of the steps before compression.</summary>
			public int Size => Steps?.Length ?? 0;
		}

		// ------------------------------------------------------------------ recording

		private static Header recHead;
		private static MemoryStream recSteps;
		private static BinaryWriter recWriter;
		private static int recFrames, recTouches;

		/// <summary>The replay being played, or null.</summary>
		private static Recording playing;
		private static BinaryReader reader;

		/// <summary>True while the replay feeds the live (inside <see cref="Drive"/>).</summary>
		public static bool Driving { get; private set; }

		/// <summary>A replay is being played (its live is on, or about to start).</summary>
		public static bool Playing => playing != null;

		/// <summary>The replay's header while one plays (the panel's result check).</summary>
		public static Header PlayingHead => playing?.Head;

		private static bool IsRecording => recWriter != null;

		/// <summary>
		/// A live starts (SLLaunch.Play, after the skill lottery): recording starts, unless it is a replay or plays itself.
		/// <paramref name="orderCards"/> is the lottery's card order, mapped to places in the deck.
		/// </summary>
		public static void LiveStarting(bool selfPlaying, IList<int> orderCards)
		{
			StopRecording();
			if (playing != null || selfPlaying) return;
			LiveSettingData s = LiveSettingData.LoadFromStorage();
			int[] cards = SLMock.DeckCardIds;
			recHead = new Header
			{
				MusicId = SLLaunch.MusicId, VocalId = SLLaunch.VocalId, Difficulty = SLLaunch.Difficulty, ChartId = SLLaunch.Chart?.Id,
				Speed = SLLaunch.Speed, NoteSpeed = s.NoteSpeed, TimingAdjust = s.TimingAdjustData, Mirror = s.IsMirror,
				Power = SLDeck.Current.Power, Skills = SLMock.DeckSkills.ToArray(), Levels = SLMock.DeckLevels.ToArray(),
				Order = orderCards?.Select(id => Array.IndexOf(cards, id)).ToArray() ?? new int[0],
				ScreenW = Screen.width, ScreenH = Screen.height, Platform = Application.platform.ToString(), App = Application.version
			};
			Restart();
		}

		/// <summary>The live starts over (retry): the steps so far are dropped, the header kept.</summary>
		public static void Restart()
		{
			if (playing != null)
			{
				// A replay's retry plays it again from the start.
				reader = new BinaryReader(new MemoryStream(playing.Steps));
				return;
			}
			if (recHead == null) return;
			recWriter?.Dispose();
			recSteps = new MemoryStream();
			recWriter = new BinaryWriter(recSteps);
			recFrames = recTouches = 0;
		}

		private static void StopRecording()
		{
			recWriter?.Dispose();
			recWriter = null;
			recSteps = null;
			recHead = null;
		}

		/// <summary>A frame of the live: its song time (seconds) and clock, as given to LiveLogic.OnUpdate.</summary>
		public static void Frame(float songTime, double gameTime)
		{
			if (!IsRecording) return;
			recWriter.Write(StepFrame);
			recWriter.Write(songTime);
			recWriter.Write(gameTime);
			recFrames++;
		}

		/// <summary>
		/// The touches LiveLogic reads now: the device's (and recorded), or while a replay feeds the live, the recorded ones of
		/// this step. <paramref name="refresh"/>: for an input reset (LiveLogic.RefreshInput) rather than an input step.
		/// </summary>
		public static void Read(List<Touch> into, bool refresh)
		{
			into.Clear();
			if (playing != null)
			{
				if (!Driving) return;
				ReadTouches(into);
				return;
			}
			var touches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
			for (int i = 0; i < touches.Count; i++)
			{
				UnityEngine.InputSystem.EnhancedTouch.Touch t = touches[i];
				into.Add(new Touch { Id = t.touchId, Finger = t.finger.index, Phase = t.phase, Time = t.time, Position = t.screenPosition });
			}
			if (!IsRecording) return;
			// The screen the touches are on: a phone's live sets its own resolution (ScreenConfig.SetScreen), not the panel's.
			recHead.ScreenW = Screen.width;
			recHead.ScreenH = Screen.height;
			recWriter.Write(refresh ? StepRefresh : StepInput);
			recWriter.Write((byte)Mathf.Min(into.Count, 255));
			for (int i = 0; i < into.Count && i < 255; i++)
			{
				Touch t = into[i];
				recWriter.Write(t.Id);
				recWriter.Write((byte)t.Finger);
				recWriter.Write((byte)t.Phase);
				recWriter.Write(t.Time);
				recWriter.Write(t.Position.x);
				recWriter.Write(t.Position.y);
			}
			recTouches += into.Count;
		}

		/// <summary>The recording of the live that just ended (null for a replay, an auto play or none), and stops recording.</summary>
		public static Recording Take(FreeLiveResultData result)
		{
			if (!IsRecording || result == null)
			{
				StopRecording();
				return null;
			}
			recWriter.Flush();
			LivePersonalResultData my = result.myResult;
			recHead.Result = new[] { my.TotalScore, my.PerfectCount, my.GreatCount, my.GoodCount, my.BadCount, my.MissCount, my.MaxCombo };
			recHead.Frames = recFrames;
			recHead.Touches = recTouches;
			var r = new Recording { Head = recHead, Steps = recSteps.ToArray() };
			StopRecording();
			return r;
		}

		// ------------------------------------------------------------------ files

		private static string Dir => Path.Combine(Application.persistentDataPath, "user", "replays");

		private static string PathOf(long playId) => Path.Combine(Dir, playId + ".slr");

		/// <summary>Play ids with a replay (read from the folder once, then kept up to date).</summary>
		private static HashSet<long> ids;

		public static bool Has(long playId)
		{
			if (ids == null)
			{
				ids = new HashSet<long>();
				try
				{
					if (Directory.Exists(Dir))
					{
						foreach (string f in Directory.GetFiles(Dir, "*.slr"))
						{
							if (long.TryParse(Path.GetFileNameWithoutExtension(f), out long id)) ids.Add(id);
						}
					}
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
			}
			return ids.Contains(playId);
		}

		/// <summary>Saves the recording of a play (the statistics' play id) and drops the oldest past <see cref="Keep"/>.</summary>
		public static void Save(Recording r, long playId)
		{
			if (r == null) return;
			try
			{
				Directory.CreateDirectory(Dir);
				using (var buffer = new MemoryStream())
				{
					using (var gz = new GZipStream(buffer, System.IO.Compression.CompressionLevel.Optimal, true))
					using (var w = new BinaryWriter(gz))
					{
						w.Write(JsonConvert.SerializeObject(r.Head));
						w.Write(r.Steps.Length);
						w.Write(r.Steps);
					}
					// A new file per play: written whole to .tmp first, so a kill mid-write never leaves half a replay.
					string path = PathOf(playId), tmp = path + ".tmp";
					File.WriteAllBytes(tmp, buffer.ToArray());
					if (File.Exists(path)) File.Delete(path);
					File.Move(tmp, path);
				}
				ids = null;
				foreach (FileInfo old in new DirectoryInfo(Dir).GetFiles("*.slr").OrderByDescending(f => f.Name.Length).ThenByDescending(f => f.Name).Skip(Keep))
				{
					old.Delete();
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		public static Recording Load(long playId)
		{
			try
			{
				string path = PathOf(playId);
				if (!File.Exists(path)) return null;
				using (var file = File.OpenRead(path))
				using (var gz = new GZipStream(file, CompressionMode.Decompress))
				using (var r = new BinaryReader(gz))
				{
					var head = JsonConvert.DeserializeObject<Header>(r.ReadString());
					if (head == null || head.V > Format) return null;
					int n = r.ReadInt32();
					return new Recording { Head = head, Steps = r.ReadBytes(n) };
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return null;
			}
		}

		/// <summary>Deletes a play's replay (the statistics deleted the play).</summary>
		public static void Delete(long playId)
		{
			try
			{
				if (File.Exists(PathOf(playId))) File.Delete(PathOf(playId));
				ids = null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		// ------------------------------------------------------------------ playing

		/// <summary>Starts playing a recording: the next live (SLLaunch.RequestReplay) uses its deck, order and settings.</summary>
		public static void Begin(Recording r)
		{
			StopRecording();
			playing = r;
			reader = new BinaryReader(new MemoryStream(r.Steps));
			Header h = r.Head;
			SLDeck.SetOverride(new SLDeck.Settings { Power = h.Power, Skills = Fit(h.Skills), Levels = Fit(h.Levels) });
		}

		/// <summary>The replay is over (back on the panel): the deck and the settings are the player's again.</summary>
		public static void End()
		{
			if (playing == null) return;
			playing = null;
			reader = null;
			Driving = false;
			SLDeck.SetOverride(null);
		}

		private static int[] Fit(int[] a)
		{
			var r = new int[SLDeck.Members];
			if (a != null) Array.Copy(a, r, Math.Min(a.Length, r.Length));
			return r;
		}

		/// <summary>The skill order of the replay as cards of the deck (null when not replaying or it does not fit the deck).</summary>
		public static List<int> Order(int[] cards)
		{
			int[] order = playing?.Head.Order;
			if (order == null || order.Length == 0 || order.Any(i => i < 0 || i >= cards.Length)) return null;
			return order.Select(i => cards[i]).ToList();
		}

		/// <summary>The recorded settings over the player's while a replay plays (LiveSettingData.LoadFromStorage).</summary>
		public static void Apply(LiveSettingData s)
		{
			if (playing == null || s == null) return;
			s.NoteSpeed = playing.Head.NoteSpeed;
			s.TimingAdjustData = playing.Head.TimingAdjust;
			s.IsMirror = playing.Head.Mirror;
		}

		/// <summary>
		/// Feeds the live every recorded step up to the song time <paramref name="now"/> (seconds): frames to
		/// <paramref name="update"/> (LiveLogic.OnUpdate), input steps to <paramref name="input"/> (OnInput), resets to
		/// <paramref name="refresh"/> (RefreshInput). False once the recording is used up (the live goes on without input).
		/// </summary>
		public static bool Drive(float now, Action<float, double> update, Action input, Action refresh, Func<bool> stop)
		{
			if (playing == null || reader == null) return false;
			Stream s = reader.BaseStream;
			Driving = true;
			try
			{
				while (s.Position < s.Length)
				{
					long at = s.Position;
					byte step = reader.ReadByte();
					if (step == StepFrame)
					{
						float song = reader.ReadSingle();
						double clock = reader.ReadDouble();
						if (song > now)
						{
							s.Position = at;
							return true;
						}
						update(song, clock);
						if (stop()) return true;
					}
					else
					{
						pendingAt = at;
						if (step == StepRefresh) refresh();
						else input();
						if (pendingAt >= 0) SkipTouches();
						if (stop()) return true;
					}
				}
				return false;
			}
			finally
			{
				Driving = false;
			}
		}

		/// <summary>Where the step whose touches the live is about to read starts (-1 once read).</summary>
		private static long pendingAt = -1;

		private static void ReadTouches(List<Touch> into)
		{
			if (pendingAt < 0) return;
			pendingAt = -1;
			int n = reader.ReadByte();
			Header h = playing.Head;
			float sx = h.ScreenW > 0 ? Screen.width / (float)h.ScreenW : 1f, sy = h.ScreenH > 0 ? Screen.height / (float)h.ScreenH : 1f;
			for (int i = 0; i < n; i++)
			{
				int id = reader.ReadInt32();
				int finger = reader.ReadByte();
				var phase = (TouchPhase)reader.ReadByte();
				double time = reader.ReadDouble();
				float x = reader.ReadSingle(), y = reader.ReadSingle();
				into.Add(new Touch { Id = id, Finger = finger, Phase = phase, Time = time, Position = new Vector2(x * sx, y * sy) });
			}
		}

		/// <summary>A step the live did not read (it read none, e.g. a reset it skipped): moves past its touches.</summary>
		private static void SkipTouches()
		{
			pendingAt = -1;
			int n = reader.ReadByte();
			reader.BaseStream.Position += n * (4 + 1 + 1 + 8 + 4 + 4);
		}
	}
}
