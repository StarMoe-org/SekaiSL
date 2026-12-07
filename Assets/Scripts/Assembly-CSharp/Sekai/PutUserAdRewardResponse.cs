using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PutUserAdRewardResponse
	{
		[global::MessagePack.KeyAttribute("obtainedRewards")]
		public UserResource[] obtainedRewards;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
