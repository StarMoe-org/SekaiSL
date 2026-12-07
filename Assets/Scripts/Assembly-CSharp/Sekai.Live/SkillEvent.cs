using Newtonsoft.Json;

namespace Sekai.Live
{
	public class SkillEvent : EventBase
	{
		public SkillEvent([global::Newtonsoft.Json.JsonPropertyAttribute("MusicScoreInfo")] MusicScoreInfo info)
			: base(info)
		{
		}
	}
}
