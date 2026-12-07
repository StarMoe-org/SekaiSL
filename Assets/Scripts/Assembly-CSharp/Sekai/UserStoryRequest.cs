using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStoryRequest
	{
		[global::MessagePack.KeyAttribute("cardEpisodeReleaseCostType")]
		public string CardEpisodeReleaseCostType;
	}
}
