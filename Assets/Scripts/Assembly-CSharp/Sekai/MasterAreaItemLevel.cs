using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAreaItemLevel : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string TARGET_UNIT_ANY = "any";

		public const string TARGET_UNIT_THEME_PARK = "theme_park";

		public const string TARGET_UNIT_IDOL = "idol";

		public const string TARGET_UNIT_STREET = "street";

		public const string TARGET_UNIT_LIGHT_SOUND = "light_sound";

		public const string TARGET_UNIT_SCHOOL_REFUSAL = "school_refusal";

		public const string TARGET_UNIT_PIAPRO = "piapro";

		public const string TARGET_UNIT_MULTI = "multi_unit";

		public const string TARGET_CARDATTR_ANY = "any";

		public const string TARGET_CARDATTR_UNIT01 = "cute";

		public const string TARGET_CARDATTR_UNIT02 = "cool";

		public const string TARGET_CARDATTR_UNIT03 = "pure";

		public const string TARGET_CARDATTR_UNIT04 = "happy";

		public const string TARGET_CARDATTR_UNIT05 = "mysterious";

		public const string EFFECT_TYPE_FIXED = "fixed";

		public const string EFFECT_TYPE_RATE = "rate";

		[global::MessagePack.KeyAttribute("areaItemId")]
		public int areaItemId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("targetUnit")]
		public string targetUnit;

		[global::MessagePack.KeyAttribute("targetCardAttr")]
		public string targetCardAttr;

		[global::MessagePack.KeyAttribute("targetGameCharacterId")]
		public int targetGameCharacterId;

		[global::MessagePack.KeyAttribute("power1BonusRate")]
		public float power1BonusRate;

		[global::MessagePack.KeyAttribute("power2BonusRate")]
		public float power2BonusRate;

		[global::MessagePack.KeyAttribute("power3BonusRate")]
		public float power3BonusRate;

		[global::MessagePack.KeyAttribute("power1AllMatchBonusRate")]
		public float? power1AllMatchBonusRate;

		[global::MessagePack.KeyAttribute("power2AllMatchBonusRate")]
		public float? power2AllMatchBonusRate;

		[global::MessagePack.KeyAttribute("power3AllMatchBonusRate")]
		public float? power3AllMatchBonusRate;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType Type { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public CardAttributeType AttributeType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			Type = targetUnit.TryGetEnum<UnitType>();
			AttributeType = targetCardAttr.TryGetEnum<CardAttributeType>();
		}
	}
}
