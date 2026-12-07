using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterUnitProfile
	{
		public const string UNIT_THEME_PARK = "theme_park";

		public const string UNIT_IDOL = "idol";

		public const string UNIT_STREET = "street";

		public const string UNIT_LIGHT_SOUND = "light_sound";

		public const string UNIT_SCHOOL_REFUSAL = "school_refusal";

		public const string UNIT_PIAPRO = "piapro";

		public const string UNIT_NONE = "none";

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("unitName")]
		public string unitName;

		[global::MessagePack.KeyAttribute("unitProfileName")]
		public string unitProfileName;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("profileSentence")]
		public string profileSentence;

		[global::MessagePack.KeyAttribute("colorCode")]
		public string colorCode = string.Empty;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);
	}
}
