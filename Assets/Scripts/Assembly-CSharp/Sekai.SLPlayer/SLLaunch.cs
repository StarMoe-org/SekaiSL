using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// What the start panel asked OutGame to do. OutGameController hands control here instead of building the home screen:
	/// start a solo live (an official chart, or a chart from SekaiSL's library), or (back from a live or the editor) collect
	/// the result and go back to the panel. The editor (譜面メーカー) runs in its own scene and leaves through OutGame.
	/// </summary>
	public static class SLLaunch
	{
		public enum Kind
		{
			None,
			Play,
			PlayChart
		}

		/// <summary>How the last live ended, for the panel.</summary>
		public sealed class Outcome
		{
			public int MusicId;
			public int VocalId;
			public string Difficulty;
			public bool Auto;
			/// <summary>完美演奏 (see SLLaunch.Perfect); Auto is set too.</summary>
			public bool Perfect;
			/// <summary>How early or late each note was pressed (SLTiming); null for auto plays.</summary>
			public SLTiming.Data Timing;
			/// <summary>Playback speed of the live (1 = normal).</summary>
			public float Speed = 1f;
			/// <summary>The library chart played (null for an official chart).</summary>
			public string ChartId;
			/// <summary>Null when the live was retired or failed (the game only builds a result for a clear).</summary>
			public FreeLiveResultData Result;
			/// <summary>The live's 重放 recording (null for a replay, an auto play, or no result).</summary>
			public SLReplay.Recording Recording;
			/// <summary>For a replay: the recording's header (its original result, to compare); null otherwise.</summary>
			public SLReplay.Header Replayed;
			/// <summary>The errors inside the live (SLFaults) as text; null when there were none.</summary>
			public string Faults;
		}

		public static Kind Pending { get; private set; }

		public static int MusicId { get; private set; }

		public static int VocalId { get; private set; }

		public static string Difficulty { get; private set; }

		public static bool Auto { get; private set; }

		/// <summary>
		/// 完美演奏: the game's auto input, but each note judged as a press right on time (JustPerfect, as LiveConfig judges an
		/// offset of 0) instead of AUTO, so the live plays as a normal one: no AUTO marks, the normal score and the deck's
		/// skills, an ALL PERFECT at the end. Auto is set too: the keys stay off and it is not a record.
		/// Read by SoloLiveController.OnUpdate and the notes' AutoJudgment.
		/// </summary>
		public static bool Perfect { get; private set; }

		private const string PrefSpeed = "SL_PLAY_SPEED";

		/// <summary>The 演奏速度 setting: the song slower or faster with its pitch kept (BGMPlayer.PrepareIngameSpeed, 0.5–2).</summary>
		public static float SpeedSetting
		{
			get => Mathf.Clamp(PlayerPrefs.GetFloat(PrefSpeed, 1f), BGMPlayer.MinStretchSpeed, BGMPlayer.MaxStretchSpeed);
			set
			{
				PlayerPrefs.SetFloat(PrefSpeed, Mathf.Clamp(Mathf.Round(value * 20f) / 20f, BGMPlayer.MinStretchSpeed, BGMPlayer.MaxStretchSpeed));
				PlayerPrefs.Save();
			}
		}

		private const string PrefNoteFollows = "SL_NOTE_FOLLOWS_SPEED";

		/// <summary>音符流速跟着变速 (on unless turned off): see <see cref="FollowSpeed"/>.</summary>
		public static bool NoteSpeedFollows
		{
			get => PlayerPrefs.GetInt(PrefNoteFollows, 1) != 0;
			set
			{
				PlayerPrefs.SetInt(PrefNoteFollows, value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		/// <summary>
		/// As the live loads (BaseLiveController, after LiveConfig.CacheSpeedTime is cleared). The notes stay on screen for a
		/// span of song time, so at speed s they would take 1/s as long in real time; with <see cref="NoteSpeedFollows"/> that
		/// span is scaled by s, and the notes come down as fast as at 1× (farther apart when slower).
		/// </summary>
		public static void FollowSpeed(float noteSpeed)
		{
			if (Mathf.Approximately(Speed, 1f) || !NoteSpeedFollows) return;
			Sekai.Live.LiveConfig.CacheSpeedTime = Sekai.Live.LiveConfig.GetNoteDisplayOffsetTime(noteSpeed) * Speed;
		}

		/// <summary>
		/// Speed of the live being played (the setting when it started); 1 in the editor's test plays.
		/// The song runs through CRI's time stretch (BaseLiveController's BGM start), and the live follows the song's clock
		/// (GetAudioSyncedUnityTimer), so the notes and the judge windows slow down or speed up with it.
		/// </summary>
		public static float Speed => InEditor ? 1f : speed;

		private static float speed = 1f;

		/// <summary>The library chart being played, or null for an official chart.</summary>
		public static SLCharts.Entry Chart { get; private set; }

		/// <summary>True while the editor is open (from the panel until it leaves through OutGame).</summary>
		public static bool InEditor { get; private set; }

		/// <summary>The library chart the editor last saved, for the panel to show after the editor closes.</summary>
		private static string editedChart;

		public static string TakeEditedChart()
		{
			string id = editedChart;
			editedChart = null;
			return id;
		}

		/// <summary>The live that just ended, until the panel takes it (TakeOutcome).</summary>
		private static Outcome outcome;

		/// <summary>True while a live started from the panel has not come back yet.</summary>
		private static bool inLive;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		/// <summary>The menu sounds OutGame loads synchronously when it starts (OutGameController).</summary>
		private const string MenuSoundBundle = "sound/menu/menu_common";

		/// <summary>
		/// Downloads what a live of this song loads before (or outside) its own download step: the game's pre-download lists
		/// (BootAssetUtility, the screens before a live fetch them in the game), its download list, the menu sounds and the
		/// song's charts (part of the game's first download). A browser cannot load a missing bundle synchronously.
		/// </summary>
		public static async UniTask PrepareLiveAsync(int musicId, int vocalId, string difficulty, Action<string, float> onProgress, CancellationToken ct)
		{
			await SLSongs.PrepareAsync(musicId, ct);
			await DownloadAsync(LiveBundles(musicId, vocalId, difficulty), onProgress, ct);
		}

		/// <summary>What a live of this song loads, all in all (without dependencies). Nothing starts.</summary>
		public static List<string> LiveBundles(int musicId, int vocalId, string difficulty)
		{
			var names = new List<string> { MenuSoundBundle, AssetBundleNames.GetLiveMusicScoreName(musicId.ToString("0000") + "_01") };
			names.AddRange(LiveLookBundles());
			try
			{
				var boot = new FreeLiveBootData(musicId, difficulty, vocalId, SLMock.DeckId, LivePlayMode.Free, LiveMusicData.CollaborationModeState.Off);
				boot.LiveEventData = SkillLottery(false, false);
				boot.LiveScoreMode = LiveScoreMode.Normal;
				boot.SetLiveMode(LiveSettingData.LiveModeType.Low);
				names.AddRange(BootAssetUtility.GetPrePreDownloadAssetBundleNameList(boot));
				names.AddRange(BootAssetUtility.GetPreDownloadAssetBundleNameList(boot));
				names.AddRange(BootAssetUtility.GetDownloadAssetBundleNameList(boot));
			}
			catch (Exception ex)
			{
				// The live's own loading screen still downloads its list.
				Debug.LogException(ex);
			}
			return names;
		}

		/// <summary>What the editor loads synchronously: the song's charts and audio, its jacket, the 2D background, the note / effect / sound bundles.</summary>
		public static async UniTask PrepareEditorAsync(int musicId, int vocalId, Action<string, float> onProgress, CancellationToken ct)
		{
			await SLSongs.PrepareAsync(musicId, ct);
			var names = new List<string>
			{
				MenuSoundBundle, AssetBundleNames.GetLiveMusicScoreName(musicId.ToString("0000") + "_01"),
				AssetBundleNames.GetLive2dModeBackGroundAssetBundleName("default")
			};
			names.AddRange(LiveLookBundles());
			MasterMusicAll music = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			if (music != null)
			{
				if (music.music != null) names.Add(AssetBundleNames.GetMusicJacketName(music.music.assetbundleName));
				MasterMusicVocal vocal = (music.musicVocals ?? new MasterMusicVocal[0]).FirstOrDefault(v => v.id == vocalId);
				if (vocal != null) names.Add(AssetBundleNames.GetLiveMusicName(vocal.assetbundleName));
			}
			await DownloadAsync(names, onProgress, ct);
		}

		/// <summary>The bundles of the player's note skin, effects and sounds (as LiveConfig.LoadOptionData picks them), and the live's own effects.</summary>
		private static IEnumerable<string> LiveLookBundles()
		{
			LiveSettingData s = LiveSettingData.LoadFromStorage();
			yield return Sekai.Live.LiveConfig.GetNoteBundleName(s?.NoteSkinIndex ?? 0);
			yield return Sekai.Live.LiveConfig.GetEffectBundleName(s?.NoteEffect ?? 0);
			yield return Sekai.Live.LiveConfig.GetFeverBundleName(s?.FeverEffectTypeIndex ?? 0);
			yield return AssetBundleNames.GetLiveNoteSeAssetPathName(Sekai.Live.LiveConfig.GetNoteSeName(s?.NoteSeIndex ?? 0));
			yield return AssetBundleNames.GetLiveSEBundleName("default");
			yield return Sekai.Live.LiveConfig.SkillBundleName;
			yield return Sekai.Live.LiveConfig.ResultBundleName;
			yield return Sekai.Live.LiveConfig.CutinBundleName;
		}

		/// <summary>The skin, effects and sounds as they are set: they belong to every song's files.</summary>
		public static string LookKey() => string.Join("|", LiveLookBundles());

		private static async UniTask DownloadAsync(List<string> names, Action<string, float> onProgress, CancellationToken ct)
		{
			names.RemoveAll(SLSongs.OwnBundle);
			List<string> missing = SLCdn.GetMissingBundles(names);
			if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, onProgress, ct);
		}

		public static void RequestPlay(int musicId, int vocalId, string difficulty, bool auto, bool perfect = false)
		{
			Perfect = auto && perfect;
			Pending = Kind.Play;
			Chart = null;
			MusicId = musicId;
			VocalId = vocalId;
			Difficulty = difficulty;
			Auto = auto;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		/// <summary>
		/// 重放 a recorded play: its song (or library chart) again, the live fed by the recording (SLReplay) on its deck, skill
		/// order, speed and settings.
		/// </summary>
		public static void RequestReplay(SLReplay.Recording r, SLCharts.Entry chart)
		{
			SLReplay.Begin(r);
			if (chart != null) RequestPlayChart(chart, false);
			else RequestPlay(r.Head.MusicId, r.Head.VocalId, r.Head.Difficulty, false);
		}

		/// <summary>Plays a chart of the library (the game's custom score path: FreeLiveBootData.IsCustomMusicScore).</summary>
		public static void RequestPlayChart(SLCharts.Entry chart, bool auto, bool perfect = false)
		{
			Perfect = auto && perfect;
			Pending = Kind.PlayChart;
			Chart = chart;
			MusicId = chart.MusicId;
			VocalId = chart.VocalId;
			Difficulty = string.IsNullOrEmpty(chart.Difficulty) || chart.Difficulty == "none" ? "master" : chart.Difficulty;
			Auto = auto;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		/// <summary>
		/// Opens the game's editor scene the way the game's create screens do (MusicScoreMakerEntryPoint.BootData).
		/// With a chart: its data. Without: the song's official chart of that difficulty, or (difficulty "none") an empty chart
		/// on the song's official timing (MusicScoreMakerPresenter.LoadMusicScoreMakerData).
		/// </summary>
		public static void OpenEditor(SLCharts.Entry chart, int musicId, string difficulty, int vocalId)
		{
			Perfect = false; // the editor's test plays are its own
			var arg = new Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker.BootArg
			{
				musicId = chart?.MusicId ?? musicId,
				difficulty = chart?.Difficulty ?? difficulty,
				// The editor plays the song's vocal (MusicScoreMakerPresenter.MusicReady): it needs one the song has.
				vocalId = SLCharts.ValidVocal(chart?.MusicId ?? musicId, chart?.VocalId ?? vocalId),
				MusicScoreMakerData = chart != null ? SLCharts.Load(chart) : null
			};
			SLCharts.Editing = chart;
			SLCharts.NewTitle = chart == null ? SLCharts.DefaultTitle(musicId, difficulty) + (difficulty == "none" ? " 新谱面" : " 改编") : null;
			SLCharts.NewSource = chart == null ? (difficulty == "none" ? "new:" + musicId : $"official:{musicId}:{difficulty}") : null;
			Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerEntryPoint.BootData = new Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerEntryPoint.MusicScoreMakerBootData { bootData = arg };
			Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.SoloLive;
			InEditor = true;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.MusicScoreMaker);
		}

		public static void BackToPanel()
		{
			Pending = Kind.None;
			ScreenManager.Instance.OnBackUIScreenOverride = null;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
		}

		public static Outcome TakeOutcome()
		{
			Outcome o = outcome;
			outcome = null;
			return o;
		}

		/// <summary>Called by OutGameController.CreateScreen once OutGame is up.</summary>
		public static void OnOutGameReady()
		{
			Kind kind = Pending;
			Pending = Kind.None;
			if (kind == Kind.Play || kind == Kind.PlayChart)
			{
				Play();
				return;
			}
			if (InEditor)
			{
				// The editor leaves through OutGame (MusicScoreMakerUtility.RequestTransitionToOutGame, MusicScoreMakerTop).
				InEditor = false;
				CP.SingletonMonoBehaviour<SoundManager>.Instance.BGMPlayer.PrepareIngameSpeed(1f);
				// The game's OutGame screens replace the editor's playing song with their own BGM; the panel has none, so the
				// song (SoundManager's ingame player, MusicScoreMakerPresenter.PlayMusic) would play on.
				CP.SingletonMonoBehaviour<SoundManager>.Instance.StopIngame();
				editedChart = SLCharts.Editing?.Id;
				SLCharts.Editing = null;
				SLCharts.Reload();
			}
			if (inLive)
			{
				// The song's own pool again for the panel's previews and the editor (the live may have used the time stretch).
				CP.SingletonMonoBehaviour<SoundManager>.Instance.BGMPlayer.PrepareIngameSpeed(1f);
				// Back from the live: SoloLiveController.OnExit left a FreeLiveResultData and BootScreenType FreeLiveResult
				// for a clear (Home otherwise). The game's result screen posts the result to the server; SL shows it on the panel.
				inLive = false;
				outcome = new Outcome
				{
					MusicId = MusicId,
					VocalId = VocalId,
					Difficulty = Difficulty,
					Auto = Auto,
					Perfect = Perfect,
					Timing = SLTiming.Take(),
					Faults = SLFaults.Take(),
					Speed = speed,
					ChartId = Chart?.Id,
					Result = OutGameController.BootData.BootScreenType == MenuScreenType.FreeLiveResult ? Users.FreeLiveResultData : null
				};
				outcome.Recording = SLReplay.Take(outcome.Result);
				outcome.Replayed = SLReplay.PlayingHead;
				SLReplay.End();
				Users.FreeLiveResultData = null;
			}
			BackToPanel();
		}

		/// <summary>
		/// What the server's live start sends for a solo live (its "skills", read by LiveEventData): the five members' skills in
		/// a random order, then the leader's as the sixth (the encore). No combo cut-ins.
		/// </summary>
		private static LiveEventData SkillLottery(bool auto, bool starting = true)
		{
			int[] cards = SLMock.DeckCardIds;
			if (cards.Length == 0) return new LiveEventData();
			var random = new System.Random();
			// 重放: the recorded order.
			List<int> order = SLReplay.Order(cards) ?? cards.OrderBy(_ => random.Next()).Append(cards[0]).ToList();
			if (starting) SLReplay.LiveStarting(Auto, order);
			try
			{
				return new LiveEventData(order.Select((id, i) => new IngameLotterySkill { seq = i + 1, cardId = id }).ToArray(), SLMock.DeckId, auto);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return new LiveEventData();
			}
		}

		/// <summary>
		/// Starts the live the way the game's score editor starts a test play (MusicScoreMakerPresenter.SetFreeLiveBootData,
		/// game 7.1.0): a solo FreeLiveBootData on the account's deck, no lottery skills and no combo cut-ins
		/// (LiveEventData() holds the same empty arrays the editor passes), no server call.
		/// SekaiSL's own choices: not a test play (the game's result path, not the editor's), the game's normal score with the
		/// deck's skills (LiveScoreMode.Normal; SLMock's deck of fully grown cards), and the plain 2D background (LiveModeType.Low).
		/// </summary>
		private static void Play()
		{
			// 120 帧 (LiveSettingData.Use120FPS): the display must already run at a multiple of 120 when the live's
			// FramerateUtility.SetFrameRate reads its rate. The window asks for that mode, and the frame rate goes to 120
			// before the live loads too (the system holds the display at the rate the app's frames come at); the panel
			// gives both back (SLBootDashboard.Start).
			bool want120 = LiveSettingData.LoadFromStorage()?.Use120FPS == true;
			if (SLAndroidFiles.RefreshRate(want120 ? 120f : 0f, true) > 0f) Application.targetFrameRate = 120;
			SLTiming.Reset();
			SLFaults.Reset();
			SLMock.Refresh();
			float wanted = SLReplay.PlayingHead?.Speed ?? SpeedSetting;
			speed = BGMPlayer.CanPlayAtSpeed(wanted) ? wanted : 1f;
			var boot = new FreeLiveBootData(MusicId, Difficulty, VocalId, SLMock.DeckId, LivePlayMode.Free, LiveMusicData.CollaborationModeState.Off);
			boot.LiveEventData = SkillLottery(Auto && !Perfect);
			boot.MVQualityType = LiveSettingData.LoadFromStorage()?.QualityType ?? MVQualityType.Default;
			boot.IsAuto = Auto && !Perfect;
			// 卡组 settings: the total power the score is worked out from (ScoreLogic reads DeckData.TotalPowerIncludeBuff).
			if (SLDeck.Current.Power > 0 && boot.DeckData != null) boot.DeckData.TotalPowerIncludeBuff = SLDeck.Current.Power;
			boot.LiveScoreMode = LiveScoreMode.Normal;
			boot.SetLiveMode(LiveSettingData.LiveModeType.Low);
			if (Chart != null)
			{
				// As the editor's test play builds it, but a normal play: the chart's notes instead of the song's SUS.
				Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data;
				try
				{
					data = SLCharts.Load(Chart);
				}
				catch (System.Exception ex)
				{
					Debug.LogException(ex);
					BackToPanel();
					return;
				}
				var bundle = Resources.Load<Sekai.Live.LiveBundleBuildData>(Sekai.Live.LiveConfig.ConfigBundleNamePath);
				boot.IsCustomMusicScore = true;
				boot.CustomMusicScoreTitle = Chart.Title;
				boot.CustomMusicScoreAuthorName = Chart.Author ?? string.Empty;
				SLFonts.Cover(Chart.Title, Chart.Author);
				boot.MusicData.MusicScore = data.ToMusicScore(bundle, null, LiveSettingData.LoadFromStorage()?.IsMirror ?? false);
			}
			Users.FreeLiveBootData = boot;
			Users.FreeLiveResultData = null;
			Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.SoloLive;
			inLive = true;
			ScreenManager.Instance.AddScreen(MenuScreenType.LiveLoading);
			ScreenManager.Instance.GetLayerComponent<ScreenLayerLiveLoading>(MenuScreenType.LiveLoading).OnFinishedDownloadError = () =>
			{
				Debug.LogError("[SekaiSL] live loading failed, back to the panel");
				inLive = false;
				BackToPanel();
			};
		}
	}
}
