using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MultiLiveResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("liveId")]
		public string liveId;

		[global::MessagePack.KeyAttribute("isInBreakTime")]
		public bool isInBreakTime;
	}
}
