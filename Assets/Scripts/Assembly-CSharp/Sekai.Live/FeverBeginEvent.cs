using Newtonsoft.Json;

namespace Sekai.Live
{
	public class FeverBeginEvent : EventBase
	{
		[global::Newtonsoft.Json.JsonPropertyAttribute]
		public int FeverNoteCount { get; private set; }

		public FeverBeginEvent([global::Newtonsoft.Json.JsonPropertyAttribute("MusicScoreInfo")] MusicScoreInfo info)
			: base(info)
		{
		}

		public void Setup(int noteCount)
		{
			FeverNoteCount = noteCount;
		}
	}
}
