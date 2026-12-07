using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ChangeNoteDataEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.Live.NoteCategory NoteCategory { get; set; }

		public global::Sekai.Live.NoteDirection NoteDirection { get; set; }

		public global::Sekai.Live.NoteType NoteType { get; set; }

		public global::Sekai.Live.NoteLineType NoteLineType { get; set; }

		public bool IsSkip { get; set; }
	}
}
