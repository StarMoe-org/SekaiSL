using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSkillEffect
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("skillEffectType")]
		public string skillEffectType;

		[global::MessagePack.KeyAttribute("shortDescription")]
		public string shortDescription;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("activateNotesJudgmentType")]
		public string activateNotesJudgmentType;

		[global::MessagePack.KeyAttribute("activateLife")]
		public int activateLife;

		[global::MessagePack.KeyAttribute("conditionType")]
		public string conditionType;

		[global::MessagePack.KeyAttribute("skillEffectDetails")]
		public MasterSkillEffectDetail[] skillEffectDetails;

		[global::MessagePack.KeyAttribute("skillEnhance")]
		public MasterSkillEnhance skillEnhance;

		[global::MessagePack.KeyAttribute("activateCharacterRank")]
		public int activateCharacterRank;

		[global::MessagePack.KeyAttribute("activateUnitCount")]
		public int activateUnitCount;

		[global::MessagePack.IgnoreMemberAttribute]
		public SkillEffectType SkillEffectType => global::CP.TextUtility.StringToEnum(skillEffectType, SkillEffectType.score_up);

		[global::MessagePack.IgnoreMemberAttribute]
		public ActivateNotesJudgmentType ActivateNotesJudgmentType => global::CP.TextUtility.StringToEnum(activateNotesJudgmentType, ActivateNotesJudgmentType.perfect);

		[global::MessagePack.IgnoreMemberAttribute]
		public ConditionType ConditionType => global::CP.TextUtility.StringToEnum(conditionType, ConditionType.equals_or_over);
	}
}
