using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGamedata
	{
		[global::MessagePack.KeyAttribute("mysekaiRank")]
		public int mysekaiRank;

		[global::MessagePack.KeyAttribute("totalExp")]
		public int totalExp;

		[global::MessagePack.KeyAttribute("userMysekaiPhotoSeq")]
		public int userMysekaiPhotoSeq;

		[global::MessagePack.KeyAttribute("mysekaiConvertFixtureLevel")]
		public int mysekaiConvertFixtureLevel;

		[global::MessagePack.KeyAttribute("mysekaiMaterialPossessionLevel")]
		public int mysekaiMaterialPossessionLevel;

		[global::MessagePack.KeyAttribute("mysekaiFixturePossessionLevel")]
		public int mysekaiFixturePossessionLevel;

		[global::MessagePack.KeyAttribute("refreshedAt")]
		public long refreshedAt;

		[global::MessagePack.KeyAttribute("isMysekaiTutorialEnd")]
		public bool isMysekaiTutorialEnd;
	}
}
