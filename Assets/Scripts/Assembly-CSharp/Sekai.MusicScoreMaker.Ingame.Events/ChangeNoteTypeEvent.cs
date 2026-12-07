using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ChangeNoteTypeEvent : MusicScoreMakerDispatcherEventBase
	{
		public int NoteId { get; set; }

		public global::Sekai.Live.NoteType NoteType { get; set; }
	}
}
