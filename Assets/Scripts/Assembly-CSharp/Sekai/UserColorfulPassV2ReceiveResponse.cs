using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserColorfulPassV2ReceiveResponse
	{
		[global::MessagePack.KeyAttribute("userColorfulPassV2")]
		public UserColorfulPassV2 userColorfulPassV2;
	}
}
