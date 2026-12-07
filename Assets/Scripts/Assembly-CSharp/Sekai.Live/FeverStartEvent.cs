using Newtonsoft.Json;

namespace Sekai.Live
{
	public class FeverStartEvent : EventBase
	{
		public FeverStartEvent([global::Newtonsoft.Json.JsonPropertyAttribute("MusicScoreInfo")] MusicScoreInfo info)
			: base(info)
		{
		}
	}
}
