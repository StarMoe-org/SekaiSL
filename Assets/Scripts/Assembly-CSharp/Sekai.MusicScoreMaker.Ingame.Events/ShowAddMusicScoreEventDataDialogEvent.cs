using Sekai.MusicScoreMaker.Ingame.Models;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ShowAddMusicScoreEventDataDialogEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType EventType { get; set; }

		public long Ticks { get; set; }
	}
}
