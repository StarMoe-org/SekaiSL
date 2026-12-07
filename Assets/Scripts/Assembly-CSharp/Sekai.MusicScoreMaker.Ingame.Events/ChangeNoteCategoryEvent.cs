using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ChangeNoteCategoryEvent : MusicScoreMakerDispatcherEventBase
	{
		public int NoteId { get; set; }

		public global::Sekai.Live.NoteCategory NoteCategory { get; set; }

		public global::Sekai.Live.NoteDirection NoteDirection { get; set; }
	}
}
