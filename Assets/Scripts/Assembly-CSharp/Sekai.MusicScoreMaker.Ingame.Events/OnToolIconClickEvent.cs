using Sekai.MusicScoreMaker.Ingame.Utilities;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnToolIconClickEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType ToolType { get; set; }
	}
}
