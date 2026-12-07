using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureFootstep
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("walkCue")]
		public string walkCue;

		[global::MessagePack.KeyAttribute("runCue")]
		public string runCue;
	}
}
