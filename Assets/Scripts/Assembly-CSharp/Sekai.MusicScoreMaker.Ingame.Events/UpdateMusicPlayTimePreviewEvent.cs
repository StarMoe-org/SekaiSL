namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class UpdateMusicPlayTimePreviewEvent : MusicScoreMakerDispatcherEventBase
	{
		public long Ticks { get; set; }
	}
}
