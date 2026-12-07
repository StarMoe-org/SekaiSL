using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiNormalMissionProgressRequest
	{
		[global::MessagePack.KeyAttribute("missionId")]
		public int missionId;

		[global::MessagePack.KeyAttribute("debugQuantityOperationType")]
		public string debugQuantityOperationType;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;
	}
}
