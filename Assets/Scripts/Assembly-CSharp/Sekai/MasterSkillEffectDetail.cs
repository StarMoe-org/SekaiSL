using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSkillEffectDetail
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("skillEffectId")]
		public int skillEffectId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("activateEffectDuration")]
		public float activateEffectDuration;

		[global::MessagePack.KeyAttribute("activateEffectValueType")]
		public string activateEffectValueType;

		[global::MessagePack.KeyAttribute("activateEffectValue")]
		public int activateEffectValue;

		[global::MessagePack.KeyAttribute("activateEffectValue2")]
		public int activateEffectValue2;

		[global::MessagePack.IgnoreMemberAttribute]
		public ActivateEffectValueType ActivateEffectValueType => global::CP.TextUtility.StringToEnum(activateEffectValueType, ActivateEffectValueType.@fixed);
	}
}
