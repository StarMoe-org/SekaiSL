using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterColorfulPassV2
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("colorfulPassTier")]
		public string colorfulPassTier;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("presentSentence")]
		public string presentSentence;

		[global::MessagePack.KeyAttribute("expireDays")]
		public int expireDays;

		[global::MessagePack.KeyAttribute("challengeLivePointRate")]
		public int challengeLivePointRate;

		[global::MessagePack.KeyAttribute("livePointRate")]
		public int livePointRate;

		[global::MessagePack.KeyAttribute("dailyPaidGachaSpinLimit")]
		public int dailyPaidGachaSpinLimit;

		[global::MessagePack.KeyAttribute("dailyFreeGachaSpinLimit")]
		public int dailyFreeGachaSpinLimit;

		[global::MessagePack.KeyAttribute("maxLiveBonusCount")]
		public int maxLiveBonusCount;

		[global::MessagePack.KeyAttribute("maxAutoPlayCount")]
		public int maxAutoPlayCount;

		[global::MessagePack.KeyAttribute("weeklyColorfulPassGachaSpinLimit")]
		public int weeklyColorfulPassGachaSpinLimit;

		[global::MessagePack.KeyAttribute("isPriorityForOfflineEventEntry")]
		public bool isPriorityForOfflineEventEntry;

		[global::MessagePack.KeyAttribute("virtualItemRelationGroupId")]
		public int virtualItemRelationGroupId;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageRelationGroupId")]
		public int virtualLiveCheerMessageRelationGroupId;

		[global::MessagePack.IgnoreMemberAttribute]
		public ColorfulPassTier ColorfulPassTier => colorfulPassTier.TryGetEnum<ColorfulPassTier>();
	}
}
