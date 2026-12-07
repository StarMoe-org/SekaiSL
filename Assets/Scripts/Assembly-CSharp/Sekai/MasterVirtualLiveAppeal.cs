using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLiveAppeal
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualLiveStageStatus")]
		public string virtualLiveStageStatus;

		[global::MessagePack.KeyAttribute("appealText")]
		public string appealText;
	}
}
