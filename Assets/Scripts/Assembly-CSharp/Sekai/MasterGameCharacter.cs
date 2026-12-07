using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGameCharacter : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string GENDER_TYPE_MALE = "male";

		public const string GENDER_TYPE_FEMALE = "female";

		public const string GENDER_TYPE_SECRET = "secret";

		public const string FIGURE_TYPE_BOYS = "boys";

		public const string FIGURE_TYPE_MENS = "mens";

		public const string FIGURE_TYPE_GIRLS = "girls";

		public const string FIGURE_TYPE_LADIES = "ladies";

		public const string CHARACTER_UNIT_THEME_PARK = "theme_park";

		public const string CHARACTER_UNIT_IDOL = "idol";

		public const string CHARACTER_UNIT_STREET = "street";

		public const string CHARACTER_UNIT_LIGHT_SOUND = "light_sound";

		public const string CHARACTER_UNIT_SCHOOL_REFUSAL = "school_refusal";

		public const string CHARACTER_UNIT_PIAPRO = "piapro";

		public const string CHARACTER_UNIT_NONE = "none";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("firstName")]
		public string firstName;

		[global::MessagePack.KeyAttribute("givenName")]
		public string givenName;

		[global::MessagePack.KeyAttribute("firstNameEnglish")]
		public string firstNameEnglish;

		[global::MessagePack.KeyAttribute("givenNameEnglish")]
		public string givenNameEnglish;

		[global::MessagePack.KeyAttribute("ruby")]
		public string ruby;

		[global::MessagePack.KeyAttribute("gender")]
		public string gender;

		[global::MessagePack.KeyAttribute("height")]
		public float height;

		[global::MessagePack.KeyAttribute("live2dHeightAdjustment")]
		public float live2dHeightAdjustment;

		[global::MessagePack.KeyAttribute("figure")]
		public string figure;

		[global::MessagePack.KeyAttribute("breastSize")]
		public string breastSize;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("supportUnitType")]
		public string supportUnitType;

		[global::MessagePack.IgnoreMemberAttribute]
		public string FullName => $"{firstName}{givenName}";

		[global::MessagePack.IgnoreMemberAttribute]
		public string FullNameEnglish => $"{firstNameEnglish} {givenNameEnglish}".Trim();

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public SupportUnitType SupportUnitType => global::CP.TextUtility.StringToEnum(supportUnitType, SupportUnitType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsFigureMan
		{
			get
			{
				if (figure == "boys")
				{
					return true;
				}
				return figure == "mens";
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public GenderType Gender => gender.TryGetEnum(ignoreCase: true, GenderType.Undefined);

		[global::MessagePack.IgnoreMemberAttribute]
		public CostumeType CostumeType
		{
			get
			{
				FigureType figureType = Figure;
				if ((uint)(figureType + -1) < 4u)
				{
					return (figureType + -1 == FigureType.undefined) ? CostumeType.Mens : ((figureType + -1 == FigureType.boys) ? CostumeType.Mens : CostumeType.Ladies);
				}
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(figureType);
				throw null;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public FigureType Figure => figure.TryGetEnum(FigureType.undefined);

		public void ConvertUnitType()
		{
			unit = ((!string.IsNullOrEmpty(unit)) ? string.Intern(unit) : string.Empty);
			UnitType = global::CP.TextUtility.StringToEnum(unit, UnitType.none);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			ConvertUnitType();
		}
	}
}
