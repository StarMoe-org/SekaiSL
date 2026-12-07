using CP;
using MessagePack;
using UnityEngine;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGameCharacterUnit
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterId")]
		public int gameCharacterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("skinColorCode")]
		public string skinColorCode;

		[global::MessagePack.KeyAttribute("skinShadowColorCode1")]
		public string skinShadowColorCode1;

		[global::MessagePack.KeyAttribute("skinShadowColorCode2")]
		public string skinShadowColorCode2;

		[global::MessagePack.KeyAttribute("colorCode")]
		public string colorCode = string.Empty;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Color SkinColor => ColorUtility.Create(skinColorCode);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Color SkinShadowColor1 => ColorUtility.Create(skinShadowColorCode1);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Color SkinShadowColor2 => ColorUtility.Create(skinShadowColorCode2);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Color Color => ColorUtility.Create(colorCode);
	}
}
