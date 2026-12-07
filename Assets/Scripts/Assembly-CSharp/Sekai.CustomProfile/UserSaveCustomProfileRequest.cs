using System.Collections.Generic;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserSaveCustomProfileRequest
	{
		[global::MessagePack.KeyAttribute("name")]
		public string name = string.Empty;

		[global::MessagePack.KeyAttribute("customProfileCardOrders")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> customProfileCardOrders;

		public UserSaveCustomProfileRequest()
		{
			name = string.Empty;
			customProfileCardOrders = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder>();
		}

		public UserSaveCustomProfileRequest(string name, global::System.Collections.Generic.List<global::Sekai.CustomProfile.UserCustomProfileCardOrder> customProfileCardOrders)
		{
			this.name = name;
			this.customProfileCardOrders = customProfileCardOrders;
		}
	}
}
