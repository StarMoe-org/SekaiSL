namespace Sekai
{
	public class UserPreliminaryTournamentLiveResultModel
	{
		private const int RESULT_JUDGEMENT_COUNT_DATA_NONE = 0;

		private readonly UserPreliminaryTournamentLiveResult userData;

		private int _PerfectCount;

		private int _GreatCount;

		private int _GoodCount;

		private int _BadCount;

		public int Score { get; }

		public string ScoreString { get; }

		public int PerfectCount => _PerfectCount;

		public int GreatCount => _GreatCount;

		public int GoodCount => _GoodCount;

		public int BadCount => _BadCount;

		public int MissCount { get; }

		public long ScoreUpdatedAt => userData?.scoreUpdatedAt ?? 0L;

		public bool ExistsScore => userData != null;

		public UserPreliminaryTournamentLiveResultModel(UserPreliminaryTournamentLiveResult userData)
		{
			this.userData = userData;
			if (userData != null)
			{
				Score = userData.score;
				string text = userData.score.ToString();
				if (text != null)
				{
					ScoreString = text;
					goto IL_00c0;
				}
			}
			else
			{
				Score = 0;
			}
			ScoreString = WordingManager.Get("WORD_TOURNAMENT_SCORE_NONE");
			int num;
			if (userData == null)
			{
				_PerfectCount = 0;
				_GreatCount = 0;
				_GoodCount = 0;
				_BadCount = 0;
				num = 0;
				goto IL_01ba;
			}
			IL_00c0:
			int perfectCount = userData.perfectCount;
			int greatCount = userData.greatCount;
			int goodCount = userData.goodCount;
			int badCount = userData.badCount;
			((userData != null) ? this : null)._PerfectCount = perfectCount;
			((userData != null) ? this : null)._GreatCount = greatCount;
			((userData != null) ? this : null)._GoodCount = goodCount;
			((userData != null) ? this : null)._BadCount = badCount;
			num = userData.missCount;
			IL_01ba:
			MissCount = num;
		}
	}
}
