using Sekai.Live;

namespace Sekai.Core.Live
{
	public class BaseSkillEffect : ISkillEffect
	{
		public virtual SkillType Type => SkillType.ScoreUp;

		public virtual bool IsInstant => false;

		public int Level { get; protected set; }

		public float LifeTime { get; protected set; }

		public int Order { get; protected set; }

		public bool IsEncore { get; set; }

		public int ScoreGroupIndex { get; set; }

		public float ScoreFactorWeight { get; protected set; } = 1f;

		public virtual void Activate()
		{
		}

		public virtual (global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) CalculateJudgementResult((global::Sekai.Live.NoteResult result, global::Sekai.Live.NoteResultDescription description) result)
		{
			return result;
		}

		public virtual float CalculateAdditiveScore(global::Sekai.Live.INote note, LiveScore score)
		{
			return 0f;
		}

		public virtual float CalculateScoreFactor(global::Sekai.Live.INote note, LiveScore score)
		{
			return 0f;
		}

		public virtual float GetScoreFactor(LiveScore score)
		{
			return 0f;
		}

		public virtual float CalculateRawScoreFactor(global::Sekai.Live.INote note, LiveScore score)
		{
			float num = CalculateScoreFactor(note, score);
			float num2 = ScoreFactorWeight;
			return (num2 == 0f) ? num : (num / num2);
		}

		public virtual float GetRawScoreFactor(LiveScore score)
		{
			float scoreFactor = GetScoreFactor(score);
			float num = ScoreFactorWeight;
			return (num == 0f) ? scoreFactor : (scoreFactor / num);
		}
	}
}
