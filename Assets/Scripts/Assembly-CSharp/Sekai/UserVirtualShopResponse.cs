using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualShopResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("userResources")]
		public UserResource[] userResources;

		[global::MessagePack.KeyAttribute("obtainedFirstPurchaseBonusList")]
		public UserResource[] obtainedFirstPurchaseBonusList;
	}
}
