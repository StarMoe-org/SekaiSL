namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class QuickSaveMusicScoreEvent : MusicScoreMakerDispatcherEventBase
	{
		public readonly bool IsExitOnSave;

		public QuickSaveMusicScoreEvent()
		{
			IsExitOnSave = false;
		}

		public QuickSaveMusicScoreEvent(bool isExitOnSave)
		{
			IsExitOnSave = isExitOnSave;
		}
	}
}
