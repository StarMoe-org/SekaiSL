using Sekai.MusicScoreMaker.Ingame.Models;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class ShowInvalidPlacementMessageEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo Info { get; set; }
	}
}
