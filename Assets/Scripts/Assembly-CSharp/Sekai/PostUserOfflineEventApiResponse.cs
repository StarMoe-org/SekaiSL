using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostUserOfflineEventApiResponse
	{
		[global::MessagePack.KeyAttribute("userOfflineEventEntry")]
		public UserOfflineEventEntry userOfflineEventEntry;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;
	}
}
