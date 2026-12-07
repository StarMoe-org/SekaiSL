namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ToggleEditRestrictedEvent : MusicScoreMakerDispatcherEventBase
	{
		public bool IsRestricted { get; set; }
	}
}
