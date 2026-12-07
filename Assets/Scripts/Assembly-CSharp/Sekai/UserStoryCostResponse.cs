using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStoryCostResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("consumedResources")]
		public UserResource[] consumedResources;
	}
}
