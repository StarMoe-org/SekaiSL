using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEpisodeBackgroundMusic
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("storyType")]
		public string storyType;

		[global::MessagePack.KeyAttribute("episodeId")]
		public int episodeId;

		[global::MessagePack.KeyAttribute("backgroundMusicId")]
		public int backgroundMusicId;
	}
}
