using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSkill
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("skillFilterId")]
		public int skillFilterId;

		[global::MessagePack.KeyAttribute("shortDescription")]
		public string shortDescription;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("descriptionSpriteName")]
		public string descriptionSpriteName;

		[global::MessagePack.KeyAttribute("skillEffects")]
		public MasterSkillEffect[] skillEffects;

		[global::MessagePack.IgnoreMemberAttribute]
		public SkillSpriteType SkillSpriteType => global::CP.TextUtility.StringToEnum(descriptionSpriteName, SkillSpriteType.life_recovery);

		[global::MessagePack.IgnoreMemberAttribute]
		public SkillFilterType SkillFilterType => (SkillFilterType)skillFilterId;
	}
}
