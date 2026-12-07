using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchBonusPointCondition
	{
		public enum RankMatchBonusPointConditionType
		{
			all_parfect,
			full_combo,
			consecutive_win,
			higher_class_win,
			life_0
		}

		public enum RankMatchCalcType
		{
			add,
			subtract,
			multiply,
			divide
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rankMatchBonusPointConditionType")]
		public string rankMatchBonusPointConditionType;

		[global::MessagePack.KeyAttribute("rankMatchBonusPointConditionTypeValue")]
		public int rankMatchBonusPointConditionTypeValue;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("priority")]
		public int priority;

		[global::MessagePack.KeyAttribute("calcType")]
		public string calcType;

		[global::MessagePack.KeyAttribute("bonusPoint")]
		public int bonusPoint;

		[global::MessagePack.IgnoreMemberAttribute]
		public RankMatchBonusPointConditionType BonusPointConditionType => rankMatchBonusPointConditionType.TryGetEnum(RankMatchBonusPointConditionType.all_parfect);

		[global::MessagePack.IgnoreMemberAttribute]
		public RankMatchCalcType CalcType => calcType.TryGetEnum(RankMatchCalcType.add);
	}
}
