using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLoginStatus
	{
		[global::MessagePack.KeyAttribute("loginStatus")]
		public string loginStatus;

		[global::MessagePack.KeyAttribute("loginStatusUpdatedAt")]
		public long loginStatusUpdatedAt;

		
	}
}
