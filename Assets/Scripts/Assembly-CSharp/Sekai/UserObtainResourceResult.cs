using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserObtainResourceResult
	{
		[global::MessagePack.KeyAttribute("obtainReason")]
		public string obtainReason;

		[global::MessagePack.KeyAttribute("userResources")]
		public UserResource[] userResources;
	}
}
