using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserData
	{
		[global::MessagePack.KeyAttribute("userGamedata")]
		public UserGamedata userGamedata;
	}
}
