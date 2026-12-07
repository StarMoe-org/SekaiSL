using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserLiveMissionRequest
	{
		[global::MessagePack.KeyAttribute("liveMissionPeriodId")]
		public int liveMissionPeriodId;

		[global::MessagePack.KeyAttribute("liveMissionStatus")]
		public string liveMissionStatus;
	}
}
