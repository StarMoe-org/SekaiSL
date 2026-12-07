namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SaveMusicScoreEvent : MusicScoreMakerDispatcherEventBase
	{
		public string FileName { get; set; }
	}
}
