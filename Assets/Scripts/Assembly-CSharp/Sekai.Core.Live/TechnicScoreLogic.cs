using System;
using System.Collections.Generic;
using Sekai.Live;

namespace Sekai.Core.Live
{
	public class TechnicScoreLogic : ScoreLogic
	{
		private int scoreS;

		private int scoreA;

		private int scoreB;

		private int scoreC;

		private readonly global::System.Collections.Generic.Dictionary<int, int> scoreTable;

		private readonly global::System.Action<global::Sekai.Live.NoteResult, int> OnCalculatedScore;

		private float scoreRewardScoreF;

		public int DefaultScoreWithoutSkill
		{
			get
			{
				float num = scoreRewardScoreF;
				int result;
				if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor(num);
					result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public TechnicScoreLogic(global::Sekai.Live.LiveBundleBuildData data)
			: base(data)
		{
			scoreTable = new global::System.Collections.Generic.Dictionary<int, int>(4);
			scoreTable.Add(8, 3);
			scoreTable.Add(7, 3);
			scoreTable.Add(6, 2);
			scoreTable.Add(5, 1);
			OnCalculatedScore = (global::Sekai.Live.NoteResult _result, int _score) =>
			{
			};
		}

		public TechnicScoreLogic(global::Sekai.Live.LiveBundleBuildData data, global::System.Action<global::Sekai.Live.NoteResult, int> onCalculatedScore)
			: base(data)
		{
			scoreTable = new global::System.Collections.Generic.Dictionary<int, int>(4);
			scoreTable.Add(8, 3);
			scoreTable.Add(7, 3);
			scoreTable.Add(6, 2);
			scoreTable.Add(5, 1);
			OnCalculatedScore = onCalculatedScore;
		}

		public int GetScoreValueForm(global::Sekai.Live.NoteResult result)
		{
			int value;
			return scoreTable.TryGetValue((int)result, out value) ? value : 0;
		}

		public override void Setup(global::Sekai.LiveBootDataBase bootData, global::Sekai.Live.NoteBase[] noteBases, global::Sekai.Live.EventBase[] eventBases, SkillLogic skillLogic, LiveViewBase[] liveViews)
		{
			base.Setup(bootData, noteBases, eventBases, skillLogic, liveViews);
			scoreRewardScoreF = 0f;
		}

		public void SetupScore(int totalScore)
		{
			float rankRateS = ScoreGaugeCalculator.RankRateS;
			int num;
			if ((float)global::System.Math.Floor(rankRateS * (float)totalScore) == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(rankRateS * (float)totalScore);
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			scoreS = num;
			float rankRateA = ScoreGaugeCalculator.RankRateA;
			int num3;
			if ((float)global::System.Math.Floor(rankRateA * (float)totalScore) == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Floor(rankRateA * (float)totalScore);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			scoreA = num3;
			float rankRateB = ScoreGaugeCalculator.RankRateB;
			int num5;
			if ((float)global::System.Math.Floor(rankRateB * (float)totalScore) == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = (float)global::System.Math.Floor(rankRateB * (float)totalScore);
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			scoreB = num5;
			float rankRateC = ScoreGaugeCalculator.RankRateC;
			int num7;
			if ((float)global::System.Math.Floor(rankRateC * (float)totalScore) == float.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Floor(rankRateC * (float)totalScore);
				num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			scoreC = num7;
		}

		public override void CalculateScore(global::Sekai.Live.INote note, bool dropOut = false)
		{
			base.CalculateScore(note);
			scoreRewardScoreF += base.CalculateAddScore(note, dropOut);
			OnCalculatedScore(note.Result, GetScoreValueForm(note.Result));
		}

		protected override float CalculateAddScore(global::Sekai.Live.INote note, bool dropOut = false)
		{
			int value;
			return (!scoreTable.TryGetValue((int)note.JudgeInfo.result, out value)) ? 0f : ((float)value);
		}

		protected override void UpdateScoreRank()
		{
			int totalScore = score.totalScore;
			if (totalScore < scoreS)
			{
				global::Sekai.ScoreRank rank = ((totalScore >= scoreA) ? global::Sekai.ScoreRank.A : ((totalScore >= scoreB) ? global::Sekai.ScoreRank.B : ((totalScore >= scoreC) ? global::Sekai.ScoreRank.C : global::Sekai.ScoreRank.D)));
				score.rank = rank;
			}
			else
			{
				score.rank = global::Sekai.ScoreRank.S;
			}
		}
	}
}
