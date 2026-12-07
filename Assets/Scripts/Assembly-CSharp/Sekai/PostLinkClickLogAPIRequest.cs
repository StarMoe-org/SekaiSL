using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostLinkClickLogAPIRequest
	{
		[global::MessagePack.KeyAttribute("musicVideoLinkMusicType")]
		public string musicVideoLinkMusicType;
	}
}
