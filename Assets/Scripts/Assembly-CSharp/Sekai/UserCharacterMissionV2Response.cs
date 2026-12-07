using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCharacterMissionV2Response
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("reportedMissionStatuses")]
		public UserCharacterMissionV2Status[] reportedMissionStatuses;
	}
}
