using Sekai.Live;

namespace Sekai.Core.Live
{
	public class NullSkillLogic : SkillLogic
	{
		public override void Setup(global::Sekai.LiveBootDataBase bootData, LiveViewBase[] liveViews, global::Sekai.Live.EventBase[] eventArray)
		{
		}

		public override void ExcuteEvent(global::Sekai.Live.EventBase eventInfo, LiveScore score)
		{
		}

		public override void Update(global::Sekai.Live.MusicScoreInfo currentFrameInfo)
		{
		}

		public override float AddScore(global::Sekai.Live.INote note, LiveScore score)
		{
			return 0f;
		}

		public override float ScoreFactor(global::Sekai.Live.INote note, LiveScore score)
		{
			return 1f;
		}

		public override (global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) UpdateResult((global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) result)
		{
			return result;
		}

		protected override void ActivateSkill(BaseSkillEffect skillEffect, float time, int skillGroupId)
		{
		}

		protected override void ActivateSkillData(global::Sekai.Live.EventBase eventInfo, LiveScore score)
		{
		}
	}
}
