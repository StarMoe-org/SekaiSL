using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLiveTotalCheerPointSurplusReward
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("basePoint")]
		public int basePoint;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;
	}
}
