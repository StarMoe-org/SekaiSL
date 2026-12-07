using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ChangeNoteLineTypeEvent : MusicScoreMakerDispatcherEventBase
	{
		public int NoteId { get; set; }

		public global::Sekai.Live.NoteLineType noteLineType { get; set; }
	}
}
