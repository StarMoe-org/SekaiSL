using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveChannelResponse
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class ChannelResponse
		{
			[global::MessagePack.KeyAttribute("virtualLiveId")]
			public int virtualLiveId;

			[global::MessagePack.KeyAttribute("virtualLiveScheduleId")]
			public int virtualLiveScheduleId;

			[global::MessagePack.KeyAttribute("channelNo")]
			public int channelNo;

			[global::MessagePack.KeyAttribute("roomCount")]
			public int roomCount;

			[global::MessagePack.KeyAttribute("memberCount")]
			public int memberCount;
		}

		[global::MessagePack.KeyAttribute("virtualLiveChannel")]
		public ChannelResponse virtualLiveChannel;
	}
}
