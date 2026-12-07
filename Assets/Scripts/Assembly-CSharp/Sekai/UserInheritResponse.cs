using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserInheritResponse
	{
		[global::MessagePack.KeyAttribute("userPlatformInherit")]
		public UserPlatformInherit userPlatformInherit;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
