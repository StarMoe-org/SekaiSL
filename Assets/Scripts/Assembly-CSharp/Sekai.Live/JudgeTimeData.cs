namespace Sekai.Live
{
	public struct JudgeTimeData
	{
		public global::Sekai.JudgeFrameType NoteType { get; }

		public float PerfectBeforeJudgeTime { get; private set; }

		public float PerfectAfterJudgeTime { get; private set; }

		public float GreatBeforeJudgeTime { get; private set; }

		public float GreatAfterJudgeTime { get; private set; }

		public float GoodBeforeJudgeTime { get; private set; }

		public float GoodAfterJudgeTime { get; private set; }

		public float BadBeforeJudgeTime { get; private set; }

		public float BadAfterJudgeTime { get; private set; }

		public JudgeTimeData(global::Sekai.MasterIngameJudgeFrame masterIngameJudgeFrame)
		{
			NoteType = masterIngameJudgeFrame.NoteType;
			float perfectBeforeJudgeTime = masterIngameJudgeFrame.PerfectBeforeJudgeTime;
			float perfectAfterJudgeTime = masterIngameJudgeFrame.PerfectAfterJudgeTime;
			float greatBeforeJudgeTime = masterIngameJudgeFrame.GreatBeforeJudgeTime;
			float greatAfterJudgeTime = masterIngameJudgeFrame.GreatAfterJudgeTime;
			PerfectBeforeJudgeTime = perfectBeforeJudgeTime;
			PerfectAfterJudgeTime = perfectAfterJudgeTime;
			GreatBeforeJudgeTime = greatBeforeJudgeTime;
			GreatAfterJudgeTime = greatAfterJudgeTime;
			float goodBeforeJudgeTime = masterIngameJudgeFrame.GoodBeforeJudgeTime;
			float goodAfterJudgeTime = masterIngameJudgeFrame.GoodAfterJudgeTime;
			float badBeforeJudgeTime = masterIngameJudgeFrame.BadBeforeJudgeTime;
			float badAfterJudgeTime = masterIngameJudgeFrame.BadAfterJudgeTime;
			GoodBeforeJudgeTime = goodBeforeJudgeTime;
			GoodAfterJudgeTime = goodAfterJudgeTime;
			BadBeforeJudgeTime = badBeforeJudgeTime;
			BadAfterJudgeTime = badAfterJudgeTime;
		}
	}
}
