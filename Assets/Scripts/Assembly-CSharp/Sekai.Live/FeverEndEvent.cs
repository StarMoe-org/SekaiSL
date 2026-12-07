using Newtonsoft.Json;

namespace Sekai.Live
{
	public class FeverEndEvent : EventBase
	{
		public FeverEndEvent([global::Newtonsoft.Json.JsonPropertyAttribute("MusicScoreInfo")] MusicScoreInfo info)
			: base(info)
		{
		}
	}
}
