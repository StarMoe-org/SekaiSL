using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardSkillPracticeMaterialResponse
	{
		[global::MessagePack.KeyAttribute("updateExpResult")]
		public UpdateExpResult updateExpResult;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
