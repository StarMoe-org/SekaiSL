using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSkillEnhance : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("skillEnhanceType")]
		public string skillEnhanceType;

		[global::MessagePack.KeyAttribute("activateEffectValueType")]
		public string activateEffectValueType;

		[global::MessagePack.KeyAttribute("activateEffectValue")]
		public int activateEffectValue;

		[global::MessagePack.KeyAttribute("skillEnhanceCondition")]
		public MasterSkillEnhanceCondition skillEnhanceCondition;

		[global::MessagePack.IgnoreMemberAttribute]
		public ActivateEffectValueType ActivateEffectValueType => global::CP.TextUtility.StringToEnum(activateEffectValueType, ActivateEffectValueType.@fixed);

		[global::MessagePack.IgnoreMemberAttribute]
		public SkillEnhanceType SkillEnhanceType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			SkillEnhanceType = skillEnhanceType.TryGetEnum(SkillEnhanceType.none);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
