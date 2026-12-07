using Sekai.MusicScoreMaker.Ingame.Models;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class SetQuantizeTypeEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::Sekai.MusicScoreMaker.Ingame.Models.QuantizeSettings.QuantizeType QuantizeType { get; set; }
	}
}
