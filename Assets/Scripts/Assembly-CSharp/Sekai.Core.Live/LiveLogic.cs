using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Sekai.Live;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Utilities;

namespace Sekai.Core.Live
{
	public class LiveLogic
	{
		[global::System.SerializableAttribute]
		public class InputTmp
		{
			public global::Sekai.Live.LiveTouch Touch;

			[global::System.NonSerializedAttribute]
			public float Lane;

			[global::System.NonSerializedAttribute]
			public global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> CandidateNotes;

			public InputTmp()
			{
				Touch.musicTime = 0f;
				Lane = 0f;
				Touch.fingerId = 0;
				Touch.touchId = 0;
				Touch.delta.x = 0f;
				Touch.delta.y = 0f;
				Touch.worldPosition.x = 0f;
				Touch.worldPosition.y = 0f;
				Touch.worldPosition.z = 0f;
				Touch.phase = UnityEngine.InputSystem.TouchPhase.None;
				CandidateNotes = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>(4);
			}

			public InputTmp(InputTmp source)
			{
				Touch = source.Touch;
				Lane = source.Lane;
				CandidateNotes = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>(4);
			}
		}

		[global::System.SerializableAttribute]
		public class InputLogInfo
		{
			public global::System.Collections.Generic.List<global::Sekai.Live.LiveTouch> buffer;

			public InputLogInfo(global::Sekai.Live.LiveTouch[] buffer)
			{
				this.buffer = new global::System.Collections.Generic.List<global::Sekai.Live.LiveTouch>(buffer);
			}
		}

		private const int InputTmpCount = 128;

		private const int MAX_FINGER_COUNT = 10;

		private const int TARGET_FPS = 60;

		private const int MAX_MUSIC_TIME_SEC = 190;

		private global::Sekai.LiveBootDataBase bootData;

		private LiveViewBase[] liveViews;

		private global::Sekai.Live.MusicScore musicScore;

		private global::Sekai.Live.EventBase[] eventArray;

		private global::Sekai.Live.NoteBase[] noteArray;

		private global::Sekai.Live.NoteBase[] highSpeedNoteArray;

		internal ScoreLogic scoreLogic;

		private SkillLogic skillLogic;

		private int noteStartIndex;

		private int highSpeedNoteStartIndex;

		private global::System.Collections.Generic.Dictionary<int, (double time, global::UnityEngine.InputSystem.TouchPhase phase)> lastTouches = new global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.InputSystem.TouchPhase)>(global::Sekai.NativeInput.Fingers.Count);

		private global::Sekai.Live.MusicScoreInfo currentFrameInfo;

		private float noteDisplayTimeOffset;

		private global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> judgmentNoteList = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>();

		private global::System.Action<global::Sekai.Live.EventBase> noteEventResultCallback;

		private LiveResult result;

		private global::Sekai.Live.LiveBundleBuildData liveBundleBuildData;

		private InputTmp[] inputTmpArray = new InputTmp[128];

		private global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveLogic.InputTmp> activeInputList = new global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveLogic.InputTmp>(128);

		private global::UnityEngine.Camera calcCamera;

		private InputLogInfo recordedInputLogger;

		private double currentGameTime;

		private global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> connectionNoteList = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>(5);

		private global::System.Collections.Generic.Dictionary<int, (double time, global::UnityEngine.Vector2 position)> touchPositionList = new global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.Vector2)>(10);

		private global::System.Collections.Generic.List<int> usedFingerList = new global::System.Collections.Generic.List<int>(10);

		private global::System.Collections.Generic.Dictionary<int, double> InputedNormalNoteTouch = new global::System.Collections.Generic.Dictionary<int, double>(10);

		private float seBaseVolume;

		private float seScoreVolume = 1f;

		public LiveScore Score => scoreLogic.Score;

		public bool IsNotesAllFinished
		{
			get
			{
				global::Sekai.Live.NoteBase[] array = noteArray;
				if (noteStartIndex < array.Length)
				{
					return false;
				}
				global::Sekai.Live.NoteBase[] array2 = highSpeedNoteArray;
				return highSpeedNoteStartIndex >= array2.Length;
			}
		}

		public bool IsAllPerfectCombo => scoreLogic.IsAllPerfectCombo;

		public bool IsPerfectCombo => scoreLogic.IsPerfectCombo;

		public LiveResult Result
		{
			get
			{
				return result;
			}
			private set
			{
				if (result != value)
				{
					result = value;
					LiveResult liveResult;
					if (value != LiveResult.Failure)
					{
						liveResult = value;
					}
					else
					{
						global::CP.SystemUtility.SafeCallback(this.OnFailure);
						liveResult = result;
					}
					if (liveResult >= LiveResult.Clear)
					{
						global::CP.SystemUtility.SafeCallback(this.OnFinished);
					}
				}
			}
		}

		public int TapCount { get; private set; }

		public event global::System.Action OnFailure;

		public event global::System.Action OnFinished;

		public LiveLogic(global::Sekai.Live.LiveBundleBuildData data)
		{
			liveBundleBuildData = data;
		}

		public void Setup(global::Sekai.LiveBootDataBase bootData, LiveViewBase[] liveViews)
		{
			this.liveViews = liveViews;
			this.bootData = bootData;
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			global::Sekai.VolumeSettingData liveVolume = applicationLocalSettings.LiveVolume;
			if (liveVolume == null)
			{
				applicationLocalSettings.LiveVolume = applicationLocalSettings.SetupLiveVolume();
				liveVolume = applicationLocalSettings.LiveVolume;
			}
			seBaseVolume = liveVolume.Se;
			noteDisplayTimeOffset = global::Sekai.Live.LiveConfig.GetNoteDisplayOffsetTime(bootData.LiveSettingData.NoteSpeed);
			this.musicScore = global::Sekai.Live.MusicScoreFactory.Create(bootData);
			global::Sekai.LiveMusicData musicData = bootData.MusicData;
			if (musicData.MusicScore != null)
			{
				global::Sekai.MasterMusicVocal vocal = musicData.Vocal;
				this.musicScore.InjectSkillFeverForCreatorScore(vocal.musicId);
				float? filterBeforeTimeSec = this.musicScore.FilterBeforeTimeSec;
				if (filterBeforeTimeSec.HasValue)
				{
					float value = filterBeforeTimeSec.Value;
					global::System.Collections.Generic.List<global::Sekai.Live.EventBase> list = new global::System.Collections.Generic.List<global::Sekai.Live.EventBase>(this.musicScore.EventArray.Length);
					global::Sekai.Live.MusicScore musicScore = this.musicScore;
					long num = 0L;
					while (true)
					{
						global::Sekai.Live.EventBase[] array = musicScore.EventArray;
						if (num >= array.Length)
						{
							break;
						}
						global::Sekai.Live.EventBase eventBase = array[(nint)num];
						if (eventBase != null && eventBase.MusicScoreInfo.time >= value)
						{
							list.Add(eventBase);
						}
						musicScore = this.musicScore;
						num++;
					}
					musicScore.AddEventArray(list.ToArray());
				}
			}
			if (liveViews.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					LiveViewBase liveViewBase = liveViews[(nint)num2];
					if (liveViewBase is not null)
					{
						bool flag = liveViewBase is global::Sekai.Live.LiveFrontView;
						if (!flag || !flag)
						{
							// SekaiSL: the multi, Cheerful Carnival and rank front views are cropped; only the solo LiveFrontView gets a note pool.
							goto IL_04b4;
						}
						liveViewBase.CreateNotePool(global::Sekai.LiveUtility.CalculateMaxSimultaneousNotes(this.musicScore, noteDisplayTimeOffset));
					}
					IL_04b4:
					if (num2 + 1L >= liveViews.Length)
					{
						break;
					}
					num2++;
				}
			}
			this.musicScore.Update(0f);
			global::Sekai.Live.MusicScore musicScore2 = this.musicScore;
			currentFrameInfo = global::Sekai.Live.MusicScore.CurrentFrameInfo;
			eventArray = musicScore2.EventArray;
			noteArray = this.musicScore.NoteArray;
			highSpeedNoteArray = this.musicScore.NoteArray.Where((global::Sekai.Live.NoteBase note) => !note.speedRatio.Equals(1f)).ToArray();
			global::Sekai.Live.NoteBase[] array2 = noteArray;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array2.Length)
			{
				array2[(nint)num4].OnSpawn = OnSpawnNote;
				noteArray[(nint)num4].OnJudgment = OnJudgmentNote;
				noteArray[(nint)num4].OnUnspawn = OnUnSpawnNote;
				noteArray[(nint)num4].OnUpdateScore = OnUpdateScore;
				noteArray[(nint)num4].OnUpdateCombo = OnUpdateCombo;
				noteArray[(nint)num4].OnDamage = OnDamage;
				noteArray[(nint)num4].OnUpdateResult = OnUpdateResult;
				noteArray[(nint)num4].CalcTimeOffset = CalcTimeOffset;
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteArray[(nint)num4].NoteList;
				if (noteList.Count != 0)
				{
					foreach (global::Sekai.Live.NoteBase item in noteList)
					{
						item.CalcTimeOffset = CalcTimeOffset;
					}
				}
				array2 = noteArray;
				num4 = (uint)(num3 + 1);
				num3++;
			}
			InputTmp[] array3 = inputTmpArray;
			for (long num5 = 0L; num5 < array3.Length; num5++)
			{
				InputTmp inputTmp = new InputTmp();
				if (inputTmp != null)
				{
					object obj = inputTmp;
					if (((!array3.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array3[(nint)num5] = inputTmp;
				array3 = inputTmpArray;
			}
			noteStartIndex = 0;
			highSpeedNoteStartIndex = 0;
			TapCount = 0;
			noteEventResultCallback = ExcuteEvent;
			calcCamera = global::Sekai.Core.CameraUtility.GetFrontCamera();
			if (result != LiveResult.None)
			{
				result = LiveResult.None;
			}
			RefreshInput();
		}

		public void SetSkillLogic(SkillLogic skillLogic)
		{
			this.skillLogic = skillLogic;
			skillLogic.Setup(bootData, liveViews, eventArray);
			ScoreLogic scoreLogic = this.scoreLogic;
			if (scoreLogic != null)
			{
				skillLogic.LifeRecovery = scoreLogic.LifeRecovery;
			}
		}

		public void SetScoreLogic(ScoreLogic scoreLogic)
		{
			this.scoreLogic = scoreLogic;
			global::Sekai.Live.MusicScore musicScore = this.musicScore;
			scoreLogic.Setup(bootData, liveViews: liveViews, skillLogic: this.skillLogic, eventBases: eventArray, noteBases: musicScore.NoteArray);
			SkillLogic skillLogic = this.skillLogic;
			if (skillLogic != null)
			{
				skillLogic.LifeRecovery = scoreLogic.LifeRecovery;
			}
		}

		/// <summary>SekaiSL: the touches of this input step (SLReplay.Read).</summary>
		private readonly global::System.Collections.Generic.List<global::Sekai.SLPlayer.SLReplay.Touch> slTouches = new global::System.Collections.Generic.List<global::Sekai.SLPlayer.SLReplay.Touch>();

		public void RefreshInput()
		{
			if (global::Sekai.SLPlayer.SLReplay.Playing && !global::Sekai.SLPlayer.SLReplay.Driving)
			{
				return; // SekaiSL: a replay resets the input where the recording did (SLReplay.Drive)
			}
			global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.InputDevice>.Enumerator enumerator = default;
			global::UnityEngine.Input.ResetInputAxes();
			foreach (global::UnityEngine.InputSystem.InputDevice device in global::UnityEngine.InputSystem.InputSystem.devices)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.InputSystem.InputSystem).TypeHandle);
				global::UnityEngine.InputSystem.InputSystem.ResetDevice(device);
			}
			lastTouches.Clear();
			global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveLogic.InputTmp> list = activeInputList;
			int count = list.Count;
			list.Clear();
			touchPositionList.Clear();
			InputedNormalNoteTouch.Clear();
			// SekaiSL: the touches through SLReplay (recorded, or a replay's own).
			global::Sekai.SLPlayer.SLReplay.Read(slTouches, true);
			global::System.Collections.Generic.List<global::Sekai.SLPlayer.SLReplay.Touch> activeTouches = slTouches;
			if (activeTouches.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::Sekai.SLPlayer.SLReplay.Touch touch = activeTouches[num];
				global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.InputSystem.TouchPhase)> dictionary = lastTouches;
				int touchId = touch.Id;
				double time = touch.Time;
				UnityEngine.InputSystem.TouchPhase phase = touch.Phase;
				(double, UnityEngine.InputSystem.TouchPhase) tuple = default;
				dictionary[touchId] = (time, phase);
				if (num + 1 >= activeTouches.Count)
				{
					break;
				}
				num++;
			}
		}

		public void Continue(float time)
		{
			if (result != LiveResult.None)
			{
				result = LiveResult.None;
			}
			RefreshInput();
			scoreLogic.Continue(time);
		}

		public void OnUpdate(float scoreInfoTime, double currentGameTime)
		{
			if (result > LiveResult.Failure)
			{
				return;
			}
			musicScore.Update(scoreInfoTime);
			float seVolume = global::Sekai.Live.MusicScore.CurrentFrameInfo.seVolume;
			float timeSignature = global::Sekai.Live.MusicScore.CurrentFrameInfo.timeSignature;
			float speedRatio = global::Sekai.Live.MusicScore.CurrentFrameInfo.speedRatio;
			int bar = global::Sekai.Live.MusicScore.CurrentFrameInfo.bar;
			float barProgress = global::Sekai.Live.MusicScore.CurrentFrameInfo.barProgress;
			float time = global::Sekai.Live.MusicScore.CurrentFrameInfo.time;
			float bpm = global::Sekai.Live.MusicScore.CurrentFrameInfo.bpm;
			currentFrameInfo.seVolume = seVolume;
			float seVolume2 = currentFrameInfo.seVolume;
			currentFrameInfo.timeSignature = timeSignature;
			currentFrameInfo.speedRatio = speedRatio;
			currentFrameInfo.bar = bar;
			currentFrameInfo.barProgress = barProgress;
			currentFrameInfo.time = time;
			currentFrameInfo.bpm = bpm;
			if (!seScoreVolume.Equals(seVolume2))
			{
				seScoreVolume = currentFrameInfo.seVolume;
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetVolumeSEPlayer(seBaseVolume * seScoreVolume, 1f);
			}
			this.currentGameTime = currentGameTime;
			InitializeUpdate();
			UpdateEvent();
			UpdateSkill();
			UpdateNote();
			if (scoreLogic.Score.life == 0)
			{
				Result = LiveResult.Failure;
			}
			global::Sekai.Live.NoteBase[] array = noteArray;
			if (noteStartIndex == array.Length)
			{
				global::Sekai.Live.NoteBase[] array2 = highSpeedNoteArray;
				if (highSpeedNoteStartIndex == array2.Length && result == LiveResult.None)
				{
					global::System.Action action = this.OnFinished;
					result = LiveResult.Clear;
					global::CP.SystemUtility.SafeCallback(action);
				}
			}
		}

		private void InitializeUpdate()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list = judgmentNoteList;
			int count = list.Count;
			list.Clear();
			skillLogic.Update(currentFrameInfo);
		}

		private void UpdateEvent()
		{
			global::Sekai.Live.EventBase[] array = eventArray;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					break;
				}
				global::Sekai.Live.MusicScoreInfo musicScoreInfo = currentFrameInfo;
				array[(nint)num2].Update(musicScoreInfo, noteEventResultCallback);
				array = eventArray;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void UpdateSkill()
		{
			skillLogic.Update(currentFrameInfo);
		}

		private void UpdateNote()
		{
			global::Sekai.Live.NoteBase[] array = noteArray;
			int num = noteStartIndex;
			long num2 = (uint)num;
			global::Sekai.Live.NoteBase[] array2;
			int num5;
			long num6;
			while (true)
			{
				if (num < array.Length)
				{
					global::Sekai.Live.NoteBase noteBase = array[(nint)num2];
					if (noteBase.State == global::Sekai.Live.NoteState.Done)
					{
						if (num == noteStartIndex)
						{
							noteStartIndex = num + 1;
						}
					}
					else if (noteBase.speedRatio.Equals(1f))
					{
						float num3 = CalcTimeOffset(noteBase);
						global::Sekai.Live.NoteBase note;
						if (num3 < 0f)
						{
							if (!(currentFrameInfo.time >= noteBase.MusicScoreInfo.time))
							{
								note = noteBase;
							}
							else
							{
								float num4 = -num3;
								note = noteBase;
								num3 = num4;
							}
						}
						else
						{
							note = noteBase;
							if (IsJudgeTimingTimeOffsetHighSpeedNote(num3, ref note))
							{
								array2 = highSpeedNoteArray;
								num5 = highSpeedNoteStartIndex;
								num6 = (uint)num5;
								break;
							}
						}
						noteBase.ExcuteGuarded(currentFrameInfo, num3);
						if (noteBase.State != global::Sekai.Live.NoteState.Done)
						{
							UpdateJudgmentNoteArray(ref note);
						}
					}
					array = noteArray;
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				array2 = highSpeedNoteArray;
				num5 = highSpeedNoteStartIndex;
				num6 = (uint)num5;
				break;
			}
			while (num5 < array2.Length)
			{
				global::Sekai.Live.NoteBase noteBase2 = array2[(nint)num6];
				if (noteBase2.State == global::Sekai.Live.NoteState.Done)
				{
					if (num5 == highSpeedNoteStartIndex)
					{
						highSpeedNoteStartIndex = num5 + 1;
					}
				}
				else
				{
					float num7 = ((currentFrameInfo.time >= noteBase2.MusicScoreInfo.time) ? noteDisplayTimeOffset : CalcTimeOffset(noteBase2));
					global::Sekai.Live.NoteBase note2 = noteBase2;
					if (!IsJudgeTimingTimeOffsetNote(num7, ref note2))
					{
						noteBase2.ExcuteGuarded(currentFrameInfo, num7);
						if (noteBase2.State != global::Sekai.Live.NoteState.Done)
						{
							UpdateJudgmentNoteArray(ref note2);
						}
					}
				}
				array2 = highSpeedNoteArray;
				num6 = (uint)(num5 + 1);
				num5++;
			}
		}

		private bool IsJudgeTimingTimeOffsetNote(float timeOffset, ref global::Sekai.Live.NoteBase note)
		{
			float num = timeOffset;
			if (!num.Equals(0f))
			{
				global::Sekai.Live.NoteBase noteBase = note;
				float time = currentFrameInfo.time;
				float time2 = noteBase.MusicScoreInfo.time;
				if (num + time + 1f / 60f > time2)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private bool IsJudgeTimingTimeOffsetHighSpeedNote(float timeOffset, ref global::Sekai.Live.NoteBase note)
		{
			if (note.State == global::Sekai.Live.NoteState.Playing)
			{
				return false;
			}
			return IsJudgeTimingTimeOffsetNote(timeOffset, ref note);
		}

		private float CalcTimeOffset(global::Sekai.Live.NoteBase noteInfo)
		{
			int bar = currentFrameInfo.bar;
			float barProgress = currentFrameInfo.barProgress;
			int bar2 = noteInfo.MusicScoreInfo.bar;
			float num = CalcNoteSpeedRatio(barProgress + (float)bar, noteInfo.MusicScoreInfo.barProgress + (float)bar2);
			if (num.Equals(0f))
			{
				return 0f;
			}
			float num2 = noteDisplayTimeOffset;
			float speedRatio = noteInfo.speedRatio;
			return num2 / num / speedRatio;
		}

		private float CalcNoteSpeedRatio(float currentProgress, float noteProgress)
		{
			float num2;
			if (!(noteProgress <= currentProgress))
			{
				global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray = musicScore.musicScoreInfoArray;
				int num = musicScoreInfoArray.Length;
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num >> 31 << 31 != 0)
				{
					num2 = currentFrameInfo.speedRatio;
				}
				else
				{
					int bar = musicScoreInfoArray[0].bar;
					float barProgress = musicScoreInfoArray[0].barProgress;
					num2 = musicScoreInfoArray[0].speedRatio;
					int num3 = 0;
					long num4 = 0L;
					bool flag = false;
					float num5 = 0f;
					float num6 = (float)bar - barProgress;
					while (true)
					{
						if (num != num3)
						{
							int bar2 = musicScoreInfoArray[(nint)num4].bar;
							float barProgress2 = musicScoreInfoArray[(nint)num4].barProgress;
							float speedRatio = musicScoreInfoArray[(nint)num4].speedRatio;
							if (!(barProgress2 + (float)bar2 < currentProgress))
							{
								float num7;
								if (flag)
								{
									if (barProgress2 + (float)bar2 > noteProgress)
									{
										num5 += (noteProgress - num6) * num2;
										goto IL_03ea;
									}
									num7 = num2 * (barProgress2 + (float)bar2 - num6);
								}
								else if (num3 != 0)
								{
									if ((uint)(num3 + -1) >= (uint)num)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (barProgress2 + (float)bar2 > noteProgress)
									{
										num2 = currentFrameInfo.speedRatio;
										break;
									}
									num7 = (barProgress2 + (float)bar2 - currentProgress) * musicScoreInfoArray[num3 + -1].speedRatio;
								}
								else
								{
									num7 = barProgress2 + (float)bar2 - currentProgress;
								}
								flag = true;
								num5 += num7;
							}
							if (num3 + 1 <= num)
							{
								num4 = (uint)(num3 + 1);
								num3++;
								num2 = speedRatio;
								num6 = barProgress2 + (float)bar2;
								continue;
							}
							if (!flag)
							{
								num2 = currentFrameInfo.speedRatio;
								break;
							}
						}
						else
						{
							if (!flag)
							{
								break;
							}
							num5 += (noteProgress - num6) * num2;
						}
						IL_03ea:
						float num8 = noteProgress - currentProgress;
						num2 = ((!num8.Equals(0f)) ? (num5 / num8) : currentFrameInfo.speedRatio);
						break;
					}
				}
			}
			else
			{
				num2 = currentFrameInfo.speedRatio;
			}
			return num2;
		}

		private void UpdateJudgmentNoteArray(ref global::Sekai.Live.NoteBase noteInfo)
		{
			if (noteInfo.IsJudgmentTime())
			{
				judgmentNoteList.Add(noteInfo);
			}
		}

		public void OnInput()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveLogic.InputTmp> list = activeInputList;
			int count = list.Count;
			list.Clear();
			// SekaiSL: the touches through SLReplay (recorded, or a replay's own).
			global::Sekai.SLPlayer.SLReplay.Read(slTouches, false);
			global::Sekai.SLPlayer.SLReplay.Touch[] array = slTouches.ToArray();
			int num = array.Length;
			uint num2;
			if (num < 1)
			{
				num2 = (uint)num;
			}
			else
			{
				long num3 = 0L;
				uint num4 = (uint)num;
				int activeInputCount = 0;
				while (true)
				{
					if ((uint)num3 >= num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.SLPlayer.SLReplay.Touch touch = array[(nint)num3];
					if (lastTouches.ContainsKey(touch.Id))
					{
						(double, UnityEngine.InputSystem.TouchPhase) tuple = lastTouches[touch.Id];
						if (touch.Time >= tuple.Item1)
						{
							if (lastTouches[touch.Id].phase == UnityEngine.InputSystem.TouchPhase.Ended)
							{
								num2 = (uint)array.Length;
								break;
							}
							TouchExecution(ref touch, ref activeInputCount);
							global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.InputSystem.TouchPhase)> dictionary = lastTouches;
							int touchId = touch.Id;
							double time = touch.Time;
							UnityEngine.InputSystem.TouchPhase phase = touch.Phase;
							(double, UnityEngine.InputSystem.TouchPhase) tuple2 = default;
							dictionary[touchId] = (time, phase);
						}
					}
					else
					{
						TouchExecution(ref touch, ref activeInputCount);
						global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.InputSystem.TouchPhase)> dictionary2 = lastTouches;
						int touchId2 = touch.Id;
						double time2 = touch.Time;
						UnityEngine.InputSystem.TouchPhase phase2 = touch.Phase;
						(double, UnityEngine.InputSystem.TouchPhase) tuple3 = default;
						dictionary2.Add(touchId2, (time2, phase2));
					}
					int num5 = array.Length;
					if (num3 + 1L < num5)
					{
						num3++;
						num4 = (uint)num5;
						continue;
					}
					num2 = (uint)num5;
					break;
				}
			}
			if ((int)num2 >= 1)
			{
				long num6 = 0L;
				while (true)
				{
					if ((uint)num6 >= num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.SLPlayer.SLReplay.Touch touch2 = array[(nint)num6];
					if (touchPositionList.ContainsKey(touch2.Id))
					{
						bool flag = touch2.Phase.IsEndedOrCanceled();
						global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.Vector2)> dictionary3 = touchPositionList;
						int touchId3 = touch2.Id;
						if (flag)
						{
							bool flag2 = dictionary3.Remove(touchId3);
						}
						else
						{
							(double, global::UnityEngine.Vector2) tuple4 = dictionary3[touchId3];
							if (touch2.Time > tuple4.Item1)
							{
								global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.Vector2)> dictionary4 = touchPositionList;
								int touchId4 = touch2.Id;
								double time3 = touch2.Time;
								global::UnityEngine.Vector2 screenPosition = touch2.Position;
								(double, global::UnityEngine.Vector2) tuple5 = default;
								dictionary4[touchId4] = (time3, screenPosition);
							}
						}
					}
					else
					{
						global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.Vector2)> dictionary5 = touchPositionList;
						int touchId5 = touch2.Id;
						double time4 = touch2.Time;
						global::UnityEngine.Vector2 screenPosition2 = touch2.Position;
						(double, global::UnityEngine.Vector2) tuple6 = default;
						dictionary5.Add(touchId5, (time4, screenPosition2));
					}
					int num7 = array.Length;
					if (num6 + 1L >= num7)
					{
						break;
					}
					num6++;
					num2 = (uint)num7;
				}
			}
			Judgment();
		}

		private void TouchExecution(ref global::Sekai.SLPlayer.SLReplay.Touch touch, ref int activeInputCount)
		{
			int touchId = touch.Id;
			UnityEngine.InputSystem.TouchPhase touchPhase = touch.Phase;
			double time = touch.Time;
			if (lastTouches.ContainsKey(touchId) && time.Equals(lastTouches[touchId].time) && (uint)touchPhase <= 5u)
			{
				if ((((1 << (int)touchPhase) & 1) | (int)((((uint)(1 << (int)touchPhase) >> 3) & 3) << 3)) != 0)
				{
					return;
				}
				if ((((((uint)(1 << (int)touchPhase) >> 1) & 1) << 1) | ((((uint)(1 << (int)touchPhase) >> 5) & 1) << 5)) != 0)
				{
					touchPhase = UnityEngine.InputSystem.TouchPhase.Moved;
				}
			}
			double num = currentGameTime;
			float time2 = currentFrameInfo.time;
			CreateLiveTouch(touchId, (float)((time - num) * 0.01666666753590107 + (double)time2), ref touch, out var liveTouch, touchPhase);
			global::Sekai.Live.LiveTouch processTouch = liveTouch;
			OnProcessTouch(ref processTouch, ref activeInputCount);
		}

		private void CreateLiveTouch(int touchId, float musicTime, ref global::Sekai.SLPlayer.SLReplay.Touch processTouch, out global::Sekai.Live.LiveTouch liveTouch, UnityEngine.InputSystem.TouchPhase phase)
		{
			global::UnityEngine.Vector2 screenPosition = processTouch.Position;
			global::UnityEngine.Vector3 worldPosition = calcCamera.ScreenToWorldPoint(new global::UnityEngine.Vector3
			{
				x = screenPosition.x,
				y = screenPosition.y
			});
			int index;
			float x;
			float y;
			if (touchPositionList.ContainsKey(processTouch.Id) && processTouch.Time < touchPositionList[processTouch.Id].time)
			{
				index = processTouch.Finger;
				x = global::Sekai.LiveUtility.Vector2Zero.x;
				y = global::Sekai.LiveUtility.Vector2Zero.y;
			}
			else
			{
				if (processTouch.Phase == UnityEngine.InputSystem.TouchPhase.Began)
				{
					bool flag = touchPositionList.ContainsKey(processTouch.Id);
					global::System.Collections.Generic.Dictionary<int, (double, global::UnityEngine.Vector2)> dictionary = touchPositionList;
					int touchId2 = processTouch.Id;
					double time = processTouch.Time;
					if (flag)
					{
						(double, global::UnityEngine.Vector2) tuple = default;
						dictionary[touchId2] = (time, screenPosition);
					}
					else
					{
						(double, global::UnityEngine.Vector2) tuple2 = default;
						dictionary.Add(touchId2, (time, screenPosition));
					}
				}
				index = processTouch.Finger;
				if (!touchPositionList.ContainsKey(processTouch.Id))
				{
					float x2 = screenPosition.x;
					y = screenPosition.y;
					x = x2;
				}
				else
				{
					(double, global::UnityEngine.Vector2) tuple3 = touchPositionList[processTouch.Id];
					float num = screenPosition.x - tuple3.Item2.x;
					y = screenPosition.y - tuple3.Item2.y;
					x = num;
				}
			}
			global::Sekai.Live.LiveTouch liveTouch2 = default;
			liveTouch2 = new global::Sekai.Live.LiveTouch(index, touchId, new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			}, worldPosition, phase, musicTime);
			liveTouch = liveTouch2;
		}

		private void OnProcessTouch(ref global::Sekai.Live.LiveTouch processTouch, ref int activeInputCount)
		{
			float judgmentLane = GetJudgmentLane(processTouch.worldPosition, checkJudgmentY: true);
			int num = activeInputCount;
			if (num <= 127)
			{
				InputTmp[] array = inputTmpArray;
				activeInputCount = num + 1;
				InputTmp inputTmp = array[num];
				inputTmp.Lane = judgmentLane;
				inputTmp.Touch = processTouch;
				activeInputList.Add(inputTmp);
			}
			if (processTouch.phase == UnityEngine.InputSystem.TouchPhase.Began)
			{
				TapCount++;
			}
		}

		private void Judgment()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list = connectionNoteList;
			int count = list.Count;
			list.Clear();
			AllocateInputJudgableEachNotes();
			OverlapJudgmentSorting();
			LeaveNotesFastGeneration();
			PickUpNotBeginInputNotes();
			EvaluateJudgment();
		}

		private void AllocateInputJudgableEachNotes()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list = judgmentNoteList;
			for (int num = 0; num < list.Count; num++)
			{
				global::Sekai.Live.NoteBase noteBase = list[num];
				global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveLogic.InputTmp> list2 = activeInputList;
				int count = list2.Count;
				int num4;
				int num5;
				if (count + -1 >= 0)
				{
					int num2 = count + -1;
					global::Sekai.Live.NoteBase note = noteBase;
					bool isConnection = true;
					bool isJudged = false;
					while (true)
					{
						InputTmp inputTmp = list2[num2];
						InputTmp input = inputTmp;
						float num3 = ConvertLaneBy(ref note, ref input);
						if (num3 >= 0f && noteBase.IsJudgment(ref inputTmp.Touch, num3))
						{
							int touchId = inputTmp.Touch.touchId;
							global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteBase.NoteList;
							global::Sekai.Live.NoteBase note2 = noteList[noteList.Count + -1];
							if (noteBase.NoteList.Count == 1)
							{
								isJudged = true;
								AddCheckSingleInputedNormalNoteTouch(ref note, ref note2, ref input, ref isConnection, ref isJudged, ref touchId);
							}
							else
							{
								isJudged = true;
								AddCheckLongInputedNormalNoteTouch(ref note, ref note2, ref input, ref isConnection, ref isJudged, ref touchId);
							}
						}
						else
						{
							global::Sekai.Live.NoteBase noteBase2 = noteBase.NoteList[0];
							if (noteBase2 != null)
							{
								global::Sekai.Live.NoteBase note3;
								if (!(noteBase2 is global::Sekai.Live.FrictionLongNote))
								{
									note3 = noteBase2;
								}
								else
								{
									global::Sekai.Live.FrictionLongNote frictionLongNote = noteBase2 as global::Sekai.Live.FrictionLongNote;
									if (inputTmp == null)
									{
										throw new global::System.NullReferenceException();
									}
									note3 = noteBase2;
									if (frictionLongNote.IsJudgmentChild(lane: ConvertLaneBy(ref note3, ref input), touch: ref inputTmp.Touch))
									{
										goto IL_044b;
									}
								}
								if (noteBase2 is global::Sekai.Live.FrictionHideLongNote)
								{
									global::Sekai.Live.FrictionHideLongNote frictionHideLongNote = noteBase2 as global::Sekai.Live.FrictionHideLongNote;
									if (inputTmp == null)
									{
										throw new global::System.NullReferenceException();
									}
									if (frictionHideLongNote.IsJudgmentChild(lane: ConvertLaneBy(ref note3, ref input), touch: ref inputTmp.Touch))
									{
										isConnection = true;
										isJudged = true;
										goto IL_0463;
									}
								}
								if (noteBase2 is global::Sekai.Live.LongNote)
								{
									global::Sekai.Live.LongNote longNote = noteBase2 as global::Sekai.Live.LongNote;
									if (inputTmp == null)
									{
										throw new global::System.NullReferenceException();
									}
									if (longNote.IsJudgmentChild(lane: ConvertLaneBy(ref note3, ref input), touch: ref inputTmp.Touch))
									{
										goto IL_044b;
									}
								}
							}
						}
						IL_0463:
						if (num2 + -1 < 0)
						{
							break;
						}
						list2 = activeInputList;
						num2 += -1;
						continue;
						IL_044b:
						isConnection = true;
						isJudged = true;
						goto IL_0463;
					}
					num4 = (isJudged ? 1 : 0);
					num5 = (isConnection ? 1 : 0);
				}
				else
				{
					num4 = 0;
					num5 = 1;
				}
				if ((num4 & num5) != 0)
				{
					connectionNoteList.Add(noteBase);
				}
				list = judgmentNoteList;
			}
		}

		private void OverlapJudgmentSorting()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveLogic.InputTmp> list = activeInputList;
			int num = list.Count;
			if (num + -1 < 0)
			{
				return;
			}
			int num2 = num + -1;
			while (true)
			{
				for (int num3 = list.Count; num3 + -1 >= 0; num3 += -1)
				{
					if (num == num3)
					{
						continue;
					}
					InputTmp inputTmp = activeInputList[num2];
					InputTmp inputTmp2 = activeInputList[num3 + -1];
					global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes = inputTmp.CandidateNotes;
					if (!(candidateNotes.Count != 2 || inputTmp2.CandidateNotes.Count != 2))
					{
						for (int num4 = 0; num4 < candidateNotes.Count; candidateNotes = inputTmp.CandidateNotes, num4++)
						{
							global::Sekai.Live.NoteBase noteBase = candidateNotes[num4];
							global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes2 = inputTmp2.CandidateNotes;
							for (int num5 = 0; num5 < candidateNotes2.Count; num5++)
							{
								if (noteBase == candidateNotes2[num5])
								{
									goto IL_024c;
								}
								candidateNotes2 = inputTmp2.CandidateNotes;
							}
							goto IL_03ba;
							IL_024c:;
						}
						global::Sekai.Live.NoteBase noteBase2 = candidateNotes[0];
						global::Sekai.Live.NoteBase note = noteBase2;
						InputTmp input = inputTmp2;
						float num6 = noteBase2.LaneDistance(inputLane: ConvertLaneBy(ref note, ref input), currentFrameInfo: ref currentFrameInfo);
						InputTmp input2 = inputTmp;
						float num7 = noteBase2.LaneDistance(inputLane: ConvertLaneBy(ref note, ref input2), currentFrameInfo: ref currentFrameInfo);
						global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes3 = inputTmp2.CandidateNotes;
						global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes4;
						if (num6 < num7)
						{
							bool flag = candidateNotes3.Remove(noteBase2);
							candidateNotes4 = inputTmp.CandidateNotes;
							noteBase2 = candidateNotes4[1];
						}
						else
						{
							bool flag2 = candidateNotes3.Remove(inputTmp.CandidateNotes[1]);
							candidateNotes4 = inputTmp.CandidateNotes;
						}
						bool flag3 = candidateNotes4.Remove(noteBase2);
						continue;
					}
					IL_03ba:
					int count = inputTmp.CandidateNotes.Count;
					if (count + -1 < 0)
					{
						continue;
					}
					int num8 = count + -1;
					InputTmp input3 = inputTmp2;
					InputTmp input4 = inputTmp;
					while (true)
					{
						global::Sekai.Live.NoteBase noteBase3 = inputTmp.CandidateNotes[num8];
						int count2 = inputTmp2.CandidateNotes.Count;
						if (count2 + -1 >= 0)
						{
							int num9 = count2 + -1;
							global::Sekai.Live.NoteBase noteBase4 = noteBase3;
							global::Sekai.Live.NoteBase noteBase5 = noteBase3;
							global::Sekai.Live.NoteBase note2 = noteBase3;
							global::Sekai.Live.NoteBase noteBase6 = noteBase3;
							global::Sekai.Live.NoteBase noteBase7 = noteBase3;
							global::Sekai.Live.NoteBase noteBase8 = noteBase3;
							global::Sekai.Live.NoteBase noteBase9 = noteBase3;
							global::Sekai.Live.NoteBase noteBase10 = noteBase3;
							global::Sekai.Live.NoteBase item = noteBase3;
							global::Sekai.Live.NoteBase noteBase11 = noteBase3;
							global::Sekai.Live.NoteBase noteBase12 = noteBase3;
							global::Sekai.Live.NoteBase noteBase13 = noteBase3;
							while (true)
							{
								global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes5;
								global::Sekai.Live.NoteBase noteBase14;
								if (noteBase3 == inputTmp2.CandidateNotes[num9])
								{
									candidateNotes5 = inputTmp.CandidateNotes;
									int count3 = candidateNotes5.Count;
									if (count3 > 1 || inputTmp2.CandidateNotes.Count >= 2)
									{
										global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes6 = inputTmp2.CandidateNotes;
										int count4 = candidateNotes6.Count;
										if (count4 == 1)
										{
											if (count3 >= 2)
											{
												goto IL_0acb;
											}
										}
										else if (count3 == 1 && count4 >= 2)
										{
											bool flag4 = candidateNotes6.Remove(noteBase4);
											noteBase3 = noteBase4;
											goto IL_0bdf;
										}
										global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteBase5.NoteList;
										if (noteList.Count == 1)
										{
											if (noteBase5.LaneDistance(inputLane: ConvertLaneBy(ref note2, ref input3), currentFrameInfo: ref currentFrameInfo) < noteBase6.LaneDistance(inputLane: ConvertLaneBy(ref note2, ref input4), currentFrameInfo: ref currentFrameInfo))
											{
												candidateNotes5 = inputTmp.CandidateNotes;
												if (candidateNotes5.Count >= 2)
												{
													item = noteBase11;
													goto IL_0acb;
												}
											}
											else
											{
												global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes7 = inputTmp2.CandidateNotes;
												if (candidateNotes7.Count >= 2)
												{
													bool flag5 = candidateNotes7.Remove(noteBase7);
													noteBase8 = noteBase7;
													noteBase6 = noteBase7;
													noteBase14 = noteBase7;
													noteBase12 = noteBase7;
													goto IL_0981;
												}
											}
											noteBase3 = noteBase6;
											noteBase4 = noteBase6;
											noteBase5 = noteBase6;
											noteBase8 = noteBase6;
											noteBase9 = noteBase6;
											noteBase10 = noteBase6;
											item = noteBase6;
											noteBase12 = noteBase6;
											noteBase13 = noteBase6;
										}
										else
										{
											global::Sekai.Live.NoteBase noteBase15 = noteList[0];
											global::Sekai.Live.NoteBase note3 = noteBase15;
											if (noteBase15.IsJudgment(lane: ConvertLaneBy(ref note3, ref input4), touch: ref inputTmp.Touch))
											{
												if (noteBase15.LaneDistance(inputLane: ConvertLaneBy(ref note3, ref input3), currentFrameInfo: ref currentFrameInfo) < noteBase15.LaneDistance(inputLane: ConvertLaneBy(ref note3, ref input4), currentFrameInfo: ref currentFrameInfo))
												{
													candidateNotes5 = inputTmp.CandidateNotes;
													if (candidateNotes5.Count >= 2)
													{
														item = noteBase12;
														goto IL_0acb;
													}
												}
												else
												{
													global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes8 = inputTmp2.CandidateNotes;
													if (candidateNotes8.Count >= 2)
													{
														bool flag6 = candidateNotes8.Remove(noteBase8);
														noteBase14 = noteBase8;
														goto IL_0981;
													}
												}
												noteBase3 = noteBase5;
												noteBase4 = noteBase5;
												item = noteBase5;
											}
											else
											{
												global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList2 = noteBase9.NoteList;
												global::Sekai.Live.NoteBase noteBase16 = noteList2[noteList2.Count + -1];
												global::Sekai.Live.NoteBase note4 = noteBase16;
												if (noteBase16.IsJudgment(lane: ConvertLaneBy(ref note4, ref input4), touch: ref inputTmp.Touch))
												{
													if (noteBase16.LaneDistance(inputLane: ConvertLaneBy(ref note4, ref input3), currentFrameInfo: ref currentFrameInfo) < noteBase16.LaneDistance(inputLane: ConvertLaneBy(ref note4, ref input4), currentFrameInfo: ref currentFrameInfo))
													{
														candidateNotes5 = inputTmp.CandidateNotes;
														if (candidateNotes5.Count >= 2)
														{
															item = noteBase13;
															goto IL_0acb;
														}
													}
													else
													{
														global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes9 = inputTmp2.CandidateNotes;
														if (candidateNotes9.Count >= 2)
														{
															bool flag7 = candidateNotes9.Remove(noteBase10);
															noteBase14 = noteBase8;
															noteBase8 = noteBase10;
															goto IL_0b83;
														}
													}
												}
												noteBase3 = noteBase9;
												noteBase4 = noteBase9;
												noteBase5 = noteBase9;
												item = noteBase9;
											}
										}
									}
								}
								goto IL_0bdf;
								IL_0981:
								noteBase10 = noteBase8;
								noteBase13 = noteBase8;
								goto IL_0b83;
								IL_0acb:
								bool flag8 = candidateNotes5.Remove(item);
								noteBase3 = null;
								noteBase4 = null;
								noteBase5 = null;
								note2 = null;
								noteBase6 = null;
								noteBase7 = null;
								noteBase8 = null;
								noteBase9 = null;
								noteBase10 = null;
								item = null;
								noteBase11 = null;
								noteBase12 = null;
								noteBase13 = null;
								IL_0bdf:
								if (num9 + -1 < 0)
								{
									break;
								}
								num9 += -1;
								continue;
								IL_0b83:
								noteBase3 = noteBase8;
								noteBase4 = noteBase8;
								noteBase5 = noteBase8;
								noteBase9 = noteBase8;
								item = noteBase8;
								noteBase8 = noteBase14;
								goto IL_0bdf;
							}
						}
						if (num8 + -1 < 0)
						{
							break;
						}
						num8 += -1;
					}
				}
				if (num2 + -1 < 0)
				{
					break;
				}
				list = activeInputList;
				num = num2;
				num2 += -1;
			}
		}

		private void LeaveNotesFastGeneration()
		{
			InputTmp input3 = default;
			global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveLogic.InputTmp> list = activeInputList;
			int count = list.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				int count2 = list[num].CandidateNotes.Count;
				if (count2 + -1 >= 0)
				{
					int num2 = count2 + -1;
					while (true)
					{
						InputTmp input = activeInputList[num];
						global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes = input.CandidateNotes;
						if (candidateNotes.Count < 2)
						{
							goto IL_0787;
						}
						global::Sekai.Live.NoteBase noteBase = candidateNotes[0];
						global::Sekai.Live.NoteBase note;
						InputTmp input2;
						if (noteBase.NoteList.Count == 1)
						{
							note = noteBase;
						}
						else if (noteBase.Result == global::Sekai.Live.NoteResult.None && input.Touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
						{
							noteBase = noteBase.NoteList[0];
							note = noteBase;
							input2 = input;
							if (!noteBase.IsJudgment(lane: ConvertLaneBy(ref note, ref input2), touch: ref input.Touch))
							{
								goto IL_02b0;
							}
							input = input2;
						}
						else
						{
							noteBase = noteBase.NoteList.Last();
							if (input == null)
							{
								throw new global::System.NullReferenceException();
							}
							note = noteBase;
							input2 = input;
							if (!noteBase.IsJudgment(lane: ConvertLaneBy(ref note, ref input2), touch: ref input.Touch))
							{
								goto IL_02b0;
							}
							input = input2;
						}
						goto IL_02e5;
						IL_049c:
						global::Sekai.Live.NoteBase noteBase2 = input3.CandidateNotes[0];
						input = input3;
						global::Sekai.Live.NoteBase note2 = noteBase2;
						goto IL_04d1;
						IL_0787:
						if (num2 + -1 < 0)
						{
							break;
						}
						num2 += -1;
						continue;
						IL_02b0:
						noteBase = input2.CandidateNotes[0];
						input = input2;
						note = noteBase;
						IL_02e5:
						noteBase2 = input.CandidateNotes[num2];
						if (noteBase2.NoteList.Count == 1)
						{
							note2 = noteBase2;
						}
						else if (noteBase2.Result == global::Sekai.Live.NoteResult.None && input.Touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
						{
							noteBase2 = noteBase2.NoteList[0];
							note2 = noteBase2;
							input3 = input;
							if (!noteBase2.IsJudgment(lane: ConvertLaneBy(ref note2, ref input3), touch: ref input.Touch))
							{
								goto IL_049c;
							}
							input = input3;
						}
						else
						{
							noteBase2 = noteBase2.NoteList.Last();
							if (input == null)
							{
								throw new global::System.NullReferenceException();
							}
							note2 = noteBase2;
							input3 = input;
							if (!noteBase2.IsJudgment(lane: ConvertLaneBy(ref note2, ref input3), touch: ref input.Touch))
							{
								goto IL_049c;
							}
							input = input3;
						}
						IL_04d1:
						int bar = noteBase.MusicScoreInfo.bar;
						float barProgress = noteBase.MusicScoreInfo.barProgress;
						float time = noteBase.MusicScoreInfo.time;
						float bpm = noteBase.MusicScoreInfo.bpm;
						global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes2;
						global::Sekai.Live.NoteBase item;
						bool flag;
						global::Sekai.Live.NoteBase item2;
						if (time.Equals(noteBase2.MusicScoreInfo.time))
						{
							float num3 = noteBase.LaneDistance(inputLane: ConvertLaneBy(ref note, ref input), currentFrameInfo: ref currentFrameInfo);
							float num4 = noteBase2.LaneDistance(inputLane: ConvertLaneBy(ref note2, ref input), currentFrameInfo: ref currentFrameInfo);
							candidateNotes2 = input.CandidateNotes;
							if (num3 < num4)
							{
								item = candidateNotes2[num2];
								flag = candidateNotes2.Remove(item);
								goto IL_0787;
							}
							item2 = candidateNotes2[0];
						}
						else if (noteBase2.CalcNoteResult(input.Touch.musicTime) >= global::Sekai.Live.NoteResult.Great && noteBase.CalcNoteResult(input.Touch.musicTime) <= global::Sekai.Live.NoteResult.Good)
						{
							candidateNotes2 = input.CandidateNotes;
							item2 = candidateNotes2[0];
						}
						else
						{
							candidateNotes2 = input.CandidateNotes;
							if (noteBase.MusicScoreInfo.time < noteBase2.MusicScoreInfo.time)
							{
								item = candidateNotes2[num2];
								flag = candidateNotes2.Remove(item);
								goto IL_0787;
							}
							item2 = candidateNotes2[0];
						}
						bool flag2 = candidateNotes2.Remove(item2);
						num2 = activeInputList[num].CandidateNotes.Count;
						goto IL_0787;
					}
				}
				if (num + -1 < 0)
				{
					break;
				}
				list = activeInputList;
				num += -1;
			}
		}

		private void PickUpNotBeginInputNotes()
		{
			int count = activeInputList.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				int count2 = connectionNoteList.Count;
				if (count2 + -1 >= 0)
				{
					int num2 = count2 + -1;
					while (true)
					{
						InputTmp inputTmp = activeInputList[num];
						global::Sekai.Live.NoteBase noteBase = connectionNoteList[num2];
						global::Sekai.Live.NoteBase note = noteBase;
						InputTmp input = inputTmp;
						float num3 = ConvertLaneBy(ref note, ref input);
						if (num3 >= 0f && noteBase.IsJudgment(ref inputTmp.Touch, num3))
						{
							activeInputList[num].CandidateNotes.Add(noteBase);
							bool flag = connectionNoteList.Remove(noteBase);
						}
						if (num2 + -1 < 0)
						{
							break;
						}
						num2 += -1;
					}
				}
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}

		private void EvaluateJudgment()
		{
			usedFingerList.Clear();
			global::System.Collections.Generic.List<global::Sekai.Core.Live.LiveLogic.InputTmp> list = activeInputList;
			int num = 0;
			int count;
			while (true)
			{
				count = list.Count;
				if (num >= count)
				{
					break;
				}
				InputTmp inputTmp = list[num];
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> candidateNotes = inputTmp.CandidateNotes;
				int count2 = candidateNotes.Count;
				if (count2 != 0)
				{
					if (count2 >= 1)
					{
						int num2 = 0;
						InputTmp input = inputTmp;
						while (true)
						{
							global::Sekai.Live.NoteBase noteBase = candidateNotes[num2];
							global::Sekai.Live.NoteBase note = noteBase;
							bool flag = noteBase.Judgment(lane: ConvertLaneBy(ref note, ref input), touch: ref inputTmp.Touch);
							if (noteBase.Category == global::Sekai.Live.NoteCategory.Normal || noteBase.Category == global::Sekai.Live.NoteCategory.Flick)
							{
								bool flag2 = InputedNormalNoteTouch.ContainsKey(inputTmp.Touch.touchId);
								global::System.Collections.Generic.Dictionary<int, double> inputedNormalNoteTouch = InputedNormalNoteTouch;
								float musicTime = inputTmp.Touch.musicTime;
								int touchId = inputTmp.Touch.touchId;
								if (flag2)
								{
									inputedNormalNoteTouch[touchId] = musicTime;
								}
								else
								{
									inputedNormalNoteTouch.Add(touchId, musicTime);
								}
							}
							bool flag3 = judgmentNoteList.Remove(noteBase);
							candidateNotes = inputTmp.CandidateNotes;
							if (num2 + 1 >= candidateNotes.Count)
							{
								break;
							}
							num2++;
						}
					}
					candidateNotes.Clear();
					usedFingerList.Add(inputTmp.Touch.fingerId);
				}
				list = activeInputList;
				num++;
			}
			if (count >= 1)
			{
				int num3 = 0;
				while (true)
				{
					InputTmp inputTmp2 = list[num3];
					global::System.Collections.Generic.List<int> list2 = usedFingerList;
					int count3 = list2.Count;
					if (count3 + -1 >= 0)
					{
						int num4 = count3 + -1;
						bool flag4 = true;
						int num5;
						int fingerId;
						while (true)
						{
							num5 = list2[num4];
							fingerId = inputTmp2.Touch.fingerId;
							if (num4 + -1 < 0)
							{
								break;
							}
							list2 = usedFingerList;
							if (list2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							int num6 = num4 + -1;
							flag4 = flag4 && num5 != fingerId;
							num4 = num6;
						}
						if (!flag4 || num5 == fingerId)
						{
							goto IL_06b6;
						}
					}
					float lane = inputTmp2.Lane;
					if (lane >= 0f)
					{
						LiveViewBase[] array = liveViews;
						double num8;
						if ((((double)lane != global::System.Math.Truncate(lane)) ? ((double)lane - global::System.Math.Truncate(lane)) : (((double)lane == 0.0) ? ((double)lane) : ((!((double)lane < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							double num7 = global::System.Math.Truncate(lane);
							num8 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(lane) + 1.0) : global::System.Math.Truncate(lane));
						}
						else
						{
							num8 = global::System.Math.Floor((double)lane + 0.5);
						}
						int line;
						if (num8 == double.PositiveInfinity)
						{
							line = int.MinValue;
						}
						else
						{
							double num9 = num8;
							line = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
						}
						array.Unpicked(line, ref inputTmp2.Touch);
					}
					IL_06b6:
					if (inputTmp2.Touch.phase.IsEndedOrCanceled())
					{
						bool flag5 = InputedNormalNoteTouch.Remove(inputTmp2.Touch.touchId);
					}
					list = activeInputList;
					if (num3 + 1 >= list.Count)
					{
						break;
					}
					num3++;
				}
				list.Clear();
			}
			else
			{
				list.Clear();
			}
		}

		private void AddCheckLongInputedNormalNoteTouch(ref global::Sekai.Live.NoteBase judgmentNote, ref global::Sekai.Live.NoteBase note, ref InputTmp activeInput, ref bool isConnection, ref bool isJudged, ref int touchId)
		{
			bool flag = InputedNormalNoteTouch.ContainsKey(touchId);
			InputTmp inputTmp = activeInput;
			if (inputTmp == null)
			{
				throw new global::System.NullReferenceException();
			}
			bool flag2 = note.IsJudgment(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp.Touch);
			if (flag)
			{
				if (flag2)
				{
					isConnection = false;
					InputTmp inputTmp2 = activeInput;
					if (note.CalcNoteResult(inputTmp2.Touch.musicTime) <= global::Sekai.Live.NoteResult.Great)
					{
						InputTmp inputTmp3 = activeInput;
						global::System.Collections.Generic.Dictionary<int, double> inputedNormalNoteTouch = InputedNormalNoteTouch;
						if (!((double)inputTmp3.Touch.musicTime - inputedNormalNoteTouch[touchId] > 0.1666666716337204))
						{
							goto IL_01d4;
						}
					}
					activeInput.CandidateNotes.Add(judgmentNote);
					return;
				}
			}
			else if (flag2)
			{
				goto IL_064c;
			}
			IL_01d4:
			note = judgmentNote.NoteList[0];
			global::Sekai.Live.NoteBase noteBase = note;
			if (noteBase == null)
			{
				noteBase = null;
			}
			else if (noteBase is global::Sekai.Live.FrictionLongNote)
			{
				global::Sekai.Live.FrictionLongNote frictionLongNote = noteBase as global::Sekai.Live.FrictionLongNote;
				InputTmp inputTmp4 = activeInput;
				if (inputTmp4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (frictionLongNote.IsJudgment(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp4.Touch))
				{
					isConnection = true;
					isJudged = true;
					return;
				}
				noteBase = note;
				if (noteBase == null)
				{
					noteBase = null;
				}
				else if (noteBase is global::Sekai.Live.FrictionHideLongNote)
				{
					global::Sekai.Live.FrictionHideLongNote frictionHideLongNote = noteBase as global::Sekai.Live.FrictionHideLongNote;
					InputTmp inputTmp5 = activeInput;
					if (inputTmp5 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!frictionHideLongNote.IsJudgment(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp5.Touch))
					{
						noteBase = note;
						goto IL_0498;
					}
					isConnection = true;
					isJudged = true;
					return;
				}
			}
			else if (noteBase is global::Sekai.Live.FrictionHideLongNote)
			{
				global::Sekai.Live.FrictionHideLongNote frictionHideLongNote2 = noteBase as global::Sekai.Live.FrictionHideLongNote;
				InputTmp inputTmp6 = activeInput;
				if (inputTmp6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!frictionHideLongNote2.IsJudgment(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp6.Touch))
				{
					noteBase = note;
					goto IL_0498;
				}
				isConnection = true;
				isJudged = true;
				return;
			}
			goto IL_0498;
			IL_064c:
			activeInput.CandidateNotes.Add(judgmentNote);
			isConnection = false;
			return;
			IL_0498:
			if (noteBase.Result == global::Sekai.Live.NoteResult.None)
			{
				InputTmp inputTmp7 = activeInput;
				if (inputTmp7 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (note.IsJudgment(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp7.Touch))
				{
					goto IL_064c;
				}
			}
			global::Sekai.Live.NoteBase noteBase2 = note;
			if (noteBase2 != null && noteBase2 is global::Sekai.Live.LongNote)
			{
				global::Sekai.Live.LongNote longNote = noteBase2 as global::Sekai.Live.LongNote;
				InputTmp inputTmp8 = activeInput;
				if (inputTmp8 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (longNote.IsJudgmentChild(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp8.Touch))
				{
					isConnection = true;
					isJudged = true;
				}
			}
		}

		private void AddCheckSingleInputedNormalNoteTouch(ref global::Sekai.Live.NoteBase judgmentNote, ref global::Sekai.Live.NoteBase note, ref InputTmp activeInput, ref bool isConnection, ref bool isJudged, ref int touchId)
		{
			global::Sekai.Live.NoteBase noteBase = judgmentNote;
			if (noteBase != null && noteBase is global::Sekai.Live.FrictionNote)
			{
				global::Sekai.Live.FrictionNote frictionNote = noteBase as global::Sekai.Live.FrictionNote;
				InputTmp inputTmp = activeInput;
				if (inputTmp == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (frictionNote.IsJudgment(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp.Touch))
				{
					isConnection = true;
					isJudged = true;
					return;
				}
			}
			global::Sekai.Live.NoteBase noteBase2 = note;
			if (noteBase2 != null)
			{
				if (noteBase2 is global::Sekai.Live.FrictionLongNote)
				{
					global::Sekai.Live.FrictionLongNote frictionLongNote = noteBase2 as global::Sekai.Live.FrictionLongNote;
					InputTmp inputTmp2 = activeInput;
					if (inputTmp2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (frictionLongNote.IsJudgmentChild(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp2.Touch))
					{
						isConnection = true;
						isJudged = true;
						return;
					}
					global::Sekai.Live.NoteBase noteBase3 = note;
					if (noteBase3 != null && noteBase3 is global::Sekai.Live.FrictionHideLongNote)
					{
						global::Sekai.Live.FrictionHideLongNote frictionHideLongNote = noteBase3 as global::Sekai.Live.FrictionHideLongNote;
						InputTmp inputTmp3 = activeInput;
						if (inputTmp3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (frictionHideLongNote.IsJudgmentChild(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp3.Touch))
						{
							isConnection = true;
							isJudged = true;
							return;
						}
					}
				}
				else if (noteBase2 is global::Sekai.Live.FrictionHideLongNote)
				{
					global::Sekai.Live.FrictionHideLongNote frictionHideLongNote2 = noteBase2 as global::Sekai.Live.FrictionHideLongNote;
					InputTmp inputTmp4 = activeInput;
					if (inputTmp4 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (frictionHideLongNote2.IsJudgmentChild(lane: ConvertLaneBy(ref note, ref activeInput), touch: ref inputTmp4.Touch))
					{
						isConnection = true;
						isJudged = true;
						return;
					}
				}
			}
			activeInput.CandidateNotes.Add(judgmentNote);
			isConnection = false;
			bool flag = InputedNormalNoteTouch.ContainsKey(touchId);
			InputTmp inputTmp5 = activeInput;
			global::System.Collections.Generic.Dictionary<int, double> inputedNormalNoteTouch = InputedNormalNoteTouch;
			float musicTime = inputTmp5.Touch.musicTime;
			int key = touchId;
			if (flag)
			{
				inputedNormalNoteTouch[key] = musicTime;
			}
			else
			{
				inputedNormalNoteTouch.Add(key, musicTime);
			}
		}

		private float ConvertLaneBy(ref global::Sekai.Live.NoteBase note, ref InputTmp input)
		{
			global::Sekai.Live.NoteBase noteBase = note;
			InputTmp inputTmp;
			if (noteBase != null)
			{
				if (noteBase.Category == global::Sekai.Live.NoteCategory.Flick || note.Category == global::Sekai.Live.NoteCategory.FrictionFlick)
				{
					global::Sekai.Live.NoteState state = note.State;
					inputTmp = input;
					if (state == global::Sekai.Live.NoteState.Playing)
					{
						return GetJudgmentLane(inputTmp.Touch.worldPosition, !note.FinishFirstAction);
					}
					return inputTmp.Lane;
				}
				inputTmp = input;
			}
			else
			{
				inputTmp = input;
			}
			return inputTmp.Lane;
		}

		private float GetJudgmentLane(global::UnityEngine.Vector3 touchPosition, bool checkJudgmentY)
		{
			global::Sekai.Live.LiveBundleBuildData liveBundleBuildData = this.liveBundleBuildData;
			float judgmentOffsetX = liveBundleBuildData.JudgmentOffsetX;
			float judgmentOffsetY = liveBundleBuildData.JudgmentOffsetY;
			global::UnityEngine.Vector2[] judgmentPositions = global::Sekai.Live.LiveConfig.JudgmentPositions;
			if (judgmentPositions.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (checkJudgmentY)
			{
				float y = judgmentPositions[0].y;
				if (judgmentOffsetY < touchPosition.y - y)
				{
					return -1f;
				}
			}
			if (judgmentOffsetX < global::Sekai.Live.LiveConfig.JudgmentPositions[0].x - touchPosition.x)
			{
				return -1f;
			}
			global::UnityEngine.Vector2[] judgmentPositions2 = global::Sekai.Live.LiveConfig.JudgmentPositions;
			int num = judgmentPositions2.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = judgmentPositions2[num + -1].x;
			if (judgmentOffsetX < touchPosition.x - x)
			{
				return -1f;
			}
			long num2 = 0L;
			int num3 = 0;
			int num5;
			while (true)
			{
				int num4 = global::Sekai.Live.LiveConfig.JudgmentPositions.Length;
				global::UnityEngine.Vector2[] judgmentPositions3 = global::Sekai.Live.LiveConfig.JudgmentPositions;
				num5 = judgmentPositions3.Length;
				if (num2 >= num4)
				{
					break;
				}
				float x2 = judgmentPositions3[(nint)num2].x;
				if (!(touchPosition.x - x2 <= 0f))
				{
					num2++;
					num3++;
					continue;
				}
				if (num3 != 0)
				{
					global::UnityEngine.Vector2[] judgmentPositions4 = global::Sekai.Live.LiveConfig.JudgmentPositions;
					int num6 = judgmentPositions4.Length;
					if ((uint)(num3 + -1) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num3 >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x3 = judgmentPositions4[(nint)(num2 + -1L)].x;
					float x4 = judgmentPositions4[(nint)num2].x;
					return (touchPosition.x - x3) / (x4 - x3) + (float)(num3 + -1);
				}
				return 0f;
			}
			return num5 + -1;
		}

		private void OnSpawnNote(global::Sekai.Live.NoteBase noteInfo)
		{
			liveViews.SpawnNote(noteInfo);
		}

		private void OnJudgmentNote(global::Sekai.Live.NoteBase noteInfo)
		{
			scoreLogic.UpdateNoteResult(noteInfo);
			global::Sekai.SLPlayer.SLTiming.Judged(noteInfo); // SekaiSL: how early or late, for the 统计 tab
		}

		private void OnUnSpawnNote(global::Sekai.Live.NoteBase noteInfo)
		{
			liveViews.UnspawnNote(noteInfo);
		}

		private (global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) OnUpdateResult((global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) result)
		{
			return skillLogic.UpdateResult(result);
		}

		private void OnUpdateScore(global::Sekai.Live.NoteBase noteInfo)
		{
			ScoreLogic scoreLogic = this.scoreLogic;
			scoreLogic.CalculateScore(noteInfo, scoreLogic.Score.life == 0);
		}

		private void OnUpdateCombo(global::Sekai.Live.NoteBase noteInfo)
		{
			scoreLogic.UpdateCombo(noteInfo);
		}

		private void OnDamage(global::Sekai.Live.NoteBase noteInfo)
		{
			scoreLogic.Damage(noteInfo);
		}

		private void ExcuteEvent(global::Sekai.Live.EventBase eventInfo)
		{
			ScoreLogic scoreLogic = this.scoreLogic;
			skillLogic.ExcuteEvent(eventInfo, scoreLogic.Score);
			this.scoreLogic.ExcuteEvent(eventInfo);
		}

		public void OnAutoInput()
		{
			global::Sekai.Live.NoteBase[] array = noteArray;
			int num = noteStartIndex;
			int num2 = num;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Live.NoteBase noteBase = array[num2];
				if (noteBase.State != global::Sekai.Live.NoteState.Done)
				{
					if (noteBase.MusicScoreInfo.time > currentFrameInfo.time)
					{
						break;
					}
					bool flag = noteBase.AutoJudgment(currentFrameInfo);
				}
				array = noteArray;
				num++;
				num2++;
			}
		}
	}
}
