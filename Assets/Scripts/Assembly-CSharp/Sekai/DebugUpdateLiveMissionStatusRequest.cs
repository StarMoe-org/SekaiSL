using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUpdateLiveMissionStatusRequest
	{
		public const string LIVE_MISSION_STATUS_FREE = "free";

		public const string LIVE_MISSION_STATUS_PREMIUM = "premium";

		public const string LIVE_MISSION_STATUS_MYSEKAI = "mysekai";

		public const string LIVE_MISSION_STATUS_PREMIUM_AND_MYSEKAI = "premium_and_mysekai";

		[global::MessagePack.KeyAttribute("liveMissionPeriodId")]
		public int LiveMissionPeriodId;

		[global::MessagePack.KeyAttribute("liveMissionStatus")]
		public string LiveMissionStatus;

		[global::MessagePack.KeyAttribute("progress")]
		public int Progress;

		[global::MessagePack.KeyAttribute("paidProgress")]
		public int PaidProgress;

		[global::MessagePack.KeyAttribute("achievedMissionIds")]
		public global::System.Collections.Generic.List<int> AchievedMissionIds;
	}
}
