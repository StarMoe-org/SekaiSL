using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SetSelectedNoteTypeEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.Live.NoteType NoteType { get; set; }
	}
}
