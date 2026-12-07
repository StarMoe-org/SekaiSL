using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostRecommendStoryClickLogAPIRequest
	{
		[global::MessagePack.KeyAttribute("storyType")]
		public string storyType;

		[global::MessagePack.KeyAttribute("storyId")]
		public int storyId;
	}
}
