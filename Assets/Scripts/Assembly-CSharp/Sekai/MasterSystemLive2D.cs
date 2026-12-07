using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSystemLive2D
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("serif")]
		public string serif;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("voice")]
		public string voice;

		[global::MessagePack.KeyAttribute("motion")]
		public string motion;

		[global::MessagePack.KeyAttribute("expression")]
		public string expression;

		[global::MessagePack.KeyAttribute("publishedAt")]
		public long publishedAt;

		[global::MessagePack.KeyAttribute("closedAt")]
		public long closedAt;

		[global::MessagePack.KeyAttribute("weight")]
		public int weight;

		[global::MessagePack.KeyAttribute("specialSeasonId")]
		public int specialSeasonId;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);
	}
}
