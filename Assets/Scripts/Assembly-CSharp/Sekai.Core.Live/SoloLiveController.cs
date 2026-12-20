using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Sekai.APIData;
using Sekai.Live;


using Sekai.Scripts.API;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class SoloLiveController : BaseLiveController
	{
		private LiveLogic liveLogic;

		private global::System.Collections.IEnumerator coroutine;

		private global::System.Collections.Generic.List<global::Sekai.MasterInGameCutInCharactersModel> _playedCutInIds;

		private bool _isTestPlayFinishedCalled;

		public override void OnPlayedInGameCutIn(global::Sekai.MasterInGameCutInCharactersModel cutIn)
		{
			_playedCutInIds.Add(cutIn);
		}

		protected override void OnAwake()
		{
			base.OnAwake();
			BootData = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData;
			Setup();
			LoadSound();
			liveViews = global::Sekai.Live.LiveViewFactory.Create(BootData, transform);
			liveViews.Setup(this);
			this.liveLogic = new LiveLogic(liveBundleBuildData);
			this.liveLogic.Setup(liveViews: liveViews, bootData: BootData);
			global::Sekai.LiveScoreMode liveScoreMode = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData.LiveScoreMode;
			LiveLogic liveLogic = this.liveLogic;
			if (liveScoreMode == global::Sekai.LiveScoreMode.Technical)
			{
				liveLogic.SetSkillLogic(new NullSkillLogic());
				TechnicScoreLogic technicScoreLogic = new TechnicScoreLogic(liveBundleBuildData);
				this.liveLogic.SetScoreLogic(technicScoreLogic);
				int totalComboCount = this.liveLogic.scoreLogic.Score.totalComboCount;
				int scoreValueForm = technicScoreLogic.GetScoreValueForm(global::Sekai.Live.NoteResult.Perfect);
				LiveViewBase[] array = liveViews;
				int num = array.Length;
				if (num >= 1 && (long)(uint)num != 0L)
				{
					long num2 = (uint)num;
					long num3 = 0L;
					while (true)
					{
						if (num2 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						LiveViewBase liveViewBase = array[(nint)num3];
						if (liveViewBase is not null && liveViewBase is global::Sekai.Live.LiveFrontView)
						{
							(liveViewBase as global::Sekai.Live.LiveFrontView).ScoreView.ChangeScoreCalculator(ScoreGaugeCalculator.Create(scoreValueForm * totalComboCount));
							break;
						}
						if (num2 == 1L)
						{
							break;
						}
						num2 += -1L;
						num3++;
					}
				}
				technicScoreLogic.SetupScore(scoreValueForm * totalComboCount);
			}
			else
			{
				liveLogic.SetSkillLogic(new SkillLogic());
				this.liveLogic.SetScoreLogic(new ScoreLogic(liveBundleBuildData));
			}
			this.liveLogic.OnFinished += OnFinished;
			this.liveLogic.OnFailure += OnFailure;
			global::Sekai.LiveBootDataBase bootData = BootData;
			liveOutUIController.Initialize(baseCamera: BaseCamera, playMode: bootData.LivePlayMode);
			liveViews.OnLoad();
			_playedCutInIds = new global::System.Collections.Generic.List<global::Sekai.MasterInGameCutInCharactersModel>();
			StartCoroutine(LiveStart(6f));
		}

		protected override global::System.Collections.IEnumerator MusicReady()
		{
			global::Sekai.LiveBootDataBase bootData = BootData;
			currentMusicTimeMs = 0L;
			long startMusicTimeMs = bootData.MusicData.StartMusicTimeMs;
			if (startMusicTimeMs >= 1L)
			{
				currentMusicTimeMs = startMusicTimeMs;
			}
			return base.MusicReady();
		}

		protected override void OnMusicStart()
		{
			global::Sekai.LiveTransitioner.SafeFinish();
			base.OnMusicStart();
			liveViews.MusicStart(currentAudioLatencyMusicTimeMs);
		}

		protected override void OnRhythmGameStart()
		{
			liveViews.RhythmGameStart();
			LiveLogic liveLogic = this.liveLogic;
			result = LiveResult.None;
			state = State.Playing;
			liveLogic.RefreshInput();
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
			if (state == State.Playing)
			{
				UpdateMusicTime();
				if (global::Sekai.SLPlayer.SLReplay.Playing && ReplayUpdate())
				{
					return;
				}
				global::Sekai.SLPlayer.SLReplay.Frame(currentAudioLatencyMusicTimeMs - BootData.MusicData.Music.fillerSec, currentGameTime); // SekaiSL: 重放
				LogicUpdate(currentAudioLatencyMusicTimeMs - BootData.MusicData.Music.fillerSec, currentGameTime);
				LiveLogic liveLogic = this.liveLogic;
				if (liveLogic.Result == LiveResult.Failure && liveLogic.IsNotesAllFinished)
				{
					OnFinished();
				}
				LogicInput();
				liveViews.OnUpdate(currentAudioLatencyMusicTimeMs);
			}
		}

		/// <summary>SekaiSL: an error in the live's logic does not stop the input and the picture of the frame (SLFaults).</summary>
		private void LogicUpdate(float songTime, double clock)
		{
			try
			{
				liveLogic.OnUpdate(songTime, clock);
			}
			catch (global::System.Exception ex)
			{
				global::Sekai.SLPlayer.SLFaults.Report("演奏", ex, songTime);
			}
		}

		private void LogicInput()
		{
			try
			{
				if (BootData.IsAuto || global::Sekai.SLPlayer.SLLaunch.Perfect) // SekaiSL: 完美演奏 plays itself too
				{
					liveLogic.OnAutoInput();
				}
				else
				{
					liveLogic.OnInput();
				}
			}
			catch (global::System.Exception ex)
			{
				global::Sekai.SLPlayer.SLFaults.Report("触摸", ex, currentAudioLatencyMusicTimeMs - BootData.MusicData.Music.fillerSec);
			}
		}

		/// <summary>
		/// SekaiSL 重放: the recorded frames and touches whose song time has come go to the live's logic in their order (the song
		/// and the notes on screen keep the live's own clock). False once the recording is used up: the live goes on as a
		/// normal one, without input.
		/// </summary>
		private bool ReplayUpdate()
		{
			LiveLogic logic = liveLogic;
			bool finished = false;
			bool more = global::Sekai.SLPlayer.SLReplay.Drive(currentAudioLatencyMusicTimeMs - BootData.MusicData.Music.fillerSec,
				(song, clock) =>
				{
					LogicUpdate(song, clock);
					if (logic.Result == LiveResult.Failure && logic.IsNotesAllFinished)
					{
						finished = true;
						OnFinished();
					}
				},
				LogicInput, logic.RefreshInput, () => finished || state != State.Playing);
			if (!more)
			{
				return false;
			}
			if (state == State.Playing)
			{
				liveViews.OnUpdate(currentAudioLatencyMusicTimeMs);
			}
			return true;
		}

		protected override void OnSystemPause(bool pause)
		{
			if (pause)
			{
				// SekaiSL: the statistics mark this pause as an interruption (SLTiming).
				global::Sekai.SLPlayer.SLTiming.SystemPause = true;
				try
				{
					OnPause();
				}
				finally
				{
					global::Sekai.SLPlayer.SLTiming.SystemPause = false;
				}
			}
		}

		protected override void OnPause()
		{
			if ((state | State.Pause) != State.Resume || result != LiveResult.None || (BootData.MusicData.IsTestPlay && _isTestPlayFinishedCalled))
			{
				return;
			}
			PauseLive();
			global::Sekai.SLPlayer.SLTiming.Paused(currentMusicTimeMs); // SekaiSL: pauses in the statistics
			// SekaiSL: consecutive auto live (AutoLiveUtility) is cropped.
			ShowPauseDialog();
		}

		public void ShowPauseDialog()
		{
			if (BootData.MusicData.IsTestPlay)
			{
				liveOutUIController.ShowMusicScoreMakerTestPlayPauseDialog(OnResume, OnReturnToMusicScoreMaker, OnTestPlayRetryConfirm);
			}
			else
			{
				liveOutUIController.ShowPauseDialog(OnResume, OnRetireConfirm, OnRetryConfirm);
			}
		}

		private void OnReturnToMusicScoreMaker()
		{
			liveOutUIController.Destroy();
			global::Sekai.LiveBootDataBase bootData = BootData;
			state = State.Exit;
			result = LiveResult.None;
			SetFinish(0f, 0f, bootData.MusicData.IsTestPlay ? 0.1f : 2f);
		}

		public void ShowConsecutiveAutoLiveRetireDialog()
		{
			liveOutUIController.ShowConsecutiveAutoLiveConfirmRetireDialog(OnRetireByMySelf, OnResume);
		}

		public void PauseLive()
		{
			if ((state | State.Pause) == State.Resume && result == LiveResult.None)
			{
				global::System.Collections.IEnumerator enumerator = coroutine;
				state = State.Pause;
				if (enumerator != null)
				{
					StopCoroutine(enumerator);
				}
				currentMusicTimeMs = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetAudioSyncedUnityTimer();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PauseIngame(currentMusicTimeMs);
				liveViews.Pause(currentAudioLatencyMusicTimeMs);
			}
		}

		protected override void OnResume()
		{
			global::Sekai.SLPlayer.SLTiming.Resumed(); // SekaiSL
			global::Sekai.LiveOutUIController liveOutUIController = base.liveOutUIController;
			state = State.Resume;
			liveOutUIController.Destroy();
			liveViews.Countdown(); // SekaiSL: no consecutive auto live (AutoLiveUtility cropped)
			coroutine = ResumeCoroutine();
			StartCoroutine(coroutine);
		}

		public void ResumeNoCountDown()
		{
			global::Sekai.SLPlayer.SLTiming.Resumed(); // SekaiSL
			global::Sekai.LiveOutUIController liveOutUIController = base.liveOutUIController;
			state = State.Resume;
			liveOutUIController.Destroy();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumeIngame(currentMusicTimeMs);
			LiveViewBase[] array = liveViews;
			state = State.Playing;
			array.Resume(currentAudioLatencyMusicTimeMs);
			liveLogic.RefreshInput();
		}

		protected override void OnRetry()
		{
			global::Sekai.SLPlayer.SLTiming.Reset(); // SekaiSL: the retry starts the 统计 notes over
			global::Sekai.SLPlayer.SLReplay.Restart(); // and the 重放 recording
			global::Sekai.SLPlayer.SLFaults.Reset();
			if (BootData.MusicData.IsTestPlay)
			{
				_isTestPlayFinishedCalled = false;
				state = State.Wait;
				RetryProcess(useTechnicalScore: false);
				onFinishRetryAPI();
			}
			else
			{
				state = State.Wait;
				// SekaiSL: no server. Do what the retry APIs' callbacks do (ExecuteTournamentLiveRetryAPI / ExecuteSoloLiveRetryAPI),
				// keeping the score mode the live started with (SL plays with the technical score).
				RetryProcess(useTechnicalScore: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData.LiveScoreMode == global::Sekai.LiveScoreMode.Technical);
				onFinishRetryAPI();
			}
			_playedCutInIds = new global::System.Collections.Generic.List<global::Sekai.MasterInGameCutInCharactersModel>();
		}

		public void RetryProcess(bool useTechnicalScore)
		{
			liveOutUIController.Destroy();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Stop(cueId, requireCallBack: true);
			this.liveLogic = null;
			this.liveLogic = new LiveLogic(liveBundleBuildData);
			this.liveLogic.Setup(liveViews: liveViews, bootData: BootData);
			LiveLogic liveLogic = this.liveLogic;
			if (useTechnicalScore)
			{
				liveLogic.SetSkillLogic(new NullSkillLogic());
				TechnicScoreLogic technicScoreLogic = new TechnicScoreLogic(liveBundleBuildData);
				this.liveLogic.SetScoreLogic(technicScoreLogic);
				int totalComboCount = this.liveLogic.scoreLogic.Score.totalComboCount;
				technicScoreLogic.SetupScore(technicScoreLogic.GetScoreValueForm(global::Sekai.Live.NoteResult.Perfect) * totalComboCount);
			}
			else
			{
				liveLogic.SetSkillLogic(new SkillLogic());
				this.liveLogic.SetScoreLogic(new ScoreLogic(liveBundleBuildData));
			}
			this.liveLogic.OnFinished += OnFinished;
			this.liveLogic.OnFailure += OnFailure;
		}

		private void onFinishRetryAPI()
		{
			liveViews.Retry();
			StartCoroutine(LiveStart(6f));
		}

		private global::System.Collections.IEnumerator ResumeCoroutine()
		{
			liveLogic.RefreshInput();
			yield return new global::UnityEngine.WaitForSeconds(3f);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumeIngame(currentMusicTimeMs);
			LiveViewBase[] array = liveViews;
			state = State.Playing;
			array.Resume(currentAudioLatencyMusicTimeMs);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetAudioSyncedUnityTimer(cueId);
		}

		protected override void OnFinished()
		{
			if (BootData.MusicData.IsTestPlay)
			{
				OnTestPlayFinished();
			}
			else
			{
				base.OnFinished();
			}
		}

		private void OnTestPlayFinished()
		{
			if (!_isTestPlayFinishedCalled && state != State.Exit)
			{
				_isTestPlayFinishedCalled = true;
				state = State.Wait;
				// SekaiSL: the full combo check and its hash only serve publishing, which is cropped.
				liveOutUIController.ShowMusicScoreMakerTestPlayFinishDialog(Retry, CallPreExit);
			}
		}

		private void OnFailure()
		{
			currentMusicTimeMs = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetAudioSyncedUnityTimer();
		}

		protected void OnRetireByMySelf()
		{
			liveOutUIController.Destroy();
			result = LiveResult.Retire;
			PreExit(0f, 0f);
		}

		protected override void OnRetire()
		{
			liveOutUIController.Destroy();
			result = LiveResult.Failure;
			PreExit();
		}

		private void OnRetireConfirm()
		{
			liveOutUIController.ShowConfirmRetireDialog(OnRetireByMySelf, OnConfirmCancel);
		}

		private void OnConfirmCancel()
		{
			liveOutUIController.ShowPauseDialog(OnResume, OnRetireConfirm, OnRetryConfirm);
		}

		private void OnRetryConfirm()
		{
			liveOutUIController.ShowConfirmRetryDialog(OnRetry, OnConfirmCancel);
		}

		private void OnTestPlayRetryConfirm()
		{
			liveOutUIController.ShowConfirmRetryDialog(OnRetry, OnTestPlayConfirmCancel);
		}

		private void OnTestPlayConfirmCancel()
		{
			liveOutUIController.ShowMusicScoreMakerTestPlayPauseDialog(OnResume, OnReturnToMusicScoreMaker, OnTestPlayRetryConfirm);
		}

		public override void PreExit(float delay = 0f, float waitTime = 4f)
		{
			if (state != State.Exit)
			{
				LiveResult liveResult = result;
				state = State.Exit;
				if (liveResult == LiveResult.None)
				{
					LiveResult liveResult2 = liveLogic.Result;
					result = ((liveResult2 != LiveResult.Failure) ? liveResult2 : LiveResult.Clear);
				}
				SetFinish(delay, waitTime, BootData.MusicData.IsTestPlay ? 0.1f : 2f);
			}
		}

		private void SetFinish(float delay, float waitTime, float finishWaitSeconds)
		{
			liveLogic.OnFinished -= OnFinished;
			liveLogic.OnFailure -= OnFailure;
			global::CP.DelayCall.Reserve(delay, () =>
			{
				SoloLiveController soloLiveController = this;
				soloLiveController.StartCoroutine(soloLiveController.ResultAnim(waitTime, finishWaitSeconds));
			});
		}

		/// <summary>
		/// SekaiSL: the game shows the result when the song ends, a few seconds after the last note of its own charts. A chart
		/// of the library can stop minutes before its song does: then the live ends soon after the chart and the song fades out.
		/// </summary>
		private const float LongestChartOutro = 12f, ShortOutro = 5f;

		private global::System.Collections.IEnumerator ResultAnim(float waitTime = 4f, float finishWaitSeconds = 2f)
		{
			liveViews.Result(GetLiveResultAnimationType());
			bool cut = BootData.IsCustomMusicScore && waitTime > LongestChartOutro;
			yield return new global::UnityEngine.WaitForSeconds(cut ? ShortOutro : waitTime);
			if (cut)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopIngameBGMWithFade(finishWaitSeconds);
			}
			liveViews.Finish(finishWaitSeconds);
			yield return new global::UnityEngine.WaitForSeconds(finishWaitSeconds);
			yield return null;
			Exit();
		}

		protected override void OnExit()
		{
			base.OnExit();
			liveViews.Finish3D();
			global::Sekai.SceneManager instance;
			global::Sekai.SceneManager.Scene scene;
			global::Sekai.FreeLiveBootData freeLiveBootData;
			if (BootData.MusicData.IsTestPlay)
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance;
				scene = global::Sekai.SceneManager.Scene.MusicScoreMaker;
			}
			else
			{
				if (result < LiveResult.Clear)
				{
					freeLiveBootData = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData;
					if (freeLiveBootData != null)
					{
						global::Sekai.OutGameController.BootData.BootScreenType = global::Sekai.MenuScreenType.Home;
					}
					else
					{
						global::Sekai.OutGameController.BootData.BootScreenType = global::Sekai.MenuScreenType.Home;
					}
				}
				else
				{
					ScoreLogic scoreLogic = liveLogic.scoreLogic;
					int lateCount = scoreLogic.Score.lateCount;
					int flickCount = scoreLogic.Score.flickCount;
					int life = scoreLogic.Score.life;
					int maxCombo = scoreLogic.Score.maxCombo;
					int fastCount = scoreLogic.Score.fastCount;
					int totalScore = scoreLogic.Score.totalScore;
					int perfectCount = scoreLogic.Score.perfectCount;
					int greatCount = scoreLogic.Score.greatCount;
					int goodCount = scoreLogic.Score.goodCount;
					int autoCount = scoreLogic.Score.autoCount;
					int badCount = scoreLogic.Score.badCount;
					int missCount = scoreLogic.Score.missCount;
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveResultData = new global::Sekai.FreeLiveResultData(totalScore, perfectCount, greatCount, goodCount, badCount, missCount, autoCount, maxCombo, fastCount, lateCount, flickCount, life, liveLogic.TapCount, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData.IsAuto, _playedCutInIds);
					global::Sekai.OutGameController.BootData.BootScreenType = global::Sekai.MenuScreenType.FreeLiveResult;
				}
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance;
				scene = global::Sekai.SceneManager.Scene.OutGame;
			}
			instance.RequestScene(scene);
		}

		private LiveResultAnimationType GetLiveResultAnimationType()
		{
			if (!BootData.MusicData.IsTestPlay)
			{
				LiveResult liveResult = result;
				if ((uint)liveResult < 2u)
				{
					return LiveResultAnimationType.None;
				}
				switch (liveResult)
				{
				case LiveResult.Failure:
					return LiveResultAnimationType.Failure;
				default:
					global::UnityEngine.Debug.LogError($"不正なライブ結果です。演出の種別が特定出来ません > {liveResult}");
					return LiveResultAnimationType.None;
				case LiveResult.Clear:
					if (liveLogic.IsAllPerfectCombo)
					{
						return LiveResultAnimationType.AllPerfect;
					}
					if (liveLogic.IsPerfectCombo)
					{
						return LiveResultAnimationType.FullCombo;
					}
					return (liveLogic.scoreLogic.Score.life != 0) ? LiveResultAnimationType.Clear : LiveResultAnimationType.LifeZero;
				}
			}
			return LiveResultAnimationType.None;
		}

		private void OnDestroy()
		{
			liveViews.OnUnload();
		}
	}
}
