using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiShopExchangeResponse
	{
		[global::MessagePack.KeyAttribute("obtainResources")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainResources;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
