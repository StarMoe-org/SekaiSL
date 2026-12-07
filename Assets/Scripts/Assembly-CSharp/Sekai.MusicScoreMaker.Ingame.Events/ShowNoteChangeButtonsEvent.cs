using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ShowNoteChangeButtonsEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType GroupType { get; set; }

		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] SelectedNotes { get; set; }
	}
}
