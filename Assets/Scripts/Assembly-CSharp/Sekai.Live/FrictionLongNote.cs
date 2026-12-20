using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.Live
{
	public class FrictionLongNote : LongNote
	{
		protected bool isTouched;

		public FrictionLongNote()
		{
		}

		public FrictionLongNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, LiveBundleBuildData bundleBuildData, float speedRatio, NoteLineType lineType = NoteLineType.Linear)
			: base(info, id, laneStart, laneEnd, category, type, speedRatio, global::Sekai.LiveUtility.GetLaneOffset(category, bundleBuildData), lineType)
		{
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
			(NoteResult, NoteResultDescription) judgeInfo = JudgeInfo;
			if ((long)(uint)judgeInfo.Item2 == 0L && judgeInfo.Item1 == NoteResult.None && state <= NoteState.Last && isTouched)
			{
				if (Progress < 1f)
				{
					return;
				}
				(NoteResult, NoteResultDescription) tuple2 = default;
				JudgeInfo = (result: NoteResult.JustPerfect, description: NoteResultDescription.None);
				State = NoteState.InputBegan;
			}
			if ((State == NoteState.InputBegan || State == NoteState.Input) && lastInputFrame + LiveConfig.noteTypeJudgeData.MissMesh < global::UnityEngine.Time.frameCount)
			{
				State = NoteState.Release;
			}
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
				return global::Sekai.LiveUtility.IsJudgmentTiming(global::Sekai.LiveUtility.GetINoteToJudgeFrameType(this), OffsetJudgeTime);
			}
			return false;
		}

		public override bool Judgment(ref LiveTouch touch, float lane)
		{
			NoteState noteState = State;
			if (noteState != NoteState.Done)
			{
				if (State != NoteState.Release)
				{
					if (State == NoteState.InputBegan)
					{
						State = NoteState.Input;
					}
				}
				else
				{
					State = NoteState.Input;
				}
				isTouched = true;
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
	}
}
