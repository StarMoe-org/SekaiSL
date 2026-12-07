using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAPIResponse
	{
		[global::MessagePack.KeyAttribute("userRegistration")]
		public UserRegistration userRegistration;

		[global::MessagePack.KeyAttribute("credential")]
		public string credential;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
