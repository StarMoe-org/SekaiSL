using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserIPassInheritResponse
	{
		[global::MessagePack.KeyAttribute("userInherit")]
		public UserInherit userInherit;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
