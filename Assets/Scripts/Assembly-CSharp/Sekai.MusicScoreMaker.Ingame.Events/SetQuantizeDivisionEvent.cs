namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SetQuantizeDivisionEvent : MusicScoreMakerDispatcherEventBase
	{
		public int Division { get; set; }
	}
}
