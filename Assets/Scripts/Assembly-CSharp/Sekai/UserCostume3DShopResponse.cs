using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCostume3DShopResponse
	{
		[global::MessagePack.KeyAttribute("consumedCosts")]
		public UserResource[] consumedCosts;

		[global::MessagePack.KeyAttribute("obtainedResources")]
		public UserResource[] obtainedResources;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
