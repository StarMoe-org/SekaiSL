using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sekai.Live
{
	public class LongNote : NoteBase
	{
		protected int lastInputFrame;

		private int checkJudgementMiddleNoteIndex;

		public float LaneOffset { get; set; }

		public bool WasHoldingWhenTerminated { get; set; }

		public float JudgedLaneEnd => LaneEndF + LaneOffset;

		public float JudgedLaneStart => LaneStartF - LaneOffset;

		public override int LaneStart
		{
			get
			{
				float laneStartF = LaneStartF;
				double num3;
				if (!(laneStartF >= 0f))
				{
					if ((((double)laneStartF != global::System.Math.Truncate(laneStartF)) ? ((double)laneStartF - global::System.Math.Truncate(laneStartF)) : (((double)laneStartF == 0.0) ? ((double)laneStartF) : ((!((double)laneStartF < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num = -1.0;
						double num2 = global::System.Math.Truncate(laneStartF);
						num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(laneStartF) + num) : global::System.Math.Truncate(laneStartF));
					}
					else
					{
						num3 = global::System.Math.Ceiling((double)laneStartF + -0.5);
					}
				}
				else if ((((double)laneStartF != global::System.Math.Truncate(laneStartF)) ? ((double)laneStartF - global::System.Math.Truncate(laneStartF)) : (((double)laneStartF == 0.0) ? ((double)laneStartF) : ((!((double)laneStartF < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num = 1.0;
					double num4 = global::System.Math.Truncate(laneStartF);
					num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(laneStartF) + num) : global::System.Math.Truncate(laneStartF));
				}
				else
				{
					num3 = global::System.Math.Floor((double)laneStartF + 0.5);
				}
				int result;
				if (num3 == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num5 = num3;
					result = ((num5 == num5) ? ((!(num5 < 2147483648.0)) ? int.MaxValue : ((num5 > -2147483648.0) ? ((int)num5) : int.MinValue)) : 0);
				}
				return result;
			}
			set
			{
				LaneStartF = value;
			}
		}

		public override int LaneEnd
		{
			get
			{
				float laneEndF = LaneEndF;
				double num3;
				if (!(laneEndF >= 0f))
				{
					if ((((double)laneEndF != global::System.Math.Truncate(laneEndF)) ? ((double)laneEndF - global::System.Math.Truncate(laneEndF)) : (((double)laneEndF == 0.0) ? ((double)laneEndF) : ((!((double)laneEndF < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num = -1.0;
						double num2 = global::System.Math.Truncate(laneEndF);
						num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(laneEndF) + num) : global::System.Math.Truncate(laneEndF));
					}
					else
					{
						num3 = global::System.Math.Ceiling((double)laneEndF + -0.5);
					}
				}
				else if ((((double)laneEndF != global::System.Math.Truncate(laneEndF)) ? ((double)laneEndF - global::System.Math.Truncate(laneEndF)) : (((double)laneEndF == 0.0) ? ((double)laneEndF) : ((!((double)laneEndF < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num = 1.0;
					double num4 = global::System.Math.Truncate(laneEndF);
					num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(laneEndF) + num) : global::System.Math.Truncate(laneEndF));
				}
				else
				{
					num3 = global::System.Math.Floor((double)laneEndF + 0.5);
				}
				int result;
				if (num3 == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num5 = num3;
					result = ((num5 == num5) ? ((!(num5 < 2147483648.0)) ? int.MaxValue : ((num5 > -2147483648.0) ? ((int)num5) : int.MinValue)) : 0);
				}
				return result;
			}
			set
			{
				LaneEndF = value;
			}
		}

		public override NoteState State
		{
			get
			{
				return state;
			}
			protected set
			{
				if (State == NoteState.Playing)
				{
					if (value == NoteState.Done)
					{
						goto IL_012e;
					}
					if (value == NoteState.InputBegan)
					{
						goto IL_00af;
					}
				}
				else
				{
					NoteState noteState = State;
					if (value == NoteState.InputBegan && noteState == NoteState.Last)
					{
						goto IL_00af;
					}
					if (value == NoteState.Done)
					{
						goto IL_012e;
					}
				}
				state = value;
				if (value == NoteState.Playing)
				{
					OnSpawnNote();
				}
				return;
				IL_012e:
				WasHoldingWhenTerminated = State == NoteState.Input || State == NoteState.InputBegan;
				state = value;
				OnUnSpawnNote();
				return;
				IL_00af:
				global::CP.SystemUtility.SafeCallback(onJudgment, this);
				global::CP.SystemUtility.SafeCallback(onUpdateCombo, this);
				global::CP.SystemUtility.SafeCallback(onUpdateScore, this);
				global::CP.SystemUtility.SafeCallback(onDamage, this);
				state = value;
			}
		}

		public override global::System.Action<global::Sekai.Live.NoteBase> OnUpdateScore
		{
			set
			{
				onUpdateScore = value;
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
				for (int num = 1; num < noteList.Count; num++)
				{
					noteList[num].OnUpdateScore = value;
					noteList = NoteList;
				}
			}
		}

		public override global::System.Action<global::Sekai.Live.NoteBase> OnUpdateCombo
		{
			set
			{
				onUpdateCombo = value;
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
				for (int num = 1; num < noteList.Count; num++)
				{
					noteList[num].OnUpdateCombo = value;
					noteList = NoteList;
				}
			}
		}

		public override global::System.Action<global::Sekai.Live.NoteBase> OnDamage
		{
			set
			{
				onDamage = value;
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
				for (int num = 1; num < noteList.Count; num++)
				{
					noteList[num].OnDamage = value;
					noteList = NoteList;
				}
			}
		}

		public override global::System.Action<global::Sekai.Live.NoteBase> OnSpawn
		{
			set
			{
				onSpawn = value;
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
				for (int num = 1; num < noteList.Count; num++)
				{
					noteList[num].OnSpawn = value;
					noteList = NoteList;
				}
			}
		}

		public override global::System.Action<global::Sekai.Live.NoteBase> OnJudgment
		{
			set
			{
				onJudgment = value;
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
				for (int num = 1; num < noteList.Count; num++)
				{
					noteList[num].OnJudgment = value;
					noteList = NoteList;
				}
			}
		}

		public override global::System.Action<global::Sekai.Live.NoteBase> OnUnspawn
		{
			set
			{
				onUnspawn = value;
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
				for (int num = 1; num < noteList.Count; num++)
				{
					noteList[num].OnUnspawn = value;
					noteList = NoteList;
				}
			}
		}

		public override global::System.Func<(global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description), (global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description)> OnUpdateResult
		{
			set
			{
				onUpdateResult = value;
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
				for (int num = 1; num < noteList.Count; num++)
				{
					noteList[num].OnUpdateResult = value;
					noteList = NoteList;
				}
			}
		}

		public LongNote()
		{
		}

		public LongNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, float speedRatio, float laneOffset, NoteLineType lineType = NoteLineType.Linear)
			: base(info, id, laneStart, laneEnd, category, speedRatio, laneOffset, type)
		{
			LineType = lineType;
			checkJudgementMiddleNoteIndex = 1;
			LaneOffset = laneOffset;
		}

		public void AddConnectionNote(NoteBase connectionNote)
		{
			connectionNote.speedRatio = speedRatio;
			NoteList.Add(connectionNote);
			ViewNoteList.Add(connectionNote);
			connectionNote.SetParentNote(this);
		}

		public void AddHoldCombo(LongHoldCombo longHoldCombo)
		{
			longHoldCombo.speedRatio = speedRatio;
			NoteList.Add(longHoldCombo);
			longHoldCombo.SetParentNote(this);
		}

		public void AddNoteListAndSetupChildNote(NoteBase note)
		{
			note.speedRatio = speedRatio;
			childNote = note;
			NoteList.Add(note);
			ViewNoteList.Add(note);
			checkJudgementMiddleNoteIndex = 1;
			NoteList = NoteList.OrderBy((NoteBase x) =>
			{
				int bar = x.MusicScoreInfo.bar;
				return x.MusicScoreInfo.barProgress + (float)bar;
			}).ToList();
			ViewNoteList = ViewNoteList.OrderBy((INote x) =>
			{
				MusicScoreInfo musicScoreInfo = x.MusicScoreInfo;
				return x.MusicScoreInfo.barProgress + (float)musicScoreInfo.bar;
			}).ToList();
		}

		public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
		{
			base.offsetTime = offsetTime;
			if (State == NoteState.Wait)
			{
				State = NoteState.Playing;
			}
			if (State == NoteState.Last)
			{
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = (result: NoteResult.Miss, description: NoteResultDescription.None);
				State = NoteState.Release;
				global::CP.SystemUtility.SafeCallback(onDamage, this);
				global::CP.SystemUtility.SafeCallback(onUpdateCombo, this);
				global::CP.SystemUtility.SafeCallback(onJudgment, this);
			}
			float num = offsetTime;
			float progress;
			if (num.Equals(0f))
			{
				progress = 1f;
			}
			else
			{
				float time = MusicScoreInfo.time;
				progress = (currentFrameInfo.time + num - time) / num;
			}
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
			Progress = progress;
			int num2 = 1;
			NoteBase noteBase;
			global::System.Collections.Generic.List<global::Sekai.Live.INote> viewNoteList;
			int num4;
			INote currentNote;
			while (true)
			{
				if (num2 < noteList.Count)
				{
					float num3 = CalcTimeOffset(noteList[num2]);
					float time2 = NoteList[num2].MusicScoreInfo.time;
					if (currentFrameInfo.time <= time2 - num3)
					{
						noteBase = childNote;
						viewNoteList = ViewNoteList;
						num4 = 1;
						currentNote = this;
						break;
					}
					NoteList[num2].ExcuteGuarded(currentFrameInfo, num3);
					noteList = NoteList;
					num2++;
					continue;
				}
				noteBase = childNote;
				viewNoteList = ViewNoteList;
				num4 = 1;
				currentNote = this;
				break;
			}
			INote nextNote;
			while (true)
			{
				if (num4 >= viewNoteList.Count + -1)
				{
					nextNote = noteBase;
					break;
				}
				if (!viewNoteList[num4].IsSkip)
				{
					NoteState noteState = ViewNoteList[num4].State;
					nextNote = ViewNoteList[num4];
					if (noteState != NoteState.Done)
					{
						break;
					}
					currentNote = nextNote;
				}
				viewNoteList = ViewNoteList;
				num4++;
			}
			MusicScoreInfo musicScoreInfo = MusicScoreInfo;
			NoteBase noteBase2 = childNote;
			MusicScoreInfo currentFrameInfo2 = currentFrameInfo;
			global::Sekai.LiveUtility.CalcExcuteNoteLane(this, ref currentNote, ref nextNote, ref currentFrameInfo2, musicScoreInfo, noteBase2);
			if (State == NoteState.Playing)
			{
				float time3 = MusicScoreInfo.time;
				if (LiveConfig.JudgeTime < currentFrameInfo2.time - time3)
				{
					State = NoteState.Last;
					return;
				}
			}
			if ((State == NoteState.InputBegan || State == NoteState.Input) && lastInputFrame + LiveConfig.noteTypeJudgeData.MissMesh < global::UnityEngine.Time.frameCount)
			{
				State = NoteState.Release;
			}
		}

		public virtual void ForceTerminate()
		{
			if (State != NoteState.Done)
			{
				NoteResult item = ((((INote)childNote).Result > NoteResult.Pass) ? NoteResult.JustPerfect : ((((INote)childNote).State != NoteState.Input) ? NoteResult.Miss : NoteResult.JustPerfect));
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = (result: item, description: NoteResultDescription.None);
				State = NoteState.Done;
			}
		}

		protected override void OnUnSpawnNote()
		{
			ConnectionNoteTerminate();
			global::CP.SystemUtility.SafeCallback(onUnspawn, this);
		}

		public override bool Judgment(ref LiveTouch touch, float lane)
		{
			NoteState noteState = State;
			if (noteState != NoteState.Done)
			{
				if (State != NoteState.Playing && State != NoteState.Last)
				{
					State = ((State != NoteState.Release) ? NoteState.Input : NoteState.InputBegan);
				}
				else
				{
					if (JudgeInfo.result == NoteResult.None)
					{
						JudgeInfo = onUpdateResult(LiveConfig.CalculateLongStartNoteResult(this, touch.musicTime));
					}
					State = NoteState.InputBegan;
				}
				lastInputFrame = global::UnityEngine.Time.frameCount;
				OffsetJudgeTime = 0f;
				ConnectionNoteJudgment(ref touch, lane);
				if (childNote.State == NoteState.Wait)
				{
					return noteState != NoteState.Done;
				}
				if (!LiveConfig.IsLongEndJudgeTime(childNote.OffsetJudgeTime))
				{
					return noteState != NoteState.Done;
				}
				if (!childNote.IsJudgment(ref touch, lane))
				{
					return noteState != NoteState.Done;
				}
				if (!childNote.Judgment(ref touch, lane))
				{
					return noteState != NoteState.Done;
				}
				State = NoteState.Done;
			}
			return noteState != NoteState.Done;
		}

		protected void ConnectionNoteJudgment(ref LiveTouch touch, float lane)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList;
			int num;
			if (State != NoteState.InputBegan)
			{
				if (State == NoteState.Input)
				{
					noteList = NoteList;
					num = 1;
				}
				else
				{
					if (State != NoteState.Release)
					{
						return;
					}
					noteList = NoteList;
					num = 1;
				}
			}
			else
			{
				noteList = NoteList;
				num = 1;
			}
			while (num < noteList.Count + -1)
			{
				bool flag = noteList[num].Judgment(ref touch, lane);
				noteList = NoteList;
				num++;
			}
		}

		protected void ConnectionNoteTerminate()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
			for (int num = 1; num < noteList.Count + -1; num++)
			{
				noteList[num].Terminate();
				noteList = NoteList;
			}
		}

		public override float LaneDistance(ref MusicScoreInfo currentFrameInfo, float inputLane)
		{
			if (LiveConfig.IsLongEndJudgeTime(childNote.MusicScoreInfo.time - currentFrameInfo.time))
			{
				return childNote.LaneDistance(ref currentFrameInfo, inputLane);
			}
			float laneStartF = LaneStartF;
			float laneEndF = LaneEndF;
			return ((laneStartF + laneEndF) * 0.5f - inputLane) * ((laneStartF + laneEndF) * 0.5f - inputLane);
		}

		public override bool IsJudgment(ref LiveTouch touch, float lane)
		{
			if (State != NoteState.Done)
			{
				(NoteResult, NoteResultDescription) judgeInfo = JudgeInfo;
				float num;
				if ((long)(uint)judgeInfo.Item2 == 0L && judgeInfo.Item1 == NoteResult.None)
				{
					if (JudgeLaneStart > lane)
					{
						return false;
					}
					num = JudgeLaneEnd;
				}
				else
				{
					if (LaneStartF - LaneOffset > lane)
					{
						return false;
					}
					num = LaneEndF + LaneOffset;
				}
				if (num < lane)
				{
					return false;
				}
				if (!global::Sekai.LiveUtility.IsJudgmentTiming(global::Sekai.LiveUtility.GetINoteToJudgeFrameType(this), OffsetJudgeTime))
				{
					return false;
				}
				if (State == NoteState.Playing || State == NoteState.Last)
				{
					if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		public virtual bool IsJudgmentChild(ref LiveTouch touch, float lane)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = NoteList;
			int num = 1;
			int count;
			while (true)
			{
				count = noteList.Count;
				if (num >= count + -1)
				{
					break;
				}
				if (noteList[num].IsJudgment(ref touch, lane))
				{
					return num < count + -1;
				}
				noteList = NoteList;
				num++;
			}
			return num < count + -1;
		}

		public override bool AutoJudgment(MusicScoreInfo currentFrameInfo)
		{
			if (State != NoteState.Done)
			{
				if (MusicScoreInfo.time > currentFrameInfo.time)
				{
					return false;
				}
				lastInputFrame = global::UnityEngine.Time.frameCount;
				(NoteResult, NoteResultDescription) tuple = default;
				JudgeInfo = global::Sekai.SLPlayer.SLLaunch.Perfect ? (result: NoteResult.JustPerfect, description: NoteResultDescription.Just) : (result: NoteResult.Auto, description: NoteResultDescription.None); // SekaiSL: 完美演奏
				NoteState noteState = State;
				LongNote longNote;
				if (noteState == NoteState.Playing)
				{
					longNote = this;
				}
				else if (State == NoteState.Last)
				{
					longNote = this;
				}
				else
				{
					if (State != NoteState.Release)
					{
						((noteState != NoteState.Playing) ? this : null).State = NoteState.Input;
						OffsetJudgeTime = 0f;
						ConnectionNoteAutoJudgment(currentFrameInfo);
						if (childNote.AutoJudgment(currentFrameInfo))
						{
							State = NoteState.Done;
							return true;
						}
						return true;
					}
					longNote = ((noteState != NoteState.Playing) ? this : null);
				}
				longNote.State = NoteState.InputBegan;
				OffsetJudgeTime = 0f;
				ConnectionNoteAutoJudgment(currentFrameInfo);
				if (childNote.AutoJudgment(currentFrameInfo))
				{
					State = NoteState.Done;
					return true;
				}
				return true;
			}
			return false;
		}

		private void ConnectionNoteAutoJudgment(MusicScoreInfo currentFrameInfo)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList;
			int num;
			if (State != NoteState.InputBegan)
			{
				if (State != NoteState.Input)
				{
					return;
				}
				noteList = NoteList;
				num = 1;
			}
			else
			{
				noteList = NoteList;
				num = 1;
			}
			while (num < noteList.Count + -1)
			{
				bool flag = noteList[num].AutoJudgment(currentFrameInfo);
				noteList = NoteList;
				num++;
			}
		}

		public override NoteResult CalcNoteResult(float musicTime)
		{
			return LiveConfig.CalculateLongStartNoteResult(this, musicTime).result;
		}

		public void SortNoteList()
		{
			NoteList = NoteList.OrderBy((NoteBase x) =>
			{
				int bar = x.MusicScoreInfo.bar;
				return x.MusicScoreInfo.barProgress + (float)bar;
			}).ToList();
			ViewNoteList = ViewNoteList.OrderBy((INote x) =>
			{
				MusicScoreInfo musicScoreInfo = x.MusicScoreInfo;
				return x.MusicScoreInfo.barProgress + (float)musicScoreInfo.bar;
			}).ToList();
		}
	}
}
