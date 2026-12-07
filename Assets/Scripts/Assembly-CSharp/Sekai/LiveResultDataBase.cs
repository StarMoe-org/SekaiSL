namespace Sekai
{
	public class LiveResultDataBase
	{
		public LivePersonalResultData myResult { get; set; }

		public LiveResultDataBase(int totalScore, int perfectCount, int greatCount, int goodCount, int badCount, int missCount, int maxCombo, int fastCount, int lateCount, int flickCount, int life, int tapCount, int technicalScore = 0)
		{
			myResult = new LivePersonalResultData(totalScore, perfectCount, greatCount, goodCount, badCount, missCount, maxCombo, fastCount, lateCount, flickCount, life, tapCount, technicalScore);
		}
	}
}
