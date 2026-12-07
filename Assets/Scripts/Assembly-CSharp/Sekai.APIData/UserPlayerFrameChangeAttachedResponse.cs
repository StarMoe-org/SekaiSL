using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPlayerFrameChangeAttachedResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
