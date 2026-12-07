using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SetSelectedNoteLineTypeEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.Live.NoteLineType NoteLineType { get; set; }
	}
}
