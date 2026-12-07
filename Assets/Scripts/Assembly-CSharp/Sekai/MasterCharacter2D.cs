using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacter2D
	{
		public const string CHARATER_TYPE_GAME_CHARACTER = "game_character";

		public const string CHARATER_TYPE_SUB_GAME_CHARACTER = "sub_game_character";

		public const string CHARATER_TYPE_MOB = "mob";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterType")]
		public string characterType;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("assetName")]
		public string assetName;

		[global::MessagePack.KeyAttribute("isNextGrade")]
		public bool isNextGrade;

		[global::MessagePack.KeyAttribute("isEnabledFlipDisplay")]
		public bool isEnabledFlipDisplay;

		[global::MessagePack.KeyAttribute("characterIconAssetbundleName")]
		public string characterIconAssetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);
	}
}
