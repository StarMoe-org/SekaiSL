using Sekai.MusicScoreMaker.Ingame.Utilities;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SelectCategoryAndAddNoteEvent : MusicScoreMakerDispatcherEventBase
	{
		public int Lane { get; set; }

		public long Ticks { get; set; }

		public global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType NoteCategory { get; set; }
	}
}
