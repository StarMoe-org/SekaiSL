using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserShopResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
