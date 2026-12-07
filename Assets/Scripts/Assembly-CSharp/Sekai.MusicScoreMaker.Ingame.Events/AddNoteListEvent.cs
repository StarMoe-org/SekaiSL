using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class AddNoteListEvent : MusicScoreMakerDispatcherEventBase
	{
		public int NoteId { get; set; }

		public long Ticks { get; set; }

		public int Lane { get; set; }

		public global::Sekai.Live.NoteLineType NoteLineType { get; set; }

		public global::Sekai.Live.NoteCategory NoteCategory { get; set; }

		public bool IsSkip { get; set; }
	}
}
