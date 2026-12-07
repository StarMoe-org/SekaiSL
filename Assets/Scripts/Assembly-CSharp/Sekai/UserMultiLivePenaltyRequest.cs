using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMultiLivePenaltyRequest
	{
		[global::MessagePack.KeyAttribute("liveId")]
		public string liveId;

		[global::MessagePack.KeyAttribute("penaltyJudgeStartAt")]
		public long penaltyJudgeStartAt;
	}
}
