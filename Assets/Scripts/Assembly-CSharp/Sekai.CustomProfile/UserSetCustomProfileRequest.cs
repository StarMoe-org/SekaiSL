using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSetCustomProfileRequest
	{
		[global::MessagePack.KeyAttribute("userGamedata")]
		public global::Sekai.UserGamedata userGamedata;

		public UserSetCustomProfileRequest()
		{
			userGamedata = null;
		}

		public UserSetCustomProfileRequest(global::Sekai.UserGamedata userGamedata)
		{
			this.userGamedata = userGamedata;
		}
	}
}
