namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SaveDraftScreenMusicScoreEvent : MusicScoreMakerDispatcherEventBase
	{
		public readonly bool IsExitOnSave;

		public SaveDraftScreenMusicScoreEvent()
		{
			IsExitOnSave = false;
		}

		public SaveDraftScreenMusicScoreEvent(bool isExitOnSave)
		{
			IsExitOnSave = isExitOnSave;
		}
	}
}
