namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ChangeNoteSkipEvent : MusicScoreMakerDispatcherEventBase
	{
		public int NoteId { get; set; }

		public bool IsSkip { get; set; }
	}
}
