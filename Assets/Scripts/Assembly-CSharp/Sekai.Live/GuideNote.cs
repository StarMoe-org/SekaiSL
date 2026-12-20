using System.Collections.Generic;
using CP;

namespace Sekai.Live
{
	public class GuideNote : LongNote
	{
		public override bool HasJudgment => false;

		public override NoteState State
		{
			get
			{
				return state;
			}
			protected set
			{
				state = value;
				switch (value)
				{
				case NoteState.Playing:
					OnSpawnNote();
					break;
				case NoteState.Done:
					OnUnSpawnNote();
					break;
				}
			}
		}

		public GuideNote()
		{
		}

		public GuideNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, LiveBundleBuildData bundleBuildData, float speedRatio, NoteLineType lineType = NoteLineType.Linear)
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
				JudgeInfo = (result: NoteResult.Pass, description: NoteResultDescription.None);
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
				}
			}
		}

		public override bool IsJudgment(ref LiveTouch touch, float lane)
		{
			return false;
		}

		public override bool IsJudgmentChild(ref LiveTouch touch, float lane)
		{
			return false;
		}

		public override bool Judgment(ref LiveTouch touch, float lane)
		{
			return false;
		}

		protected override void OnSpawnNote()
		{
			global::CP.SystemUtility.SafeCallback(onSpawn, this);
		}

		protected override void OnUnSpawnNote()
		{
			ConnectionNoteTerminate();
			global::CP.SystemUtility.SafeCallback(onUnspawn, this);
		}

		public override bool AutoJudgment(MusicScoreInfo currentFrameInfo)
		{
			return false;
		}
	}
}
