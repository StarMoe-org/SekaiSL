using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBondRankUpLive2d
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("motion")]
		public string motion;

		[global::MessagePack.KeyAttribute("expression")]
		public string expression;

		[global::MessagePack.KeyAttribute("weight")]
		public int weight;

		[global::MessagePack.KeyAttribute("defaultFlg")]
		public bool defaultFlg;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);
	}
}
