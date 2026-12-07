using System.Collections.Generic;

namespace Sekai
{
	public class FreeLiveResultData : LiveResultDataBase
	{
		public int ContinueCount { get; set; }

		public int AutoCount { get; set; }

		public bool IsAuto { get; set; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterInGameCutInCharactersModel> PlayedCutIns { get; }

		public FreeLiveResultData(int totalScore, int perfectCount, int greatCount, int goodCount, int badCount, int missCount, int autoCount, int maxCombo, int fastCount, int lateCount, int flickCount, int life, int tapCount, bool auto, global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterInGameCutInCharactersModel> playedCutIns)
			: base(totalScore, perfectCount, greatCount, goodCount, badCount, missCount, maxCombo, fastCount, lateCount, flickCount, life, tapCount)
		{
			PlayedCutIns = playedCutIns;
			AutoCount = autoCount;
			IsAuto = auto;
		}
	}
}
