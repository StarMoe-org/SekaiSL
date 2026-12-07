using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMissionReceiveResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser UpdatedResources;

		[global::MessagePack.KeyAttribute("obtainedRewards")]
		public UserResource[] ObtainedRewards;
	}
}
