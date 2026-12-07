namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class UpdateMusicTimeTextEvent : MusicScoreMakerDispatcherEventBase
	{
		public float CurrentTime { get; private set; }

		public UpdateMusicTimeTextEvent(float time)
		{
			CurrentTime = time;
		}
	}
}
