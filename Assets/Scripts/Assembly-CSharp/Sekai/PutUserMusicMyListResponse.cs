using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PutUserMusicMyListResponse
	{
		[global::MessagePack.KeyAttribute("updateResources")]
		public SuiteUser updatedResources;
	}
}
