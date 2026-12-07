using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserNameAPIRequest
	{
		[global::MessagePack.KeyAttribute("userGamedata")]
		public UserNameGameData userGamedata;

		public UserNameAPIRequest()
		{
		}

		public UserNameAPIRequest(string userName)
		{
			userGamedata = new UserNameGameData();
			userGamedata.name = userName;
		}
	}
}
