using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventExchangeResponse
	{
		[global::MessagePack.KeyAttribute("obtainUserResources")]
		public UserResource[] obtainUserResources;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
