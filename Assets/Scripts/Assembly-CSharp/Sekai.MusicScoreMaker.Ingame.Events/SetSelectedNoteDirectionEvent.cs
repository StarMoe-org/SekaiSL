using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SetSelectedNoteDirectionEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.Live.NoteDirection NoteDirection { get; set; }
	}
}
