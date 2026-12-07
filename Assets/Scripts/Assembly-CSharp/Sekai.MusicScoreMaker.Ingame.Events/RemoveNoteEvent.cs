namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class RemoveNoteEvent : MusicScoreMakerDispatcherEventBase
	{
		public int NoteId { get; set; }
	}
}
