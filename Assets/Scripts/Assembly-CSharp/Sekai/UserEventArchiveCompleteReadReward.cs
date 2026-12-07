using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserEventArchiveCompleteReadReward
	{
		[global::MessagePack.KeyAttribute("eventStoryId")]
		public int eventStoryId;

		[global::MessagePack.KeyAttribute("isDisplayEventArchiveCompleteReadProgress")]
		public bool isDisplayEventArchiveCompleteReadProgress;
	}
}
