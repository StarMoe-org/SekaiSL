using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLive
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public UpdatedResources updatedResources;

		[global::MessagePack.KeyAttribute("userLiveId")]
		public string userLiveId;

		

		

		[global::MessagePack.KeyAttribute("isInBreakTime")]
		public bool isInBreakTime;
	}
}
