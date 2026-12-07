using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserColorfulPassReceiveResponse
	{
		[global::MessagePack.KeyAttribute("userColorfulPass")]
		public UserColorfulPass userColorfulPass;

		[global::MessagePack.KeyAttribute("userColorfulPassV2")]
		public UserColorfulPassV2 userColorfulPassV2;

		[global::MessagePack.KeyAttribute("userOfflineEvents")]
		public UserOfflineEvent[] userOfflineEvents;
	}
}
