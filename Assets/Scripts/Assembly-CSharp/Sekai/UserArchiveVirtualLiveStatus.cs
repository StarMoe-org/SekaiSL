using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserArchiveVirtualLiveStatus
	{
		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("cheerPoint")]
		public int cheerPoint;

		[global::MessagePack.KeyAttribute("isFinished")]
		public bool isFinished;
	}
}
