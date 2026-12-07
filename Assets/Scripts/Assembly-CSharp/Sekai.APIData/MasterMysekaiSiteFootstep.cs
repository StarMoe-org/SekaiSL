using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSiteFootstep
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("red")]
		public int red;

		[global::MessagePack.KeyAttribute("green")]
		public int green;

		[global::MessagePack.KeyAttribute("blue")]
		public int blue;

		[global::MessagePack.KeyAttribute("walkCue")]
		public string walkCue;

		[global::MessagePack.KeyAttribute("runCue")]
		public string runCue;
	}
}
