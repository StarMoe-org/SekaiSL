namespace Sekai
{
	public class LivePersonalResultData
	{
		public int TotalScore { get; set; }

		public int PerfectCount { get; set; }

		public int GreatCount { get; set; }

		public int GoodCount { get; set; }

		public int BadCount { get; set; }

		public int MissCount { get; set; }

		public int MaxCombo { get; set; }

		public int FastCount { get; set; }

		public int LateCount { get; set; }

		public int FlickCount { get; set; }

		public int Life { get; set; }

		public int TapCount { get; set; }

		public int TechnicalScore { get; set; }

		public LivePersonalResultData(int totalScore, int perfectCount, int greatCount, int goodCount, int badCount, int missCount, int maxCombo, int fastCount, int lateCount, int flickCount, int life, int tapCount, int technicalScore)
		{
			TotalScore = totalScore;
			PerfectCount = perfectCount;
			GreatCount = greatCount;
			GoodCount = goodCount;
			LateCount = lateCount;
			FlickCount = flickCount;
			BadCount = badCount;
			MissCount = missCount;
			Life = life;
			TapCount = tapCount;
			MaxCombo = maxCombo;
			FastCount = fastCount;
			TechnicalScore = technicalScore;
		}
	}
}
