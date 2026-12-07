using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchPlacement
	{
		public enum RankMatchPlacementConditionType
		{
			all_prefect,
			all_win,
			all_lose,
			life_0
		}

		public enum RankMatchTierBehaviorType
		{
			class_up,
			class_down
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rankMatchPlacementConditionType")]
		public string rankMatchPlacementConditionType;

		[global::MessagePack.KeyAttribute("rankMatchPlacementConditionTypeValue")]
		public int rankMatchPlacementConditionTypeValue;

		[global::MessagePack.KeyAttribute("tierBehaviorType")]
		public string tierBehaviorType;

		[global::MessagePack.KeyAttribute("tierBehaviorTypeValue")]
		public int tierBehaviorTypeValue;

		[global::MessagePack.IgnoreMemberAttribute]
		public RankMatchPlacementConditionType PlacementConditionType => rankMatchPlacementConditionType.TryGetEnum(RankMatchPlacementConditionType.all_prefect);

		[global::MessagePack.IgnoreMemberAttribute]
		public RankMatchTierBehaviorType TierBehaviorType => tierBehaviorType.TryGetEnum(RankMatchTierBehaviorType.class_up);
	}
}
