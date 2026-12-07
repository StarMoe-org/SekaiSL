namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class LoadMusicScoreEvent : MusicScoreMakerDispatcherEventBase
	{
		public string FileName { get; set; }

		public bool ClearNotesAndSpeedEvents { get; set; }

		public bool DiscardSpeedChanges { get; set; } = true;
	}
}
