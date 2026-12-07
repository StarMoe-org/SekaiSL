using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PatchUserMusicMyListResponse
	{
		[global::MessagePack.KeyAttribute("updateResources")]
		public SuiteUser updatedResources;
	}
}
