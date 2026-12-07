namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SetSelectedMusicScoreBarIndexEvent : MusicScoreMakerDispatcherEventBase
	{
		public float SelectedBarIndex { get; set; }
	}
}
