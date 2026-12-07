namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ValidateViewEvent : MusicScoreMakerDispatcherEventBase
	{
		public int InvalidPlacementCount { get; set; }
	}
}
