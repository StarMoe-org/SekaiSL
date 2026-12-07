namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class DeleteMusicScoreEvent : MusicScoreMakerDispatcherEventBase
	{
		public string FileName { get; set; }
	}
}
