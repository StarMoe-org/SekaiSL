namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SetFocusTicksEvent : MusicScoreMakerDispatcherEventBase
	{
		public long Ticks { get; set; }
	}
}
